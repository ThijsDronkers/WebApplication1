import { useNavigate, useParams } from "react-router";
import { createBlogpost, getBlogpost, updateBlogpost } from "../api/blogposts.js";
import { useLoad } from "../useLoad.js";
import ErrorMessage from "../components/ErrorMessage.jsx";
import BlogpostForm from "../components/BlogpostForm.jsx";
import RequireEditor from "../components/RequireEditor.jsx";

export default function BlogpostFormPage() {
  const { id } = useParams();
  const navigate = useNavigate();
  const { data: blogpost, status, error } =
    useLoad(signal => (id ? getBlogpost(id, signal) : Promise.resolve(null)), [id]);

  async function opslaan(waarden) {
    if (id) {
      await updateBlogpost(id, waarden);
      navigate(`/blogposts/${id}`);
    } else {
      const nieuw = await createBlogpost(waarden);
      navigate(`/blogposts/${nieuw.id}`);
    }
  }

  return (
    <RequireEditor>
      <section>
        <h1>{id ? "Blogpost wijzigen" : "Nieuwe blogpost"}</h1>
        {status === "loading" && <p role="status">Laden…</p>}
        {status === "notfound" && <p>Blogpost niet gevonden.</p>}
        {status === "error" && <ErrorMessage error={error} />}
        {status === "success" && (
          <BlogpostForm blogpost={blogpost} onSave={opslaan} onCancel={() => navigate(-1)} />
        )}
      </section>
    </RequireEditor>
  );
}
