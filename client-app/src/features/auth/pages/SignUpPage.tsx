import React, { useState } from "react";
import { AuthFormInput } from "../components/AuthFormInput/AuthFormInput";
import { Link } from "react-router";
import styles from "./Auth.module.css";
import { useAuthMutations } from "../hooks/useAuthMutations";

export default function SignUpPage() {
  const [email, setEmail] = useState<string>("");
  const [displayName, setDisplayName] = useState<string>("");
  const [password, setPassword] = useState<string>("");
  const [confirmPassword, setConfirmPassword] = useState<string>("");
  const [confirmPasswordError, setConfirmPasswordError] = useState<string[]>(
    [],
  );

  const {
    registerMutation,
    generalError,
    fieldErrors,
    clearFieldError,
    clearAllErrors,
  } = useAuthMutations();

  async function handleSubmit(e: React.FormEvent<HTMLFormElement>) {
    e.preventDefault();
    clearAllErrors();
    setConfirmPasswordError([]);

    if (password != confirmPassword) {
      setConfirmPasswordError(["The passwords do not match."]);
      return;
    }

    registerMutation.mutate({ displayName, email, password });
  }

  if (registerMutation.isSuccess) {
    return (
      <>
        <h2>Check your email</h2>
        <hr />
        <div role="status">
          <p>
            We've sent a verification link to <strong>{email}</strong>. Please
            click the link in that email to activate your account before logging
            in.
          </p>
          <Link to="/auth/login">Go to Log In</Link>
        </div>
      </>
    );
  }

  return (
    <>
      <h2>Sign Up</h2>
      <hr />
      <form onSubmit={handleSubmit} noValidate>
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
          disabled={registerMutation.isPending}
          errors={fieldErrors.email}
          autoComplete="username"
        />

        <AuthFormInput
          id="displayName"
          label="Display Name"
          type="text"
          value={displayName}
          onChange={(e) => {
            setDisplayName(e.target.value);
            clearFieldError("displayName");
          }}
          disabled={registerMutation.isPending}
          errors={fieldErrors.email}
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
          disabled={registerMutation.isPending}
          errors={fieldErrors.password}
          autoComplete="new-password"
        />

        <AuthFormInput
          id="confirmPassword"
          label="Confirm password"
          type="password"
          value={confirmPassword}
          onChange={(e) => {
            setConfirmPassword(e.target.value);
            setConfirmPasswordError([]);
          }}
          disabled={registerMutation.isPending}
          errors={confirmPasswordError}
          autoComplete="new-password"
        />

        <button type="submit" disabled={registerMutation.isPending}>
          {registerMutation.isPending ? "Signing up..." : "Sign Up"}
        </button>

        <p>
          Already have an account?
          <br />
          <Link to="/auth/login">Log in!</Link>
        </p>
      </form>
    </>
  );
}
