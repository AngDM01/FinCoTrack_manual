<script setup lang="ts">
  import { reactive, ref } from 'vue'

  import BrandBanner from '../../components/banner.vue'
  import Footer from '../../components/footer.vue'
  import { useAlertStore } from '../../stores/alert'
  import { ApiError } from '../../services/apiClient'
  import { registerUser } from '../../services/authService'
  import AuthTabs, { type AuthMode } from './components/authTabs.vue'
  import type { RegisterRequest } from '../../types/auth'

  // Variables
  type RegisterForm = RegisterRequest

  const activeTab = ref<AuthMode>('login')
  const alerts = useAlertStore()
  const isRegistering = ref(false)
  const showPassword = ref(false)

  const registerData = reactive<RegisterForm>({
    name: '',
    lastName: '',
    nickName: '',
    email: '',
    password: '',
    confirmedPassword: '',
  })

  const registrationFields: (keyof RegisterForm)[] = [
    'name',
    'lastName',
    'nickName',
    'email',
    'password',
    'confirmedPassword',
  ]
  const registrationErrorFields = reactive<Record<keyof RegisterForm, string[]>>({
    name: [],
    lastName: [],
    nickName: [],
    email: [],
    password: [],
    confirmedPassword: [],
  })

  // Functions
  const clearRegistrationErrors = (): void => {
    for (const field of registrationFields) {
      registrationErrorFields[field] = []
    }
  }

  const fieldErrors = (field: keyof RegisterForm): string[] => registrationErrorFields[field]

  const sendRegister = async (): Promise<void> => {
    alerts.dismissAlert()
    clearRegistrationErrors()

    if (registerData.password !== registerData.confirmedPassword) {
      registrationErrorFields.confirmedPassword = ['Las contraseñas no coinciden.']
      return
    }

    isRegistering.value = true
    try {
      const response = await registerUser({
        name: registerData.name,
        lastName: registerData.lastName,
        nickName: registerData.nickName,
        email: registerData.email,
        password: registerData.password,
        confirmedPassword: registerData.confirmedPassword
      })

      alerts.showAlert(
        response.message + '. Registro exitoso. Intente iniciar sesión.',
        'success',
      )
        
      registerData.password = ''
      registerData.confirmedPassword = ''
    } catch (error) {
      if (error instanceof ApiError) {
        let hasFieldErrors = false
        const unmatchedMessages: string[] = []

        if (error.status === 400 && error.validationErrors) {
          for (const [field, messages] of Object.entries(error.validationErrors)) {
            const formField = registrationFields.find(
              name => name.toLowerCase() === field.toLowerCase(),
            )

            if (formField && messages.length > 0) {
              registrationErrorFields[formField].push(...messages)
              hasFieldErrors = true
            } else if (!formField) {
              unmatchedMessages.push(...messages.map(message => field ? `${field}: ${message}` : message))
            }
          }
        }

        if (unmatchedMessages.length > 0) {
          alerts.showAlert(unmatchedMessages.join(' '), 'error')
        } else if (!hasFieldErrors) {
          alerts.showAlert(error.message, 'error')
        }
      } else {
        alerts.showAlert(
          'No se pudo completar el registro. Verifica la conexión e intenta de nuevo.',
          'error',
        )
      }
    } finally {
      isRegistering.value = false
    }
  }
</script>

