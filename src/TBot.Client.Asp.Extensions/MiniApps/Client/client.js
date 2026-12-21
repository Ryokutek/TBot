const baseUrl = new URL('.', import.meta.url);

export class MiniAppError extends Error {
    constructor(error, description, status) {
        super(description ?? error);
        this.name = 'MiniAppError';
        this.error = error;
        this.status = status;
    }
}

export const webApp = globalThis.Telegram?.WebApp ?? null;

export function authorization() {
    return `MiniApp ${webApp?.initData ?? ''}`;
}

export async function call(action, payload, { signal } = {}) {
    const headers = { Authorization: authorization() };
    const request = { method: 'POST', headers, signal };

    if (payload !== undefined) {
        headers['Content-Type'] = 'application/json';
        request.body = JSON.stringify(payload);
    }

    const response = await fetch(new URL(encodeURIComponent(action), baseUrl), request);
    const body = await response.json().catch(() => null);

    if (!body?.ok) {
        throw new MiniAppError(body?.error ?? 'bad_response', body?.description, response.status);
    }

    return body.result;
}
