from typing import List, Dict, Any
from fastapi import FastAPI
from pydantic import BaseModel

app = FastAPI(title="Tescra ML Service")

try:
    import spacy  # type: ignore
    _NLP = spacy.load("en_core_web_sm")  # may fail if model not installed
except Exception:
    _NLP = None


class NerRequest(BaseModel):
    text: str


@app.post("/ml/ner")
def ner(req: NerRequest) -> Dict[str, Any]:
    text = req.text
    if _NLP is None:
        # Fallback: naive keyword split
        tokens = [t.strip(",.\n ") for t in text.split() if len(t) > 2]
        skills = list({t.lower() for t in tokens if any(c.isalpha() for c in t)})[:50]
        return {"skills": skills, "model": "fallback"}
    doc = _NLP(text)
    ents = [
        {"text": ent.text, "label": ent.label_}
        for ent in doc.ents
        if ent.label_ in {"ORG", "PERSON", "GPE", "NORP", "WORK_OF_ART", "LANGUAGE"}
    ]
    # naive skills from tokens
    skills = list({t.text.lower() for t in doc if t.is_alpha and not t.is_stop})[:50]
    return {"entities": ents, "skills": skills, "model": "spacy"}


@app.get("/health")
def health():
    return {"status": "ok"}

