import { useNavigate, useParams } from "react-router";
import { createProject, getProject, updateProject } from "../api/projects.js";
import { useLoad } from "../useLoad.js";
import ErrorMessage from "../components/ErrorMessage.jsx";
import ProjectForm from "../components/ProjectForm.jsx";
import RequireEditor from "../components/RequireEditor.jsx";

// Wordt gebruikt voor /projects/nieuw (geen id) en /projects/:id/bewerken (wel id).
export default function ProjectFormPage() {
  const { id } = useParams();
  const navigate = useNavigate();
  const { data: project, status, error } =
    useLoad(signal => (id ? getProject(id, signal) : Promise.resolve(null)), [id]);

  async function opslaan(waarden) {
    if (id) {
      await updateProject(id, waarden);
      navigate(`/projects/${id}`);
    } else {
      const nieuw = await createProject(waarden);
      navigate(`/projects/${nieuw.id}`);
    }
  }

  return (
    <RequireEditor>
      <section>
        <h1>{id ? "Project wijzigen" : "Nieuw project"}</h1>
        {status === "loading" && <p role="status">Laden…</p>}
        {status === "notfound" && <p>Project niet gevonden.</p>}
        {status === "error" && <ErrorMessage error={error} />}
        {status === "success" && (
          <ProjectForm project={project} onSave={opslaan} onCancel={() => navigate(-1)} />
        )}
      </section>
    </RequireEditor>
  );
}
