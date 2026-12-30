import type {
  ConfirmEmailRequest,
  ForgotPasswordRequest,
  LoginRequest,
  LoginResponse,
  RefreshResponse,
  RegisterRequest,
  ResendConfirmEmailRequest,
  ResetPasswordRequest,
  User,
} from "../types/authTypes";
import { authApi } from "../../../shared/services/axiosInstances";
import { api } from "../../../shared/services/api";
import { setAccessToken } from "../../../shared/services/tokenStore";

let refreshPromise: Promise<string> | null = null;

export async function confirmEmail(
  request: ConfirmEmailRequest,
): Promise<void> {
  await authApi.post("/auth/confirm-email", null, {
    params: {
      userId: request.userId,
      code: request.code,
    },
  });
}

export async function forgotPassword(
  request: ForgotPasswordRequest,
): Promise<void> {
  await authApi.post("/auth/forgot-password", request);
}

export async function getCurrentUser(): Promise<User> {
  const { data } = await api.get<User>("/auth/me");
  return data;
}

export async function loginUser(request: LoginRequest): Promise<LoginResponse> {
  const { data } = await authApi.post<LoginResponse>("/auth/login", request);

  setAccessToken(data.accessToken);

  return data;
}

export async function logoutUser(): Promise<void> {
  await authApi.post("/auth/logout");
}

export async function refreshAccessToken(): Promise<string> {
  if (!refreshPromise) {
    refreshPromise = api
      .post<RefreshResponse>("/auth/refresh")
      .then((response) => {
        const newAccessToken = response.data.accessToken;
        setAccessToken(newAccessToken);
        return newAccessToken;
      })
      .finally(() => {
        refreshPromise = null;
      });
  }

  return refreshPromise;
}

export async function registerUser(request: RegisterRequest): Promise<void> {
  await authApi.post("/auth/register", request);
}

export async function resendConfirmEmail(
  request: ResendConfirmEmailRequest,
): Promise<void> {
  await api.post("/auth/resend-confirmation-email", request);
}

export async function resetPassword(
  request: ResetPasswordRequest,
): Promise<void> {
  await authApi.post("/auth/reset-password", request);
}
