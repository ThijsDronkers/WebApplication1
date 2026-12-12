import { useState } from "react";
import FieldError from "./FieldError.jsx";
import ErrorMessage from "./ErrorMessage.jsx";
import { naarDatumInput, serverErrors } from "./serverErrors.js";

// Controle in de browser, voordat we iets naar de API sturen.
function valideer(v) {
  const fouten = {};
  if (v.titel.trim().length < 2) fouten.titel = "Titel moet minimaal 2 tekens hebben.";
  if (v.titel.length > 100) fouten.titel = "Titel mag maximaal 100 tekens zijn.";
  if (v.beschrijving.trim() === "") fouten.beschrijving = "Beschrijving is verplicht.";
  if (v.categorie.trim() === "") fouten.categorie = "Categorie is verplicht.";
  if (!/^https?:\/\/.+/.test(v.gitHubUrl)) fouten.gitHubUrl = "Vul een geldige URL in die begint met https://.";
  if (!v.datum) fouten.datum = "Datum is verplicht.";
  return fouten;
}

export default function ProjectForm({ project, onSave, onCancel }) {
  const [waarden, setWaarden] = useState({
    titel: project?.titel ?? "",
    beschrijving: project?.beschrijving ?? "",
    categorie: project?.categorie ?? "",
    gitHubUrl: project?.gitHubUrl ?? "",
    datum: naarDatumInput(project?.datum)
  });
  const [fouten, setFouten] = useState({});
  const [apiFout, setApiFout] = useState(null);
  const [bezig, setBezig] = useState(false);

  function wijzig(event) {
    setWaarden({ ...waarden, [event.target.name]: event.target.value });
  }

  async function verstuur(event) {
    event.preventDefault();
    const gevonden = valideer(waarden);
    setFouten(gevonden);
    setApiFout(null);
    if (Object.keys(gevonden).length > 0) return;

    setBezig(true);
    try {
      await onSave({ ...waarden, titel: waarden.titel.trim() });
    } catch (error) {
      setFouten(serverErrors(error));
      setApiFout(error);
      setBezig(false);
    }
  }

  // Elk veld heeft een <label htmlFor> en aria-invalid/aria-describedby voor schermlezers.
  return (
    <form onSubmit={verstuur} noValidate className="formulier">
      <ErrorMessage error={apiFout} />

      <label htmlFor="titel">Titel</label>
      <input id="titel" name="titel" value={waarden.titel} onChange={wijzig} disabled={bezig}
        aria-invalid={!!fouten.titel} aria-describedby="titel-fout" />
      <FieldError id="titel-fout" message={fouten.titel} />

      <label htmlFor="beschrijving">Beschrijving</label>
      <textarea id="beschrijving" name="beschrijving" rows="5" value={waarden.beschrijving} onChange={wijzig}
        disabled={bezig} aria-invalid={!!fouten.beschrijving} aria-describedby="beschrijving-fout" />
      <FieldError id="beschrijving-fout" message={fouten.beschrijving} />

      <label htmlFor="categorie">Categorie</label>
      <input id="categorie" name="categorie" value={waarden.categorie} onChange={wijzig} disabled={bezig}
        aria-invalid={!!fouten.categorie} aria-describedby="categorie-fout" />
      <FieldError id="categorie-fout" message={fouten.categorie} />

      <label htmlFor="gitHubUrl">GitHub-URL</label>
      <input id="gitHubUrl" name="gitHubUrl" type="url" value={waarden.gitHubUrl} onChange={wijzig}
        disabled={bezig} aria-invalid={!!fouten.gitHubUrl} aria-describedby="gitHubUrl-fout" />
      <FieldError id="gitHubUrl-fout" message={fouten.gitHubUrl} />

      <label htmlFor="datum">Datum</label>
      <input id="datum" name="datum" type="date" value={waarden.datum} onChange={wijzig} disabled={bezig}
        aria-invalid={!!fouten.datum} aria-describedby="datum-fout" />
      <FieldError id="datum-fout" message={fouten.datum} />

      <div className="knoppen">
        <button type="submit" className="knop" disabled={bezig}>{bezig ? "Bezig…" : "Opslaan"}</button>
        <button type="button" className="knop secundair" onClick={onCancel} disabled={bezig}>Annuleren</button>
      </div>
    </form>
  );
}
