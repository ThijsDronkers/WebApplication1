import { useState } from "react";
import { Link, useNavigate, useParams } from "react-router";
import { deleteProject, getProject } from "../api/projects.js";
import { useAuth } from "../auth/AuthContext.jsx";
import { useLoad } from "../useLoad.js";
import ErrorMessage from "../components/ErrorMessage.jsx";
import { formatDate } from "./formatDate.js";

export default function ProjectDetailPage() {
  const { id } = useParams();
  const navigate = useNavigate();
  const { canEdit } = useAuth();
  // [id] als dependency: bij een ander id wordt opnieuw geladen en het oude verzoek afgebroken.
  const { data: project, status, error } = useLoad(signal => getProject(id, signal), [id]);
  const [verwijderFout, setVerwijderFout] = useState(null);

  async function verwijder() {
    // Bevestiging vóór het verwijderen
    if (!window.confirm(`Weet je zeker dat je "${project.titel}" wilt verwijderen?`)) return;
    try {
      await deleteProject(id);
      navigate("/projects");
    } catch (err) {
      setVerwijderFout(err);
    }
  }

  if (status === "loading") return <p role="status">Project laden…</p>;
  if (status === "notfound") {
    return <section><h1>Project niet gevonden</h1><p>Er bestaat geen project met id {id}.</p>
      <Link to="/projects">← Terug naar projecten</Link></section>;
  }
  if (status === "error") return <ErrorMessage error={error} />;

  return (
    <article>
      <h1>{project.titel}</h1>
      <p className="meta">{project.categorie} · <time dateTime={project.datum}>{formatDate(project.datum)}</time></p>
      <p className="tekst">{project.beschrijving}</p>
      <p><a href={project.gitHubUrl} target="_blank" rel="noreferrer">Bekijk op GitHub</a></p>

      <ErrorMessage error={verwijderFout} />
      {canEdit && (
        <div className="knoppen">
          <Link className="knop" to={`/projects/${id}/bewerken`}>Wijzigen</Link>
          <button type="button" className="knop gevaar" onClick={verwijder}>Verwijderen</button>
        </div>
      )}
      <p><Link to="/projects">← Terug naar projecten</Link></p>
    </article>
  );
}
