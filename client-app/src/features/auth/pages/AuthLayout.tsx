import styles from "./Auth.module.css";
import { Outlet } from "react-router";
import { Navigate } from "react-router";
import { useAuth } from "../hooks/useAuth";
import { getAuthenticatedUserPath } from "../../../shared/utils/authUtils";

export default function AuthLayout() {
  const { isAuthenticated, isLoading, user } = useAuth();

  if (isLoading) {
    return <div>Checking your session...</div>;
  }

  if (isAuthenticated && user) {
    return <Navigate to={getAuthenticatedUserPath(user.roles)} replace />;
  }

  return (
    <div className={styles.wrapper}>
      <div className={styles.card}>
        <Outlet />
      </div>
    </div>
  );
}
