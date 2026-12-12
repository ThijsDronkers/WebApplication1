import { apiRequest } from "./client.js";

// POST /api/auth/register: nieuw account, krijgt altijd de rol Gast.
export function register(data) {
  return apiRequest("/auth/register", { method: "POST", body: data });
}

// POST /api/auth/login: bij succes zet de API een HttpOnly-cookie.
export function login(data) {
  return apiRequest("/auth/login", { method: "POST", body: data });
}

// GET /api/auth/me: wie is er ingelogd (email + rollen)? Gebruikt na een refresh.
export function getMe(signal) {
  return apiRequest("/auth/me", { signal });
}

// POST /api/auth/logout: de API verwijdert de cookie.
export function logout() {
  return apiRequest("/auth/logout", { method: "POST" });
}