<template>
  <div class="split-layout">
    <div class="split-layout-left">
      <BrandBanner />
    </div>

    <div class="split-layout-right">
      <!-- tabs -->
      <div class="">
        <AuthTabs v-model="activeTab" />
      </div>

      <!-- forms -->
      <div class="auth-form-container">
        <div v-if="activeTab === 'login'">
        </div>
        <div v-else class="register-placeholder">
          <!-- Register form -->
          <form class="auth-form" @submit.prevent="sendRegister">
            <header class="auth-form-header">
              <h1>Crea una cuenta</h1>
              <p>Crea una cuenta para consultar tus gastos y presupuestos.</p>
            </header>

            <div class="auth-form-fields">
              <!-- nameFields -->
              <div class="name-fields">
                <!-- name -->
                <label class="form-field">
                  <span>Nombre</span>
                  <input
                    v-model="registerData.name"
                    type="text"
                    name="name"
                    autocomplete="name"
                    placeholder="Tu nombre"
                    :aria-invalid="fieldErrors('name').length > 0"
                    :aria-describedby="fieldErrors('name').length ? 'name-error' : undefined"
                    required
                  />
                  <span v-if="fieldErrors('name').length" id="name-error" class="field-error" role="alert">
                    {{ fieldErrors('name').join(' ') }}
                  </span>
                </label>

                <!-- lastNames -->
                <label class="form-field">
                  <span>Apellidos</span>
                  <input
                    v-model="registerData.lastName"
                    type="text"
                    name="lastName"
                    autocomplete="family-name"
                    placeholder="Tus apellidos"
                    :aria-invalid="fieldErrors('lastName').length > 0"
                    :aria-describedby="fieldErrors('lastName').length ? 'last-name-error' : undefined"
                    required
                  />
                  <span v-if="fieldErrors('lastName').length" id="last-name-error" class="field-error" role="alert">
                    {{ fieldErrors('lastName').join(' ') }}
                  </span>
                </label>
              </div>
              
              <!-- nickname -->
              <label class="form-field">
              <span>Apodo</span>
              <input
                v-model="registerData.nickName"
                type="text"
                name="nickname"
                autocomplete="nickname"
                placeholder="Tu apodo"
                :aria-invalid="fieldErrors('nickName').length > 0"
                :aria-describedby="fieldErrors('nickName').length ? 'nickname-error' : undefined"
                required
              />
              <span v-if="fieldErrors('nickName').length" id="nickname-error" class="field-error" role="alert">
                {{ fieldErrors('nickName').join(' ') }}
              </span>
              </label>

              <!-- email -->
              <label class="form-field">
              <span>Correo electrónico</span>
              <input
                v-model="registerData.email"
                type="email"
                name="email"
                autocomplete="email"
                placeholder="correo@ejemplo.com"
                :aria-invalid="fieldErrors('email').length > 0"
                :aria-describedby="fieldErrors('email').length ? 'email-error' : undefined"
                required
              />
              <span  v-if="fieldErrors('email').length" id="email-error" class="field-error" role="alert">
                {{ fieldErrors('email').join(' ') }}
              </span>
              </label>

              <!-- password -->
              <label class="form-field">
                <span>Contraseña</span>
                <span class="password-input">
                  <input
                    v-model="registerData.password"
                    :type="showPassword ? 'text' : 'password'"
                    name="password"
                    autocomplete="new-password"
                    placeholder="Escribe tu contraseña"
                    :aria-invalid="fieldErrors('password').length > 0"
                    :aria-describedby="fieldErrors('password').length ? 'password-error' : undefined"
                    required
                  />
                  <button
                    class="password-input-toggle"
                    type="button"
                    :aria-label="showPassword ? 'Ocultar contraseña' : 'Mostrar contraseña'"
                    :aria-pressed="showPassword"
                    @click="showPassword = !showPassword"
                  >
                    <svg viewBox="0 0 24 24" aria-hidden="true">
                      <path d="M2.5 12s3.4-6 9.5-6 9.5 6 9.5 6-3.4 6-9.5 6-9.5-6-9.5-6Z" />
                      <circle cx="12" cy="12" r="2.5" />
                    </svg>
                  </button>
                </span>
                <span v-if="fieldErrors('password').length" id="password-error" class="field-error" role="alert">
                  {{ fieldErrors('password').join(' ') }}
                </span>
              </label>

              <!-- confirmedPassword -->
               <label class="form-field">
                <span>Confirmar contraseña</span>
                <span class="password-input">
                  <input
                    v-model="registerData.confirmedPassword"
                    :type="showPassword ? 'text' : 'password'"
                    name="confirmedPassword"
                    autocomplete="new-password"
                    placeholder="Confirma tu contraseña"
                    :aria-invalid="fieldErrors('confirmedPassword').length > 0"
                    :aria-describedby="fieldErrors('confirmedPassword').length ? 'confirmed-password-error' : undefined"
                    required
                  />
                  <button
                    class="password-input-toggle"
                    type="button"
                    :aria-label="showPassword ? 'Ocultar contraseña' : 'Mostrar contraseña'"
                    :aria-pressed="showPassword"
                    @click="showPassword = !showPassword"
                  >
                    <svg viewBox="0 0 24 24" aria-hidden="true">
                      <path d="M2.5 12s3.4-6 9.5-6 9.5 6 9.5 6-3.4 6-9.5 6-9.5-6-9.5-6Z" />
                      <circle cx="12" cy="12" r="2.5" />
                    </svg>
                  </button>
                </span>
                <span v-if="fieldErrors('confirmedPassword').length" id="confirmed-password-error" class="field-error" role="alert">
                  {{ fieldErrors('confirmedPassword').join(' ') }}
                </span>
              </label>
            </div>

            <button class="submit-button" type="submit" :disabled="isRegistering">
              {{ isRegistering ? 'Creando cuenta…' : 'Registrarse' }}
            </button>

            <p class="privacy-note">
              <svg viewBox="0 0 24 24" aria-hidden="true">
                <rect x="5.5" y="10" width="13" height="10" rx="2" />
                <path d="M8.5 10V7a3.5 3.5 0 0 1 7 0v3M12 14v2" />
              </svg>
              Tus datos solo son visibles para ti.
            </p>
          </form>
        </div>
      </div>

      <!-- footer -->
      <Footer align="between">
        <span>© FinCoTrack</span>
        <span>Angel Mena Coudin | 2026</span>
        <span>Contacto: angmedco@gmail.com</span>
      </Footer>
    </div>
  </div>
