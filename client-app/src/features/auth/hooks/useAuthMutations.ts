import { useMutation } from "@tanstack/react-query";
import { useApiFormErrors } from "../../../shared/hooks/useApiFormErrors";
import {
  confirmEmail,
  forgotPassword,
  registerUser,
  resendConfirmEmail,
  resetPassword,
} from "../services/authService";
import { useNavigate } from "react-router";
import { useAuth } from "./useAuth";
import type { LoginRequest, Role } from "../types/authTypes";

interface UseAuthMutationsOptions {
  onLoginSuccess?: (roles: Role[]) => void;
}

export function useAuthMutations({
  onLoginSuccess,
}: UseAuthMutationsOptions = {}) {
  const navigate = useNavigate();
  const { login } = useAuth();

  const {
    generalError,
    fieldErrors,
    handleApiError,
    clearFieldError,
    clearAllErrors,
  } = useApiFormErrors();

  const confirmEmailMutation = useMutation({
    mutationFn: confirmEmail,
    onMutate: clearAllErrors,

    onSuccess: () => {
      navigate("/auth/login?verified=true", { replace: true });
    },

    onError: handleApiError,
  });

  const forgotPasswordMutation = useMutation({
    mutationFn: forgotPassword,
    onMutate: clearAllErrors,
    onError: handleApiError,
  });

  const loginMutation = useMutation({
    mutationFn: ({ email, password }: LoginRequest) => login(email, password),

    onMutate: clearAllErrors,

    onSuccess: (user) => {
      onLoginSuccess?.(user.roles);
    },

    onError: handleApiError,
  });

  const registerMutation = useMutation({
    mutationFn: registerUser,
    onMutate: clearAllErrors,
    onError: handleApiError,
  });

  const resendConfirmEmailMutation = useMutation({
    mutationFn: resendConfirmEmail,
    onMutate: clearAllErrors,
    onError: handleApiError,
  });

  const resetPasswordMutation = useMutation({
    mutationFn: resetPassword,
    onMutate: clearAllErrors,
    onError: handleApiError,
  });

  return {
    confirmEmailMutation,
    forgotPasswordMutation,
    loginMutation,
    registerMutation,
    resendConfirmEmailMutation,
    resetPasswordMutation,

    generalError,
    fieldErrors,
    handleApiError,
    clearFieldError,
    clearAllErrors,
  };
}
