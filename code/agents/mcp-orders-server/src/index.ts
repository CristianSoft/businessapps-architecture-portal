/**
 * MCP Orders Server: exposes curated order operations as MCP tools over
 * stateless Streamable HTTP, ready to sit behind Azure API Management.
 * Author: Engineer Verduga
 */
import express from 'express';
import { McpServer } from '@modelcontextprotocol/sdk/server/mcp.js';
import { StreamableHTTPServerTransport } from '@modelcontextprotocol/sdk/server/streamableHttp.js';
import { z } from 'zod';
import { ordersClient } from './ordersClient.js';

const ORDER_NUMBER = z
  .string()
  .regex(/^SO-\d{6}$/, 'Order numbers look like SO-004471')
  .describe('Sales order number in the format SO-######');

function buildServer(): McpServer {
  const server = new McpServer({ name: 'contoso-orders', version: '1.0.0' });

  server.registerTool(
    'get_order_status',
    {
      title: 'Get order status',
      description:
        'Get the fulfilment status, promised delivery date and any blocking reason for ONE sales order. ' +
        'Use when the user mentions a specific order number.',
      inputSchema: { orderNumber: ORDER_NUMBER },
      annotations: { readOnlyHint: true },
    },
    async ({ orderNumber }) => {
      try {
        const s = await ordersClient.getStatus(orderNumber);
        return {
          content: [
            {
              type: 'text',
              text:
                `Order ${s.orderNumber} for ${s.customerName} is ${s.status}.` +
                (s.promisedDate ? ` Promised date: ${s.promisedDate}.` : '') +
                (s.blockingReason ? ` Blocked: ${s.blockingReason}.` : ''),
            },
          ],
          structuredContent: { ...s },
        };
      } catch (e) {
        if ((e as Error).message === 'NOT_FOUND') {
          return { content: [{ type: 'text', text: `Order ${orderNumber} was not found or is not visible to you.` }] };
        }
        throw e;
      }
    },
  );

  server.registerTool(
    'list_customer_orders',
    {
      title: 'List recent orders for a customer',
      description:
        'List the most recent sales orders for a customer account number (e.g. C-10023). ' +
        'Use when the user asks about a customer’s orders without giving an order number.',
      inputSchema: {
        customerAccount: z.string().regex(/^C-\d{5}$/).describe('Customer account number, e.g. C-10023'),
        top: z.number().int().min(1).max(20).default(5).describe('How many orders to return (max 20)'),
      },
      annotations: { readOnlyHint: true },
    },
    async ({ customerAccount, top }) => {
      const orders = await ordersClient.listByCustomer(customerAccount, top);
      const lines = orders.map((o) => `• ${o.orderNumber}: ${o.status}${o.promisedDate ? ` (promised ${o.promisedDate})` : ''}`);
      return {
        content: [{ type: 'text', text: lines.length ? lines.join('\n') : 'No orders found.' }],
        structuredContent: { orders },
      };
    },
  );

  server.registerTool(
    'create_return_request',
    {
      title: 'Create a return request',
      description:
        'Open a return (RMA) for ONE order line. Only call this after the user has explicitly confirmed ' +
        'the order number, line, quantity and reason. Returns the RMA number.',
      inputSchema: {
        orderNumber: ORDER_NUMBER,
        lineNumber: z.number().int().positive().describe('Order line number'),
        quantity: z.number().int().positive().max(1000).describe('Quantity to return'),
        reason: z.enum(['Damaged', 'WrongItem', 'NotNeeded', 'Late', 'Other']).describe('Return reason code'),
      },
      annotations: { readOnlyHint: false, destructiveHint: false, idempotentHint: true },
    },
    async ({ orderNumber, lineNumber, quantity, reason }) => {
      const rma = await ordersClient.createReturn(orderNumber, lineNumber, reason, quantity);
      return {
        content: [{ type: 'text', text: `Return ${rma.returnNumber} created for ${orderNumber} line ${lineNumber} (${rma.status}).` }],
        structuredContent: { ...rma },
      };
    },
  );

  return server;
}

const app = express();
app.use(express.json({ limit: '1mb' }));

// Stateless mode: a fresh server and transport per request keeps instances horizontally scalable.
app.post('/mcp', async (req, res) => {
  const server = buildServer();
  const transport = new StreamableHTTPServerTransport({ sessionIdGenerator: undefined });
  res.on('close', () => {
    transport.close();
    server.close();
  });
  try {
    await server.connect(transport);
    await transport.handleRequest(req, res, req.body);
  } catch (err) {
    console.error('MCP request failed', err);
    if (!res.headersSent) {
      res.status(500).json({ jsonrpc: '2.0', error: { code: -32603, message: 'Internal error' }, id: null });
    }
  }
});

app.get('/health', (_req, res) => res.json({ status: 'ok' }));

const port = Number(process.env.PORT ?? 3000);
app.listen(port, () => console.log(`contoso-orders MCP server listening on :${port}/mcp`));
