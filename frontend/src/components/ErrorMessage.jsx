import { Link } from "react-router";

// Toont een fout van de API in begrijpelijke taal, met uitleg bij 401 en 403.
export default function ErrorMessage({ error }) {
  if (!error) return null;

  if (error.status === 401) {
    return (
      <div className="melding fout" role="alert">
        <strong>Niet ingelogd (401).</strong> Je moet ingelogd zijn om dit te doen.{" "}
        <Link to="/login">Inloggen</Link>
      </div>
    );
  }

  if (error.status === 403) {
    return (
      <div className="melding fout" role="alert">
        <strong>Geen toegang (403).</strong> Je bent ingelogd, maar je account heeft niet de rol
        Editor of Admin. Nieuwe accounts krijgen de rol Gast.
      </div>
    );
  }

  return <div className="melding fout" role="alert">{error.message}</div>;
}
