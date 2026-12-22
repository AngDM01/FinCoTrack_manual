/** Form-only fields stay out of these API request types. */
export interface RegisterRequest {
  name: string
  lastName: string
  nickName: string
  email: string
  password: string
  confirmedPassword: string
}
