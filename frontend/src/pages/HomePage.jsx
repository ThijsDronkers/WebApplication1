import { Link } from "react-router";

export default function HomePage() {
  return (
    <section>
      <h1>Welkom op mijn portfolio</h1>
      <p>Ik ben Thijs Dronkers, student Software Engineering aan De Haagse Hogeschool.</p>
      <ul>
        <li><Link to="/projects">Bekijk mijn projecten</Link></li>
        <li><Link to="/blogposts">Lees mijn blogposts</Link></li>
      </ul>
    </section>
  );
}
