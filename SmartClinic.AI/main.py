from fastapi import FastAPI
from pydantic import BaseModel
from typing import List
import requests
import json

app = FastAPI(title="SmartClinic AI RAG Bridge")

class TriageRequest(BaseModel):
    symptoms: str
    allowed_specializations: List[str]

# =========================================================================
# TEAMMATE'S RAG / OLLAMA FUNCTION (Yahan aap ka teammate apna RAG lagayega)
# =========================================================================
def run_rag_and_llm(symptoms: str, allowed_specs: List[str]) -> dict:
    # Step A: Yahan aap ka teammate apna RAG retrieval code likhega
    # e.g., retrieved_context = my_vector_db.similarity_search(symptoms)
    retrieved_context = "Standard clinical triage guidelines."

    # Step B: Prompt jo Ollama / HuggingFace model ko jayega
    prompt = f"""
    You are a clinical triage AI. Analyze the patient's symptoms using the medical context.
    Patient Symptoms: "{symptoms}"
    Medical Context: "{retrieved_context}"
    Allowed Clinic Departments: {allowed_specs}

    Respond ONLY with valid JSON in this exact format (no extra text):
    {{
        "possibleConditions": ["Condition 1", "Condition 2"],
        "urgencyLevel": "Low | Moderate | High | Emergency",
        "recommendedSpecialization": "Must be exact match from Allowed Clinic Departments",
        "generalRemedies": ["Safe home care tip 1", "Safe home care tip 2"]
    }}
    """

    # Step C: Ollama local server ko call karna (Default model: llama3 ya jo aap ne train kiya hai)
    ollama_url = "http://localhost:11434/api/generate"
    payload = {
        "model": "llama3",  # <-- Yahan apne trained/Ollama model ka naam likhein
        "prompt": prompt,
        "format": "json",
        "stream": False
    }

    response = requests.post(ollama_url, json=payload, timeout=60)
    response.raise_for_status()
    raw_text = response.json().get("response", "{}")
    return json.loads(raw_text)

@app.post("/predict")
def predict_triage(req: TriageRequest):
    result = run_rag_and_llm(req.symptoms, req.allowed_specializations)
    return result
