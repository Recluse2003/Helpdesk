import React, { useState } from "react";
import { AuthFormInput } from "../components/AuthFormInput/AuthFormInput";
import { useNavigate, useSearchParams } from "react-router";
import { Link } from "react-router";
import { getAuthenticatedUserPath } from "../../../shared/utils/authUtils";
import styles from "./Auth.module.css";
import { useAuthMutations } from "../hooks/useAuthMutations";

export default function LoginPage() {
  const navigate = useNavigate();
  const [searchParams, setSearchParams] = useSearchParams();

  const [email, setEmail] = useState<string>("");
  const [password, setPassword] = useState<string>("");

  const { loginMutation, generalError, fieldErrors, clearFieldError } =
    useAuthMutations({
      onLoginSuccess: (roles) => {
        navigate(getAuthenticatedUserPath(roles));
      },
    });

  function handleSubmit(e: React.FormEvent<HTMLFormElement>) {
    e.preventDefault();

    if (searchParams.has("verified")) {
      setSearchParams({}, { replace: true });
    }

    loginMutation.mutate({ email, password });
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
          disabled={loginMutation.isPending}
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
          disabled={loginMutation.isPending}
          errors={fieldErrors.password}
          autoComplete="current-password"
        />

        <Link to="/auth/forgot-password">Forgot your password?</Link>

        <button type="submit" disabled={loginMutation.isPending}>
          {loginMutation.isPending ? "Logging in..." : "Log In"}
        </button>

        <p>
          Do not have an account? <br />
          <Link to="/auth/sign-up">Sign up!</Link>
        </p>
      </form>
    </>
  );
}
