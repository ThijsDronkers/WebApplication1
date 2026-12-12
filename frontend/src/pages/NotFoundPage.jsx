import { Link } from "react-router";

// Vangt alle onbekende routes op (path="*").
export default function NotFoundPage() {
  return (
    <section>
      <h1>Pagina niet gevonden</h1>
      <p>Deze pagina bestaat niet.</p>
      <Link to="/">← Naar de homepagina</Link>
    </section>
  );
}
