import type { ComponentPropsWithoutRef, ReactNode } from "react";
import styles from "./Button.module.css";

type ButtonVariant = "primary" | "secondary" | "danger" | "ghost";
type ButtonSize = "small" | "medium" | "large";

interface ButtonProps extends ComponentPropsWithoutRef<"button"> {
  variant?: ButtonVariant;
  size?: ButtonSize;
  isLoading?: boolean;
  loadingChildren?: ReactNode;
  children: ReactNode;
}

export default function Button({
  variant = "primary",
  size = "medium",
  isLoading = false,
  disabled,
  loadingChildren,
  children,
  className,
  ...props
}: ButtonProps) {
  const buttonClasses = [
    styles.button,
    styles[variant],
    styles[size],
    className,
  ]
    .filter(Boolean)
    .join(" ");

  return (
    <button
      {...props}
      className={buttonClasses}
      disabled={disabled || isLoading}
      aria-busy={isLoading}
    >
      {isLoading ? loadingChildren : children}
    </button>
  );
}
