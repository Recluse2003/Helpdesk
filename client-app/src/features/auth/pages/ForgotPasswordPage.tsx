import React, { useState } from "react";
import { AuthFormInput } from "../components/AuthFormInput/AuthFormInput";
import { Link } from "react-router";
import styles from "./Auth.module.css";
import { useAuthMutations } from "../hooks/useAuthMutations";

export default function ForgotPasswordPage() {
  const [email, setEmail] = useState<string>("");

  const { forgotPasswordMutation, generalError, fieldErrors, clearFieldError } =
    useAuthMutations();

  async function handleSubmit(e: React.FormEvent<HTMLFormElement>) {
    e.preventDefault();
    forgotPasswordMutation.mutate({ email });
  }

  if (forgotPasswordMutation.isSuccess) {
    return (
      <>
        <h2>Check your email</h2>
        <hr />
        <div role="status">
          <p>
            We've sent a reset password link to <strong>{email}</strong>. Please
            click the link in that email to reset the password to you account.
          </p>
          <Link to="/login">Go to Log In</Link>
        </div>
      </>
    );
  }

  return (
    <>
      <h2>Forgot your password?</h2>
      <hr />
      <p>
        Enter the email you used to sign up and we will send you a link to set a
        new password
      </p>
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
          disabled={forgotPasswordMutation.isPending}
          errors={fieldErrors.email}
          autoComplete="email"
        />

        <button type="submit" disabled={forgotPasswordMutation.isPending}>
          {forgotPasswordMutation.isPending
            ? "Submitting email..."
            : "Submit Email"}
        </button>

        <p>
          Know the password to your account?
          <br />
          <Link to="/auth/login">Log in!</Link>
        </p>
      </form>
    </>
  );
}
