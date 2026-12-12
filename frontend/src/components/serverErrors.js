// ASP.NET geeft validatiefouten als { Titel: ["..."], GitHubUrl: ["..."] }.
// Zet dat om naar { titel: "...", gitHubUrl: "..." } zodat het bij onze velden past.
export function serverErrors(error) {
  const result = {};
  for (const [key, messages] of Object.entries(error?.errors ?? {})) {
    const veld = key.charAt(0).toLowerCase() + key.slice(1);
    result[veld] = Array.isArray(messages) ? messages.join(" ") : String(messages);
  }
  return result;
}

// "2026-12-12T00:00:00" -> "2026-12-12" voor een <input type="date">
export function naarDatumInput(waarde) {
  return waarde ? String(waarde).slice(0, 10) : new Date().toISOString().slice(0, 10);
}
