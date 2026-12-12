import { useEffect, useState } from "react";

// Haalt data op wanneer de pagina opent of wanneer een parameter (zoals het id) verandert.
// status: "loading" | "success" | "error" | "notfound"
//
// Race condition: als je snel van /projects/1 naar /projects/2 gaat, kan het antwoord van 1
// later binnenkomen dan dat van 2. De AbortController breekt het oude verzoek af,
// zodat alleen het antwoord van de huidige pagina op het scherm komt.
export function useLoad(loader, deps) {
  const [data, setData] = useState(null);
  const [status, setStatus] = useState("loading");
  const [error, setError] = useState(null);

  useEffect(() => {
    const controller = new AbortController();
    setStatus("loading");

    loader(controller.signal)
      .then(result => {
        if (controller.signal.aborted) return;
        setData(result);
        setStatus("success");
      })
      .catch(err => {
        if (err.name === "AbortError") return; // bewust afgebroken: niets doen
        setError(err);
        setStatus(err.status === 404 ? "notfound" : "error");
      });

    // Opruimen: wordt uitgevoerd bij een nieuw id of als de pagina sluit.
    return () => controller.abort();
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, deps);

  return { data, status, error };
}
