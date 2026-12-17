import { Routes, Route, Navigate } from "react-router";
import LoginPage from "./features/auth/pages/LoginPage";
import SignUpPage from "./features/auth/pages/SignUpPage";
import ForgotPasswordPage from "./features/auth/pages/ForgotPasswordPage";
import ConfirmEmailPage from "./features/auth/pages/ConfirmEmailPage";
import ResetPasswordPage from "./features/auth/pages/ResetPasswordPage";
import PrivateRoutes from "./shared/components/PrivateRoutes";
import AuthLayout from "./features/auth/pages/AuthLayout";
import MainLayout from "./layouts/MainLayout";
import { Role } from "./features/auth/types/authTypes";
import CreateTicketPage from "./features/tickets/pages/CreateTicket/CreateTicketPage";
import MyTicketsPage from "./features/tickets/pages/MyTickets/MyTicketsPage";
import AgentDashboardPage from "./features/agents/pages/Dashboard/AgentDashboardPage";
import SupportQueuePage from "./features/tickets/pages/SupportQueue/SupportQueuePage";
import TicketDetailsPage from "./features/tickets/pages/TicketDetails/TicketDetailsPage";

function App() {
  return (
    <Routes>
      <Route path="/unauthorized" element="" />

      <Route element={<AuthLayout />}>
        <Route path="/auth/login" element={<LoginPage />} />
        <Route path="/auth/sign-up" element={<SignUpPage />} />
        <Route path="/auth/confirm-email" element={<ConfirmEmailPage />} />
        <Route path="/auth/forgot-password" element={<ForgotPasswordPage />} />
        <Route path="/auth/reset-password" element={<ResetPasswordPage />} />
      </Route>

      <Route element={<MainLayout />}>
        <Route element={<PrivateRoutes allowedRoles={[Role.CUSTOMER]} />}>
          <Route path="/tickets/my-tickets" element={<MyTicketsPage />} />
          <Route path="/tickets/create" element={<CreateTicketPage />} />
        </Route>

        <Route element={<PrivateRoutes allowedRoles={[Role.SUPPORT_AGENT]} />}>
          <Route path="/agent/dashboard" element={<AgentDashboardPage />} />
        </Route>

        <Route
          element={
            <PrivateRoutes
              allowedRoles={[Role.ADMINISTRATOR, Role.SUPPORT_AGENT]}
            />
          }
        >
          <Route path="/tickets/queue" element={<SupportQueuePage />} />
        </Route>

        <Route
          element={
            <PrivateRoutes
              allowedRoles={[
                Role.CUSTOMER,
                Role.SUPPORT_AGENT,
                Role.ADMINISTRATOR,
              ]}
            />
          }
        >
          <Route path="/tickets/:ticketId" element={<TicketDetailsPage />} />
        </Route>
      </Route>

      <Route path="/" element={<Navigate to="/auth/login" replace />} />
      <Route path="*" element="" />
    </Routes>
  );
}

export default App;
