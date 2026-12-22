export interface ApiErrorBody {
  title?: string
  detail?: string
  message?: string
  errors?: Record<string, string[]>
}

export class ApiError extends Error {
  readonly status: number
  readonly validationErrors?: Record<string, string[]>
  readonly responseBody: unknown

  constructor(
    message: string,
    status: number,
    validationErrors?: Record<string, string[]>,
    responseBody?: unknown,
  ) {
    super(message)
    this.name = 'ApiError'
    this.status = status
    this.validationErrors = validationErrors
    this.responseBody = responseBody
  }
}

type CsrfTokenProvider = () => string | undefined

const apiBaseUrl = (import.meta.env.VITE_API_BASE_URL || '/api').replace(/\/$/, '')
let csrfTokenProvider: CsrfTokenProvider = () => undefined

/** Connect the token source supplied by the backend's CSRF configuration. */
export function configureCsrfTokenProvider(provider: CsrfTokenProvider): void {
  csrfTokenProvider = provider
}

export async function apiRequest<TResponse>(
  path: string,
  init: RequestInit = {},
): Promise<TResponse> {
  const method = (init.method || 'GET').toUpperCase()
  const headers = new Headers(init.headers)
  headers.set('Accept', 'application/json')

  if (init.body && !(init.body instanceof FormData) && !headers.has('Content-Type')) {
    headers.set('Content-Type', 'application/json')
  }

  if (!['GET', 'HEAD', 'OPTIONS'].includes(method)) {
    const csrfToken = csrfTokenProvider()
    if (csrfToken) headers.set('X-CSRF-Token', csrfToken)
  }

  const response = await fetch(`${apiBaseUrl}/${path.replace(/^\//, '')}`, {
    ...init,
    method,
    headers,
    credentials: 'include',
  })

  if (response.status === 204) return undefined as TResponse

  const contentType = response.headers.get('content-type') || ''
  const body: unknown = contentType.includes('application/json') || contentType.includes('+json')
    ? await response.json()
    : await response.text()

  if (!response.ok) {
    const errorBody = typeof body === 'object' && body !== null
      ? body as ApiErrorBody
      : undefined
    throw new ApiError(
      errorBody?.detail || errorBody?.message || errorBody?.title || `Request failed (${response.status})`,
      response.status,
      errorBody?.errors,
      body,
    )
  }

  return body as TResponse
}

export function apiPost<TRequest, TResponse>(path: string, payload: TRequest): Promise<TResponse> {
  return apiRequest<TResponse>(path, {
    method: 'POST',
    body: JSON.stringify(payload),
  })
}
