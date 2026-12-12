import { apiRequest } from "./client.js";

// GET /api/blogposts: lijst. Het signal maakt afbreken mogelijk (AbortController).
export function getBlogposts(signal) {
  return apiRequest("/blogposts", { signal });
}

// GET /api/blogposts/:id
export function getBlogpost(id, signal) {
  return apiRequest(`/blogposts/${id}`, { signal });
}

// POST /api/blogposts (alleen Editor/Admin)
export function createBlogpost(data) {
  return apiRequest("/blogposts", { method: "POST", body: data });
}

// PUT /api/blogposts/:id (alleen Editor/Admin)
export function updateBlogpost(id, data) {
  return apiRequest(`/blogposts/${id}`, { method: "PUT", body: data });
}

// DELETE /api/blogposts/:id (alleen Editor/Admin)
export function deleteBlogpost(id) {
  return apiRequest(`/blogposts/${id}`, { method: "DELETE" });
}
