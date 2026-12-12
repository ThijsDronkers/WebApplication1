import { useAuth } from "../auth/AuthContext.jsx";
import ErrorMessage from "./ErrorMessage.jsx";

// Laat een beheerpagina alleen zien aan Editor/Admin. Anders dezelfde uitleg als bij 401/403.
// Let op: dit is alleen voor de gebruiker. De echte beveiliging zit in de API ([Authorize]).
export default function RequireEditor({ children }) {
  const { user, authStatus, canEdit } = useAuth();

  if (authStatus === "loading") return <p role="status">Aanmelding controleren…</p>;
  if (!user) return <ErrorMessage error={{ status: 401 }} />;
  if (!canEdit) return <ErrorMessage error={{ status: 403 }} />;
  return children;
}
