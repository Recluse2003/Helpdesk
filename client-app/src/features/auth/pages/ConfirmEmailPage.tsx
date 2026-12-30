import React, { useEffect, useState } from "react";
import { AuthFormInput } from "../components/AuthFormInput/AuthFormInput";
import styles from "./Auth.module.css";
import { Link, useSearchParams } from "react-router";
import { useAuthMutations } from "../hooks/useAuthMutations";

export default function ConfirmEmailPage() {
  const [searchParams] = useSearchParams();

  const userId = searchParams.get("userId");
  const code = searchParams.get("code");

  const [email, setEmail] = useState<string>("");

  const {
    confirmEmailMutation,
    resendConfirmEmailMutation,
    generalError,
    fieldErrors,
    clearFieldError,
  } = useAuthMutations();

  useEffect(() => {
    if (!userId || !code) return;

    confirmEmailMutation.mutate({ userId, code });
  }, [userId, code, confirmEmailMutation]);

  function handleSubmit(e: React.FormEvent<HTMLFormElement>) {
    e.preventDefault();

    resendConfirmEmailMutation.mutate({ email });
  }

  if (userId && code && confirmEmailMutation.isPending) {
    return (
      <>
        <h2>Confirming your email...</h2>
        <hr />
        <p>Please wait while we verify your email address.</p>
      </>
    );
  }

  return (
    <>
      <h2>Invalid or expired email confirmation link</h2>
      <hr />
      <p>
        Input the email address of the account you are attempting to confirm to
        have a new confirmation email sent to you!
      </p>

      {resendConfirmEmailMutation.isSuccess ? (
        <div role="status" className={styles.success}>
          <p>
            If an account exists for <strong>{email}</strong>, a new
            confirmation link has been sent. Please check your inbox.
          </p>
          <p>
            <Link to="/login">Return to Log in</Link>
          </p>
        </div>
      ) : (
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
            disabled={resendConfirmEmailMutation.isPending}
            errors={fieldErrors.email}
            autoComplete="email"
          />

          <button type="submit" disabled={resendConfirmEmailMutation.isPending}>
            {resendConfirmEmailMutation.isPending
              ? "Submitting email..."
              : "Submit Email"}
          </button>

          <p>
            Account has already been confirmed?
            <br />
            <Link to="/auth/login">Log in!</Link>
          </p>
        </form>
      )}
    </>
  );
}
