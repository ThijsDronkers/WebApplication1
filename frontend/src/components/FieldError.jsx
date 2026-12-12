// Toont een validatiefout onder een invoerveld.
export default function FieldError({ id, message }) {
  if (!message) return null;
  return <p id={id} className="veldfout">{message}</p>;
}
