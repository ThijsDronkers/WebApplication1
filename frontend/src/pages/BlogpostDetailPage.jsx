import { useState } from "react";
import { Link, useNavigate, useParams } from "react-router";
import { deleteBlogpost, getBlogpost } from "../api/blogposts.js";
import { useAuth } from "../auth/AuthContext.jsx";
import { useLoad } from "../useLoad.js";
import ErrorMessage from "../components/ErrorMessage.jsx";
import { formatDate } from "./formatDate.js";

export default function BlogpostDetailPage() {
  const { id } = useParams();
  const navigate = useNavigate();
  const { canEdit } = useAuth();
  const { data: post, status, error } = useLoad(signal => getBlogpost(id, signal), [id]);
  const [verwijderFout, setVerwijderFout] = useState(null);

  async function verwijder() {
    if (!window.confirm(`Weet je zeker dat je "${post.titel}" wilt verwijderen?`)) return;
    try {
      await deleteBlogpost(id);
      navigate("/blogposts");
    } catch (err) {
      setVerwijderFout(err);
    }
  }

  if (status === "loading") return <p role="status">Blogpost laden…</p>;
  if (status === "notfound") {
    return <section><h1>Blogpost niet gevonden</h1><p>Er bestaat geen blogpost met id {id}.</p>
      <Link to="/blogposts">← Terug naar blogposts</Link></section>;
  }
  if (status === "error") return <ErrorMessage error={error} />;

  return (
    <article>
      <h1>{post.titel}</h1>
      <p className="meta">Gepubliceerd op <time dateTime={post.publicatieDatum}>{formatDate(post.publicatieDatum)}</time></p>
      <p className="tekst">{post.inhoud}</p>

      <ErrorMessage error={verwijderFout} />
      {canEdit && (
        <div className="knoppen">
          <Link className="knop" to={`/blogposts/${id}/bewerken`}>Wijzigen</Link>
          <button type="button" className="knop gevaar" onClick={verwijder}>Verwijderen</button>
        </div>
      )}
      <p><Link to="/blogposts">← Terug naar blogposts</Link></p>
    </article>
  );
}
