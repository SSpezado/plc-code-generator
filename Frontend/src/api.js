import axios from 'axios';

const API_BASE = 'http://localhost:5000/api';

const api = axios.create({ baseURL: API_BASE, headers: { 'Content-Type': 'application/json' } });

// Projects
export const getProjects = () => api.get('/projects').then(r => r.data);
export const createProject = (data) => api.post('/projects', data).then(r => r.data);
export const deleteProject = (id) => api.delete(`/projects/${id}`);

// Code Blocks
export const getBlocksByProject = (projectId) => api.get(`/codeblocks/project/${projectId}`).then(r => r.data);
export const getBlock = (id) => api.get(`/codeblocks/${id}`).then(r => r.data);
export const generateBlock = (data) => api.post('/codeblocks/generate', data).then(r => r.data);
export const lintBlock = (id) => api.post(`/codeblocks/${id}/lint`).then(r => r.data);
export const updateBlock = (id, data) => api.put(`/codeblocks/${id}`, data).then(r => r.data);
export const exportBlock = (id) => api.get(`/codeblocks/${id}/export`, { responseType: 'blob' }).then(r => r);
export const deleteBlock = (id) => api.delete(`/codeblocks/${id}`);

// Hardware Templates
export const getHardwareTemplates = () => api.get('/hardwaretemplates').then(r => r.data);
