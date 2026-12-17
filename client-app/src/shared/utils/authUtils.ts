import { Role } from "../../features/auth/types/authTypes";

export function getAuthenticatedUserPath(roles: Role[]): string {
  if (roles.includes(Role.ADMINISTRATOR)) {
    return "/admin/dashboard";
  }

  if (roles.includes(Role.SUPPORT_AGENT)) {
    return "/agent/dashboard";
  }

  if (roles.includes(Role.CUSTOMER)) {
    return "/tickets/my-tickets";
  }

  return "/unauthorized";
}
