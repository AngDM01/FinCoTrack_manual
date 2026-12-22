import { apiPost, apiRequest, configureCsrfTokenProvider } from './apiClient'
import type { RegisterRequest } from '../types/auth'

interface AntiforgeryTokenResponse {
  requestToken: string
}

interface RegisterResponse {
  message: string
}

let csrfToken: string | undefined
configureCsrfTokenProvider(() => csrfToken)

export async function registerUser(request: RegisterRequest): Promise<RegisterResponse> {
  const token = await apiRequest<AntiforgeryTokenResponse>('antiforgery')
  csrfToken = token.requestToken

  return apiPost<RegisterRequest, RegisterResponse>('users/register', request)
}
