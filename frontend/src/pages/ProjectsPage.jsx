import { Link } from "react-router";
import { getProjects } from "../api/projects.js";
import { useAuth } from "../auth/AuthContext.jsx";
import { useLoad } from "../useLoad.js";
import ErrorMessage from "../components/ErrorMessage.jsx";
import { formatDate } from "./formatDate.js";

export default function ProjectsPage() {
  const { canEdit } = useAuth();
  const { data: projects, status, error } = useLoad(signal => getProjects(signal), []);

  return (
    <section aria-labelledby="projecten-titel">
      <div className="kop-met-knop">
        <h1 id="projecten-titel">Projecten</h1>
        {canEdit && <Link className="knop" to="/projects/nieuw">Nieuw project</Link>}
      </div>

      {status === "loading" && <p role="status">Projecten laden…</p>}
      {status === "error" && <ErrorMessage error={error} />}
      {status === "success" && projects.length === 0 && <p>Er zijn nog geen projecten.</p>}
      {status === "success" && projects.length > 0 && (
        <ul className="kaarten">
          {projects.map(project => (
            <li key={project.id} className="kaart">
              <h2><Link to={`/projects/${project.id}`}>{project.titel}</Link></h2>
              <p className="meta">{project.categorie} · <time dateTime={project.datum}>{formatDate(project.datum)}</time></p>
            </li>
          ))}
        </ul>
      )}
    </section>
  );
}
