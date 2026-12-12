import { NavLink, Route, Routes, useNavigate } from "react-router";
import { AuthProvider, useAuth } from "./auth/AuthContext.jsx";
import HomePage from "./pages/HomePage.jsx";
import ProjectsPage from "./pages/ProjectsPage.jsx";
import ProjectDetailPage from "./pages/ProjectDetailPage.jsx";
import ProjectFormPage from "./pages/ProjectFormPage.jsx";
import BlogpostsPage from "./pages/BlogpostsPage.jsx";
import BlogpostDetailPage from "./pages/BlogpostDetailPage.jsx";
import BlogpostFormPage from "./pages/BlogpostFormPage.jsx";
import LoginPage from "./pages/LoginPage.jsx";
import RegisterPage from "./pages/RegisterPage.jsx";
import NotFoundPage from "./pages/NotFoundPage.jsx";

function Layout() {
  const { user, authStatus, logout } = useAuth();
  const navigate = useNavigate();

  async function uitloggen() {
    await logout();
    navigate("/");
  }

  return (
    <>
      <header className="site-header">
        <NavLink to="/" className="logo">Thijs Dronkers</NavLink>
        <nav aria-label="Hoofdnavigatie">
          <NavLink to="/projects">Projecten</NavLink>
          <NavLink to="/blogposts">Blogposts</NavLink>
          {authStatus === "ready" && (user ? (
            <>
              <span className="gebruiker">{user.email} ({user.roles.join(", ")})</span>
              <button type="button" className="knop secundair" onClick={uitloggen}>Uitloggen</button>
            </>
          ) : (
            <>
              <NavLink to="/login">Inloggen</NavLink>
              <NavLink to="/register">Registreren</NavLink>
            </>
          ))}
        </nav>
      </header>

      <main>
        <Routes>
          <Route path="/" element={<HomePage />} />
          <Route path="/projects" element={<ProjectsPage />} />
          <Route path="/projects/nieuw" element={<ProjectFormPage />} />
          <Route path="/projects/:id" element={<ProjectDetailPage />} />
          <Route path="/projects/:id/bewerken" element={<ProjectFormPage />} />
          <Route path="/blogposts" element={<BlogpostsPage />} />
          <Route path="/blogposts/nieuw" element={<BlogpostFormPage />} />
          <Route path="/blogposts/:id" element={<BlogpostDetailPage />} />
          <Route path="/blogposts/:id/bewerken" element={<BlogpostFormPage />} />
          <Route path="/login" element={<LoginPage />} />
          <Route path="/register" element={<RegisterPage />} />
          {/* Alles wat hierboven niet past: */}
          <Route path="*" element={<NotFoundPage />} />
        </Routes>
      </main>

      <footer className="site-footer">
        <p>© 2026 Thijs Dronkers · Portfolio · versie 1</p>
      </footer>
    </>
  );
}

export default function App() {
  return (
    <AuthProvider>
      <Layout />
    </AuthProvider>
  );
}
