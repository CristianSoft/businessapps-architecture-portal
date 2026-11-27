/**
 * dataverseClient.ts: minimal, production-minded Dataverse Web API client for Node.js.
 *
 * - Authenticates with DefaultAzureCredential (managed identity in Azure, developer login locally)
 * - Retries service-protection limit errors (429) honouring Retry-After
 * - Supports idempotent upsert by alternate key
 * - Pages through results with @odata.nextLink
 *
 * Author: Engineer Verduga
 */
import { DefaultAzureCredential, type TokenCredential } from '@azure/identity';

export interface DataverseClientOptions {
  /** e.g. https://contoso.crm.dynamics.com */
  environmentUrl: string;
  credential?: TokenCredential;
  maxRetries?: number;
}

export class DataverseClient {
  private readonly baseUrl: string;
  private readonly scope: string;
  private readonly credential: TokenCredential;
  private readonly maxRetries: number;

  constructor(opts: DataverseClientOptions) {
    const url = opts.environmentUrl.replace(/\/$/, '');
    this.baseUrl = `${url}/api/data/v9.2`;
    this.scope = `${url}/.default`;
    this.credential = opts.credential ?? new DefaultAzureCredential();
    this.maxRetries = opts.maxRetries ?? 5;
  }

  /** Retrieve rows with an OData query, e.g. ("accounts", "$select=name&$filter=statecode eq 0"). */
  async *list<T>(entitySet: string, query: string, pageSize = 500): AsyncGenerator<T> {
    let url: string | undefined = `${this.baseUrl}/${entitySet}?${query}`;
    while (url) {
      const res = await this.send('GET', url, undefined, { Prefer: `odata.maxpagesize=${pageSize}` });
      const body = (await res.json()) as { value: T[]; '@odata.nextLink'?: string };
      for (const row of body.value) yield row;
      url = body['@odata.nextLink'];
    }
  }

  /**
   * Create-or-update by alternate key: PATCH /accounts(ctso_externalid='A-1001').
   * Safe to retry: the same key always targets the same row.
   */
  async upsertByKey(entitySet: string, key: Record<string, string | number>, data: object): Promise<void> {
    const keyExpr = Object.entries(key)
      .map(([k, v]) => (typeof v === 'number' ? `${k}=${v}` : `${k}='${String(v).replace(/'/g, "''")}'`))
      .join(',');
    await this.send('PATCH', `${this.baseUrl}/${entitySet}(${keyExpr})`, data);
  }

  /** Invoke an unbound custom API / action, e.g. ctso_SubmitDiscountApproval. */
  async callAction<T>(name: string, parameters: object): Promise<T> {
    const res = await this.send('POST', `${this.baseUrl}/${name}`, parameters);
    return res.status === 204 ? (undefined as T) : ((await res.json()) as T);
  }

  private async send(method: string, url: string, body?: object, extraHeaders: Record<string, string> = {}): Promise<Response> {
    for (let attempt = 0; ; attempt++) {
      const token = await this.credential.getToken(this.scope);
      if (!token) throw new Error('Failed to acquire a Dataverse token');

      const res = await fetch(url, {
        method,
        headers: {
          Authorization: `Bearer ${token.token}`,
          Accept: 'application/json',
          'Content-Type': 'application/json; charset=utf-8',
          'OData-MaxVersion': '4.0',
          'OData-Version': '4.0',
          ...extraHeaders,
        },
        body: body ? JSON.stringify(body) : undefined,
      });

      if (res.ok) return res;

      const retryable = res.status === 429 || res.status === 503 || res.status === 502;
      if (retryable && attempt < this.maxRetries) {
        // Service protection limits return Retry-After in seconds.
        const retryAfter = Number(res.headers.get('Retry-After')) || 2 ** attempt;
        await new Promise((r) => setTimeout(r, retryAfter * 1000));
        continue;
      }

      const detail = await res.text();
      throw new Error(`Dataverse ${method} ${url} failed: ${res.status} ${detail}`);
    }
  }
}

// Example usage
if (process.argv[1]?.endsWith('dataverseClient.js')) {
  const dv = new DataverseClient({ environmentUrl: process.env.DATAVERSE_URL! });
  await dv.upsertByKey('accounts', { ctso_externalid: 'A-1001' }, { name: 'Fabrikam Ltd.', telephone1: '+593 2 000 0000' });
  for await (const acc of dv.list<{ name: string }>('accounts', '$select=name&$filter=statecode eq 0&$top=10')) {
    console.log(acc.name);
  }
}
