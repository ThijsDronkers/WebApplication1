export function formatDate(waarde) {
  return new Date(waarde).toLocaleDateString("nl-NL", { day: "numeric", month: "long", year: "numeric" });
}
