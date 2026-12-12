// Eén plek voor alle fetch-aanroepen naar de API.
// - credentials: "include" zorgt dat de browser de HttpOnly-sessiecookie meestuurt.
// - Bij POST/PUT/DELETE halen we eerst een CSRF-token op en sturen dat mee als header.
// - We bewaren niets in localStorage: de login zit alleen in de cookie, die JavaScript niet kan lezen.

export class ApiError extends Error {
  constructor(message, status, errors = {}) {
    super(message);
    this.name = "ApiError";
    this.status = status;
    this.errors = errors; // validatiefouten per veld, bijvoorbeeld { Titel: ["Titel is verplicht."] }
  }
}

const standaardMeldingen = {
  400: "Controleer de invoer.",
  401: "Niet ingelogd.",
  403: "Onvoldoende rechten.",
  404: "Niet gevonden.",
  500: "Er ging iets mis op de server."
};

async function haalCsrfToken(signal) {
  const response = await fetch("/api/security/csrf", {
    credentials: "include",
    cache: "no-store",
    signal
  });
  if (!response.ok) {
    throw new ApiError("Beveiligingstoken ophalen is mislukt.", response.status);
  }
  const data = await response.json();
  return data.token;
}

// Maak van een foutantwoord van ASP.NET een leesbare melding.
function leesFout(status, details) {
  // Identity (registreren) geeft een lijst: [{ code, description }]
  if (Array.isArray(details) && details.length > 0) {
    return new ApiError(details.map(d => d.description).join(" "), status);
  }
  // [ApiController]-validatie geeft ProblemDetails met errors per veld
  const message = details?.message ?? standaardMeldingen[status] ?? `HTTP ${status}`;
  return new ApiError(message, status, details?.errors ?? {});
}

// path zonder /api, bijvoorbeeld "/projects" of "/projects/3"
export async function apiRequest(path, { method = "GET", body, signal } = {}) {
  const headers = {};

  if (method !== "GET") {
    headers["X-CSRF-TOKEN"] = await haalCsrfToken(signal);
  }
  if (body !== undefined) {
    headers["Content-Type"] = "application/json";
  }

  const response = await fetch(`/api${path}`, {
    method,
    headers,
    credentials: "include",
    body: body === undefined ? undefined : JSON.stringify(body),
    signal
  });

  if (!response.ok) {
    const details = await response.json().catch(() => null);
    throw leesFout(response.status, details);
  }

  // 204 No Content en een lege 200 (zoals bij login) hebben geen body.
  const tekst = await response.text();
  return tekst ? JSON.parse(tekst) : null;
}
