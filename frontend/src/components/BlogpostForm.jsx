import { useState } from "react";
import FieldError from "./FieldError.jsx";
import ErrorMessage from "./ErrorMessage.jsx";
import { naarDatumInput, serverErrors } from "./serverErrors.js";

function valideer(v) {
  const fouten = {};
  if (v.titel.trim().length < 2) fouten.titel = "Titel moet minimaal 2 tekens hebben.";
  if (v.titel.length > 100) fouten.titel = "Titel mag maximaal 100 tekens zijn.";
  if (v.inhoud.trim().length < 10) fouten.inhoud = "Inhoud moet minimaal 10 tekens hebben.";
  if (!v.publicatieDatum) fouten.publicatieDatum = "Publicatiedatum is verplicht.";
  return fouten;
}

export default function BlogpostForm({ blogpost, onSave, onCancel }) {
  const [waarden, setWaarden] = useState({
    titel: blogpost?.titel ?? "",
    inhoud: blogpost?.inhoud ?? "",
    publicatieDatum: naarDatumInput(blogpost?.publicatieDatum)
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

  return (
    <form onSubmit={verstuur} noValidate className="formulier">
      <ErrorMessage error={apiFout} />

      <label htmlFor="titel">Titel</label>
      <input id="titel" name="titel" value={waarden.titel} onChange={wijzig} disabled={bezig}
        aria-invalid={!!fouten.titel} aria-describedby="titel-fout" />
      <FieldError id="titel-fout" message={fouten.titel} />

      <label htmlFor="inhoud">Inhoud</label>
      <textarea id="inhoud" name="inhoud" rows="10" value={waarden.inhoud} onChange={wijzig} disabled={bezig}
        aria-invalid={!!fouten.inhoud} aria-describedby="inhoud-fout" />
      <FieldError id="inhoud-fout" message={fouten.inhoud} />

      <label htmlFor="publicatieDatum">Publicatiedatum</label>
      <input id="publicatieDatum" name="publicatieDatum" type="date" value={waarden.publicatieDatum}
        onChange={wijzig} disabled={bezig} aria-invalid={!!fouten.publicatieDatum}
        aria-describedby="publicatieDatum-fout" />
      <FieldError id="publicatieDatum-fout" message={fouten.publicatieDatum} />

      <div className="knoppen">
        <button type="submit" className="knop" disabled={bezig}>{bezig ? "Bezig…" : "Opslaan"}</button>
        <button type="button" className="knop secundair" onClick={onCancel} disabled={bezig}>Annuleren</button>
      </div>
    </form>
  );
}
