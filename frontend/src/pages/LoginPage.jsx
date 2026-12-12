import { useState } from "react";
import { Link, useNavigate } from "react-router";
import { useAuth } from "../auth/AuthContext.jsx";
import FieldError from "../components/FieldError.jsx";

export default function LoginPage() {
  const { login } = useAuth();
  const navigate = useNavigate();
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [fout, setFout] = useState("");
  const [bezig, setBezig] = useState(false);

  async function verstuur(event) {
    event.preventDefault();
    if (!email.includes("@") || password === "") {
      setFout("Vul je e-mailadres en wachtwoord in.");
      return;
    }
    setBezig(true);
    setFout("");
    try {
      await login({ email, password });
      navigate("/");
    } catch (error) {
      // 401 van de API: combinatie klopt niet. We zeggen bewust niet wélk veld fout is.
      setFout(error.status === 401 ? "E-mailadres of wachtwoord klopt niet." : error.message);
      setBezig(false);
    }
  }

  return (
    <section className="smal">
      <h1>Inloggen</h1>
      <form onSubmit={verstuur} noValidate className="formulier">
        <label htmlFor="email">E-mailadres</label>
        <input id="email" type="email" autoComplete="username" value={email}
          onChange={e => setEmail(e.target.value)} disabled={bezig} />

        <label htmlFor="password">Wachtwoord</label>
        <input id="password" type="password" autoComplete="current-password" value={password}
          onChange={e => setPassword(e.target.value)} disabled={bezig} />

        <div role="alert"><FieldError id="login-fout" message={fout} /></div>
        <button type="submit" className="knop" disabled={bezig}>{bezig ? "Bezig…" : "Inloggen"}</button>
      </form>
      <p>Nog geen account? <Link to="/register">Registreren</Link></p>
    </section>
  );
}
