import React, { useState } from "react";
import { useApiFormErrors } from "../../../shared/hooks/useApiFormErrors";
import { AuthFormInput } from "../components/AuthFormInput/AuthFormInput";
import { useNavigate, useSearchParams } from "react-router";
import { Link } from "react-router";
import { getAuthenticatedUserPath } from "../../../shared/utils/authUtils";
import styles from "./Auth.module.css";
import { useAuth } from "../hooks/useAuth";

export default function LoginPage() {
  const { login } = useAuth();
  const navigate = useNavigate();
  const [searchParams, setSearchParams] = useSearchParams();

  const [email, setEmail] = useState<string>("");
  const [password, setPassword] = useState<string>("");
  const [isLoading, setIsLoading] = useState<boolean>(false);

  const {
    generalError,
    fieldErrors,
    handleApiError,
    clearFieldError,
    clearAllErrors,
  } = useApiFormErrors();

  async function handleSubmit(e: React.FormEvent<HTMLFormElement>) {
    e.preventDefault();
    clearAllErrors();

    if (searchParams.has("verified")) {
      setSearchParams({}, { replace: true });
    }

    setIsLoading(true);

    try {
      const loggedInUser = await login(email, password);

      navigate(getAuthenticatedUserPath(loggedInUser.roles));
    } catch (err: unknown) {
      handleApiError(err);
    } finally {
      setIsLoading(false);
    }
  }

  return (
    <>
      <h2>Log In</h2>
      <hr />
      <form onSubmit={handleSubmit} noValidate>
        {searchParams.get("verified") === "true" && (
          <div role="status" className={styles.success}>
            Account email has been confirmed. You may now log in!
          </div>
        )}

        {generalError && (
          <div role="alert" className={styles.error}>
            {generalError}
          </div>
        )}

        <AuthFormInput
          id="email"
          label="Email"
          type="email"
          value={email}
          onChange={(e) => {
            setEmail(e.target.value);
            clearFieldError("email");
          }}
          disabled={isLoading}
          errors={fieldErrors.email}
          autoComplete="username"
        />

        <AuthFormInput
          id="password"
          label="Password"
          type="password"
          value={password}
          onChange={(e) => {
            setPassword(e.target.value);
            clearFieldError("password");
          }}
          disabled={isLoading}
          errors={fieldErrors.password}
          autoComplete="current-password"
        />

        <Link to="/auth/forgot-password">Forgot your password?</Link>

        <button type="submit" disabled={isLoading}>
          {isLoading ? "Logging in..." : "Log In"}
        </button>

        <p>
          Do not have an account? <br />
          <Link to="/auth/sign-up">Sign up!</Link>
        </p>
      </form>
    </>
  );
}
