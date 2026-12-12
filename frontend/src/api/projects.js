import { apiRequest } from "./client.js";

// GET /api/projects: lijst. Het signal maakt afbreken mogelijk (AbortController).
export function getProjects(signal) {
  return apiRequest("/projects", { signal });
}

// GET /api/projects/:id
export function getProject(id, signal) {
  return apiRequest(`/projects/${id}`, { signal });
}

// POST /api/projects (alleen Editor/Admin)
export function createProject(data) {
  return apiRequest("/projects", { method: "POST", body: data });
}

// PUT /api/projects/:id (alleen Editor/Admin)
export function updateProject(id, data) {
  return apiRequest(`/projects/${id}`, { method: "PUT", body: data });
}

// DELETE /api/projects/:id (alleen Editor/Admin)
export function deleteProject(id) {
  return apiRequest(`/projects/${id}`, { method: "DELETE" });
}
