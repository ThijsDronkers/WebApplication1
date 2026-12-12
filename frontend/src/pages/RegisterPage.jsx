import { useState } from "react";
import { Link } from "react-router";
import { register } from "../api/auth.js";
import FieldError from "../components/FieldError.jsx";

export default function RegisterPage() {
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [herhaal, setHerhaal] = useState("");
  const [fouten, setFouten] = useState({});
  const [apiFout, setApiFout] = useState("");
  const [gelukt, setGelukt] = useState(false);
  const [bezig, setBezig] = useState(false);

  async function verstuur(event) {
    event.preventDefault();
    const gevonden = {};
    if (!/^[^@\s]+@[^@\s]+\.[^@\s]+$/.test(email)) gevonden.email = "Vul een geldig e-mailadres in.";
    if (password.length < 6) gevonden.password = "Wachtwoord moet minimaal 6 tekens hebben.";
    if (password !== herhaal) gevonden.herhaal = "De wachtwoorden zijn niet gelijk.";
    setFouten(gevonden);
    setApiFout("");
    if (Object.keys(gevonden).length > 0) return;

    setBezig(true);
    try {
      await register({ email, password });
      setGelukt(true);
    } catch (error) {
      // Bijvoorbeeld: wachtwoord te zwak of e-mailadres al in gebruik (melding komt van Identity).
      setApiFout(error.message);
    } finally {
      setBezig(false);
    }
  }

  if (gelukt) {
    return (
      <section className="smal">
        <h1>Account aangemaakt</h1>
        <p role="status">Je account heeft de rol <strong>Gast</strong>. Je kunt nu inloggen.</p>
        <Link className="knop" to="/login">Naar inloggen</Link>
      </section>
    );
  }

  return (
    <section className="smal">
      <h1>Registreren</h1>
      <p>Nieuwe accounts krijgen de rol Gast: je kunt alles lezen, maar niets wijzigen.</p>
      <form onSubmit={verstuur} noValidate className="formulier">
        <label htmlFor="email">E-mailadres</label>
        <input id="email" type="email" autoComplete="username" value={email}
          onChange={e => setEmail(e.target.value)} disabled={bezig}
          aria-invalid={!!fouten.email} aria-describedby="email-fout" />
        <FieldError id="email-fout" message={fouten.email} />

        <label htmlFor="password">Wachtwoord</label>
        <input id="password" type="password" autoComplete="new-password" value={password}
          onChange={e => setPassword(e.target.value)} disabled={bezig}
          aria-invalid={!!fouten.password} aria-describedby="password-hulp password-fout" />
        <p id="password-hulp" className="hulp">Minimaal 6 tekens, met een hoofdletter, kleine letter, cijfer en leesteken.</p>
        <FieldError id="password-fout" message={fouten.password} />

        <label htmlFor="herhaal">Herhaal wachtwoord</label>
        <input id="herhaal" type="password" autoComplete="new-password" value={herhaal}
          onChange={e => setHerhaal(e.target.value)} disabled={bezig}
          aria-invalid={!!fouten.herhaal} aria-describedby="herhaal-fout" />
        <FieldError id="herhaal-fout" message={fouten.herhaal} />

        {apiFout && <div className="melding fout" role="alert">{apiFout}</div>}
        <button type="submit" className="knop" disabled={bezig}>{bezig ? "Bezig…" : "Registreren"}</button>
      </form>
    </section>
  );
}
