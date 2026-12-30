const baseUrl = new URL('.', import.meta.url);
const silenceLimit = 35000;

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
    const response = await fetch(new URL(encodeURIComponent(action), baseUrl), createRequest(payload, signal));
    const body = await response.json().catch(() => null);

    if (!body?.ok) {
        throw createError(body, response.status);
    }

    return body.result;
}

export async function* stream(name, payload, { signal } = {}) {
    if (signal?.aborted) {
        return;
    }

    const controller = new AbortController();
    const abort = () => controller.abort();
    const url = new URL(`stream/${encodeURIComponent(name)}`, baseUrl);
    const request = createRequest(payload, controller.signal);
    signal?.addEventListener('abort', abort);

    try {
        const response = await waitFor(fetch(url, request), abort);

        if (!isEventStream(response)) {
            throw createError(await waitFor(response.json().catch(() => null), abort), response.status);
        }

        for await (const event of readEvents(response.body.getReader(), abort)) {
            if (signal?.aborted) {
                return;
            }

            yield event;
        }
    } catch (error) {
        if (signal?.aborted) {
            return;
        }

        throw error instanceof MiniAppError ? error : new MiniAppError('stream_lost', 'Stream connection is lost', 0);
    } finally {
        signal?.removeEventListener('abort', abort);
        abort();
    }
}

function createRequest(payload, signal) {
    const headers = { Authorization: authorization() };
    const request = { method: 'POST', headers, signal };

    if (payload !== undefined) {
        headers['Content-Type'] = 'application/json';
        request.body = JSON.stringify(payload);
    }

    return request;
}

function createError(body, status) {
    return new MiniAppError(body?.error ?? 'bad_response', body?.description, status);
}

function isEventStream(response) {
    return response.ok && (response.headers.get('Content-Type') ?? '').startsWith('text/event-stream');
}

async function waitFor(operation, onSilence) {
    const timer = setTimeout(onSilence, silenceLimit);
    try {
        return await operation;
    } finally {
        clearTimeout(timer);
    }
}

async function* readEvents(reader, onSilence) {
    const decoder = new TextDecoder();
    let text = '';

    while (true) {
        const { done, value } = await waitFor(reader.read(), onSilence);
        if (done) {
            return;
        }

        text += decoder.decode(value, { stream: true });
        const blocks = text.split('\n\n');
        text = blocks.pop();
        yield* blocks.map(parseEvent).filter(event => event !== null);
    }
}

function parseEvent(block) {
    let name = null;
    let data = null;

    for (const line of block.split('\n')) {
        if (line.startsWith('event: ')) {
            name = line.slice('event: '.length);
        } else if (line.startsWith('data: ')) {
            data = line.slice('data: '.length);
        }
    }

    return name === null ? null : { name, data: JSON.parse(data) };
}
