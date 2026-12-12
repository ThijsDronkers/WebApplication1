import { createContext, useContext, useEffect, useState } from "react";
import * as authApi from "../api/auth.js";

// Eén plek waar alle pagina's kunnen zien wie er ingelogd is.
const AuthContext = createContext(null);
export const useAuth = () => useContext(AuthContext);

export function AuthProvider({ children }) {
  const [user, setUser] = useState(null);          // { email, roles } of null
  const [authStatus, setAuthStatus] = useState("loading");

  // Vraag de API wie er bij de cookie hoort. 401 betekent: niemand ingelogd.
  async function refreshUser() {
    try {
      setUser(await authApi.getMe());
    } catch (error) {
      if (error.status !== 401) console.error("Aanmeldstatus ophalen mislukt", error);
      setUser(null);
    } finally {
      setAuthStatus("ready");
    }
  }

  // Bij het laden of verversen van de pagina: sessie opnieuw opvragen via GET /api/auth/me.
  useEffect(() => {
    refreshUser();
  }, []);

  async function login(credentials) {
    await authApi.login(credentials);
    await refreshUser();
  }

  async function logout() {
    await authApi.logout();
    setUser(null);
  }

  // Alleen voor het tonen van knoppen. De API controleert de rol zelf ook (403).
  const canEdit = user?.roles.some(role => role === "Editor" || role === "Admin") ?? false;

  return (
    <AuthContext.Provider value={{ user, authStatus, canEdit, login, logout, refreshUser }}>
      {children}
    </AuthContext.Provider>
  );
}
