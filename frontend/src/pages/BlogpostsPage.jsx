import { Link } from "react-router";
import { getBlogposts } from "../api/blogposts.js";
import { useAuth } from "../auth/AuthContext.jsx";
import { useLoad } from "../useLoad.js";
import ErrorMessage from "../components/ErrorMessage.jsx";
import { formatDate } from "./formatDate.js";

export default function BlogpostsPage() {
  const { canEdit } = useAuth();
  const { data: blogposts, status, error } = useLoad(signal => getBlogposts(signal), []);

  return (
    <section aria-labelledby="blogposts-titel">
      <div className="kop-met-knop">
        <h1 id="blogposts-titel">Blogposts</h1>
        {canEdit && <Link className="knop" to="/blogposts/nieuw">Nieuwe blogpost</Link>}
      </div>

      {status === "loading" && <p role="status">Blogposts laden…</p>}
      {status === "error" && <ErrorMessage error={error} />}
      {status === "success" && blogposts.length === 0 && <p>Er zijn nog geen blogposts.</p>}
      {status === "success" && blogposts.length > 0 && (
        <ul className="kaarten">
          {blogposts.map(post => (
            <li key={post.id} className="kaart">
              <h2><Link to={`/blogposts/${post.id}`}>{post.titel}</Link></h2>
              <p className="meta"><time dateTime={post.publicatieDatum}>{formatDate(post.publicatieDatum)}</time></p>
            </li>
          ))}
        </ul>
      )}
    </section>
  );
}
