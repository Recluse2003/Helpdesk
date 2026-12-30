export const Role = {
  ADMINISTRATOR: "Administrator",
  SUPPORT_AGENT: "SupportAgent",
  CUSTOMER: "Customer",
} as const;

export type Role = (typeof Role)[keyof typeof Role];

export interface User {
  id: string;
  email: string;
  displayName: string;
  roles: Role[];
}

export interface RefreshResponse {
  accessToken: string;
}

export interface LoginRequest {
  email: string;
  password: string;
}

export interface LoginResponse {
  accessToken: string;
}

export interface ConfirmEmailRequest {
  userId: string;
  code: string;
}

export interface RegisterRequest {
  displayName: string;
  email: string;
  password: string;
}

export interface ForgotPasswordRequest {
  email: string;
}

export interface ResendConfirmEmailRequest {
  email: string;
}

export interface ResetPasswordRequest {
  userId: string;
  code: string;
  newPassword: string;
}