</template>

<style lang="scss" scoped>
  .split-layout {
    display: flex;
    flex-direction: column;
    flex: 1;
    width: 100%;
    min-height: 100dvh;

    @media (min-width: $breakpoint-md) {
      flex-direction: row;
    }

    &-left {
      min-width: 0;
      flex: 1 1 0%;
      display: flex;
    }

    &-right {
      min-width: 0;
      flex: 1.1 1 0%;
      display: flex;
      flex-direction: column;
      align-items: center;
      gap: $gp-3;
      background: $cl-3;
      padding: $pd-8;
    }
  }

  .auth-form-container {
    width: $wd-1;
    margin-bottom: auto;
    padding-block: $gp-7;
  }

  .auth-form {
    display: flex;
    flex-direction: column;
    gap: $gp-7;

    &-header {
      margin-bottom: $gp-1;

      h1 {
        color: $cl-6;
        font-size: $fs-13;
        font-weight: $fw-2;
        letter-spacing: -0.045em;
      }

      p {
        margin-top: 0.55rem;
        color: $cl-8;
        font-size: $fs-11;
        line-height: 1.5;
      }
    }

    &-fields {
      display: flex;
      flex-direction: column;
      gap: $gp-3;
    }
  }

  .form-field {
    display: flex;
    flex-direction: column;
    gap: 0.45rem;
    color: $cl-6;
    font-size: $fs-9;
    font-weight: $fw-1;

    input {
      width: 100%;
      min-height: 2.8rem;
      padding: 0.75rem 0.85rem;
      border: 1px solid #b8c4d5;
      border-radius: 0.35rem;
      outline: none;
      background: $cl-7;
      color: $cl-6;
      font: inherit;
      font-size: $fs-9;
      font-weight: 400;
      transition: border-color 0.15s ease, box-shadow 0.15s ease;

      &::placeholder { color: $cl-8; opacity: 1; }
      &:focus { border-color: $cl-10; box-shadow: 0 0 0 3px rgba($cl-9, 0.12); }
    }
  }

  .field-error {
    color: $cl-14;
    font-size: $fs-9;
    line-height: 1.5;
  }

  .name-fields {
    display: grid;
    grid-template-columns: repeat(2, minmax(0, 1fr));
    gap: $gp-3;

    @media (max-width: 36rem) {
      grid-template-columns: 1fr;
    }
  }
  
  .password-input {
    position: relative;
    display: block;

    input { padding-right: 2.8rem; }

    &-toggle {
      position: absolute;
      top: 50%;
      right: 0.7rem;
      display: grid;
      place-items: center;
      width: 1.6rem;
      height: 1.6rem;
      padding: 0;
      transform: translateY(-50%);
      border: 0;
      background: transparent;
      color: $cl-8;
      cursor: pointer;

      svg { width: 1rem; fill: none; stroke: currentColor; stroke-width: 1.7; }
      &:focus-visible { outline: 2px solid $cl-1; outline-offset: 2px; }
    }
  }

  .forgot-password {
    align-self: flex-end;
    margin-top: -0.15rem;
    color: $cl-4;
    font-size: $fs-9;
    font-weight: $fw-1;
    text-decoration: none;

    &:hover { color: $cl-9; text-decoration: underline; }
    &:focus-visible { outline: 2px solid $cl-1; outline-offset: 3px; }
  }

  .submit-button {
    min-height: 2.9rem;
    border: 0;
    border-radius: 0.35rem;
    background: $cl-9;
    color: $cl-7;
    font: inherit;
    font-size: $fs-9;
    font-weight: $fw-1;
    cursor: pointer;
    transition: background-color 0.15s ease, transform 0.15s ease;

    &:disabled { cursor: wait; opacity: 0.7; }
    &:hover:not(:disabled) { background: $cl-1; }
    &:active { transform: translateY(1px); }
    &:focus-visible { outline: 3px solid rgba($cl-9, 0.28); outline-offset: 3px; }
  }

  .privacy-note {
    display: flex;
    align-items: center;
    justify-content: center;
    gap: 0.45rem;
    color: $cl-8;
    font-size: $fs-9;

    svg {
      width: 0.9rem;
      height: 0.9rem;
      fill: none;
      stroke: currentColor;
      stroke-linecap: round;
      stroke-linejoin: round;
      stroke-width: 1.5;
    }
  }

  .split-layout-right > div:first-of-type {
    width: $wd-1;
    justify-content: flex-start;
  }
</style>
