/**
 * Thin client for the backend Orders API (ERP facade behind API Management).
 * Author: Engineer Verduga
 */
export interface OrderStatus {
  orderNumber: string;
  customerName: string;
  status: 'Open' | 'Confirmed' | 'Picked' | 'Shipped' | 'Invoiced' | 'OnHold' | 'Cancelled';
  promisedDate: string | null;
  blockingReason: string | null;
}

export interface ReturnRequest {
  returnNumber: string;
  orderNumber: string;
  lineNumber: number;
  status: 'Requested' | 'Approved' | 'Rejected';
}

const BASE_URL = process.env.ORDERS_API_BASE_URL ?? 'http://localhost:7071/api';

async function call<T>(path: string, init: RequestInit = {}, attempt = 1): Promise<T> {
  const res = await fetch(`${BASE_URL}${path}`, {
    ...init,
    headers: {
      'Content-Type': 'application/json',
      // In production the APIM subscription key / bearer token is injected here.
      ...(process.env.ORDERS_API_KEY ? { 'Ocp-Apim-Subscription-Key': process.env.ORDERS_API_KEY } : {}),
      ...init.headers,
    },
  });

  // Respect throttling from APIM or the ERP with bounded retries.
  if ((res.status === 429 || res.status === 503) && attempt <= 3) {
    const retryAfter = Number(res.headers.get('Retry-After') ?? attempt * 2);
    await new Promise((r) => setTimeout(r, retryAfter * 1000));
    return call<T>(path, init, attempt + 1);
  }
  if (res.status === 404) throw new Error('NOT_FOUND');
  if (!res.ok) throw new Error(`Orders API error ${res.status}: ${await res.text()}`);
  return (await res.json()) as T;
}

export const ordersClient = {
  getStatus: (orderNumber: string) =>
    call<OrderStatus>(`/orders/${encodeURIComponent(orderNumber)}/status`),

  listByCustomer: (customerAccount: string, top: number) =>
    call<OrderStatus[]>(`/customers/${encodeURIComponent(customerAccount)}/orders?top=${top}`),

  createReturn: (orderNumber: string, lineNumber: number, reason: string, quantity: number) =>
    call<ReturnRequest>(`/orders/${encodeURIComponent(orderNumber)}/returns`, {
      method: 'POST',
      // The idempotency key makes retries safe: the backend returns the existing RMA.
      headers: { 'Idempotency-Key': `${orderNumber}:${lineNumber}` },
      body: JSON.stringify({ lineNumber, reason, quantity }),
    }),
};
