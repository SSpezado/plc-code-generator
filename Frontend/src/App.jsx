import { useState, useEffect, useCallback } from 'react';
import {
  getProjects, createProject, deleteProject,
  getBlocksByProject, deleteBlock,
  getHardwareTemplates
} from './api';
import GeneratorPanel from './components/GeneratorPanel';
import BlockEditor from './components/BlockEditor';
import './index.css';

// Toast notification system
function useToast() {
  const [toasts, setToasts] = useState([]);
  const add = (msg, type = 'success') => {
    const id = Date.now();
    setToasts(t => [...t, { id, msg, type }]);
    setTimeout(() => setToasts(t => t.filter(x => x.id !== id)), 4000);
  };
  return { toasts, add };
}

function ToastContainer({ toasts }) {
  const icons = { success: '✅', error: '❌', info: 'ℹ️' };
  return (
    <div className="toast-container">
      {toasts.map(t => (
        <div key={t.id} className={`toast ${t.type}`}>
          <span>{icons[t.type] ?? '🔔'}</span>
          <span>{t.msg}</span>
        </div>
      ))}
    </div>
  );
}

export default function App() {
  const [activeView, setActiveView] = useState('generator');
  const [projects, setProjects] = useState([]);
  const [selectedProject, setSelectedProject] = useState(null);
  const [blocks, setBlocks] = useState([]);
  const [hwTemplates, setHwTemplates] = useState([]);
  const [newProjectName, setNewProjectName] = useState('');
  const [newProjectDesc, setNewProjectDesc] = useState('');
  const [creatingProject, setCreatingProject] = useState(false);
  const [showNewProject, setShowNewProject] = useState(false);
  const [backendOnline, setBackendOnline] = useState(null);
  const { toasts, add: toast } = useToast();

  // Check backend health
  useEffect(() => {
    getProjects()
      .then(p => { setProjects(p); setBackendOnline(true); })
      .catch(() => setBackendOnline(false));
    getHardwareTemplates().then(setHwTemplates).catch(() => { });
  }, []);

  const loadBlocks = useCallback((project) => {
    if (!project) return;
    getBlocksByProject(project.id).then(setBlocks).catch(() => toast('Could not load blocks.', 'error'));
  }, []);

  useEffect(() => { loadBlocks(selectedProject); }, [selectedProject, loadBlocks]);

  const handleCreateProject = async () => {
    if (!newProjectName.trim()) return;
    setCreatingProject(true);
    try {
      const p = await createProject({ name: newProjectName, description: newProjectDesc });
      setProjects(prev => [...prev, p]);
      setSelectedProject(p);
      setNewProjectName(''); setNewProjectDesc('');
      setShowNewProject(false);
      toast(`Project "${p.name}" created!`);
    } catch { toast('Failed to create project.', 'error'); }
    finally { setCreatingProject(false); }
  };

  const handleDeleteProject = async (id) => {
    if (!confirm('Delete this project and all its code blocks?')) return;
    await deleteProject(id);
    setProjects(p => p.filter(x => x.id !== id));
    if (selectedProject?.id === id) { setSelectedProject(null); setBlocks([]); }
    toast('Project deleted.');
  };

  const handleBlockGenerated = (block) => {
    setBlocks(prev => [...prev, block]);
    setActiveView('blocks');
    toast(`Block "${block.name}" generated!`);
  };

  const handleBlockUpdate = (updated) => {
    setBlocks(prev => prev.map(b => b.id === updated.id ? updated : b));
  };

  const handleBlockDelete = async (id) => {
    await deleteBlock(id);
    setBlocks(prev => prev.filter(b => b.id !== id));
    toast('Block deleted.');
  };

  // Stats
  const stats = {
    total: blocks.length,
    validated: blocks.filter(b => b.status === 'Validated' || b.status === 'Exported').length,
    exports: blocks.filter(b => b.status === 'Exported').length,
  };

  const navItems = [
    { id: 'generator', icon: '⚡', label: 'Code Generator' },
    { id: 'blocks', icon: '📑', label: `Code Blocks${blocks.length ? ` (${blocks.length})` : ''}` },
    { id: 'hardware', icon: '🖥️', label: 'Hardware Templates' },
    { id: 'versions', icon: '📜', label: 'Version History' },
  ];

  return (
    <div className="app">
      {/* Header */}
      <header className="header">
        <div className="header-logo">
          <div className="header-logo-icon">⚙️</div>
          <span>PLC Code Generator</span>
          <span className="header-badge">IEC 61131-3</span>
        </div>
        <div className="flex items-center gap-3">
          <span style={{ fontSize: '0.75rem', color: backendOnline === null ? 'var(--text-muted)' : backendOnline ? 'var(--accent-success)' : 'var(--accent-error)' }}>
            <span className="status-dot" style={{ background: backendOnline === null ? 'var(--text-muted)' : backendOnline ? 'var(--accent-success)' : 'var(--accent-error)', boxShadow: backendOnline ? '0 0 8px rgba(16,185,129,0.5)' : 'none' }} />
            {' '}{backendOnline === null ? 'Connecting…' : backendOnline ? 'Backend Online' : 'Backend Offline'}
          </span>
          {selectedProject && (
            <div className="vendor-badge vendor-siemens" style={{ gap: '4px' }}>
              📁 {selectedProject.name}
            </div>
          )}
        </div>
      </header>

      <div className="main-layout">
        {/* Sidebar */}
        <aside className="sidebar">
          {/* Project Selector */}
          <div>
            <div className="flex items-center justify-between mb-2">
              <div className="sidebar-section-title">Project</div>
              <button className="btn btn-secondary btn-sm" style={{ padding: '3px 8px', fontSize: '0.72rem' }} onClick={() => setShowNewProject(s => !s)}>+</button>
            </div>
            {showNewProject && (
              <div style={{ background: 'var(--bg-elevated)', borderRadius: '8px', padding: '10px', marginBottom: '8px', display: 'flex', flexDirection: 'column', gap: '6px' }}>
                <input className="form-input" placeholder="Project name" value={newProjectName} onChange={e => setNewProjectName(e.target.value)} style={{ fontSize: '0.8rem' }} />
                <input className="form-input" placeholder="Description (optional)" value={newProjectDesc} onChange={e => setNewProjectDesc(e.target.value)} style={{ fontSize: '0.8rem' }} />
                <button className="btn btn-primary btn-sm" onClick={handleCreateProject} disabled={creatingProject || !newProjectName.trim()}>
                  {creatingProject ? <span className="spinner" /> : 'Create'}
                </button>
              </div>
            )}
            {projects.length === 0 && !showNewProject && (
              <div className="text-muted text-sm" style={{ padding: '8px 4px' }}>No projects yet. Create one!</div>
            )}
            {projects.map(p => (
              <div key={p.id}
                className={`nav-item ${selectedProject?.id === p.id ? 'active' : ''}`}
                onClick={() => setSelectedProject(p)}
                style={{ justifyContent: 'space-between' }}
              >
                <span>📁 {p.name}</span>
                <button onClick={e => { e.stopPropagation(); handleDeleteProject(p.id); }}
                  style={{ background: 'none', border: 'none', cursor: 'pointer', color: 'var(--accent-error)', fontSize: '0.75rem', padding: '2px 4px' }}>✕</button>
              </div>
            ))}
          </div>

          <div className="divider" />

          {/* Navigation */}
          <div>
            <div className="sidebar-section-title">Workspace</div>
            {navItems.map(item => (
              <div key={item.id} className={`nav-item ${activeView === item.id ? 'active' : ''}`} onClick={() => setActiveView(item.id)}>
                <span className="nav-item-icon">{item.icon}</span>
                {item.label}
              </div>
            ))}
          </div>

          <div className="divider" />

          {/* Stats */}
          {selectedProject && (
            <div>
              <div className="sidebar-section-title">Stats</div>
              <div style={{ display: 'flex', flexDirection: 'column', gap: '6px' }}>
                {[
                  { label: 'Total Blocks', val: stats.total },
                  { label: 'Validated', val: stats.validated },
                  { label: 'Exported', val: stats.exports },
                ].map(s => (
                  <div key={s.label} style={{ display: 'flex', justifyContent: 'space-between', padding: '6px 8px', background: 'var(--bg-elevated)', borderRadius: '6px', fontSize: '0.8rem' }}>
                    <span className="text-muted">{s.label}</span>
                    <span className="text-accent" style={{ fontWeight: 700 }}>{s.val}</span>
                  </div>
                ))}
              </div>
            </div>
          )}
        </aside>

        {/* Main Content */}
        <main className="content-area">
          {/* No project selected */}
          {!selectedProject && (
            <div className="card">
              <div className="empty-state">
                <div className="empty-state-icon">🏭</div>
                <div style={{ fontSize: '1.1rem', fontWeight: 600, color: 'var(--text-primary)' }}>Welcome to PLC Code Generator</div>
                <div className="empty-state-text">Create or select a project from the sidebar to get started. <br />The AI will generate IEC 61131-3 Structured Text code from your natural language descriptions.</div>
                <button className="btn btn-primary mt-4" onClick={() => setShowNewProject(true)}>+ New Project</button>
              </div>
            </div>
          )}

          {/* Generator View */}
          {selectedProject && activeView === 'generator' && (
            <>
              <GeneratorPanel projectId={selectedProject.id} onBlockGenerated={handleBlockGenerated} />
              {blocks.length > 0 && (
                <div className="card" style={{ padding: '1rem 1.5rem' }}>
                  <div className="card-title" style={{ marginBottom: '0.75rem' }}>Recent Blocks</div>
                  {blocks.slice(-3).reverse().map(b => (
                    <div key={b.id} className="nav-item" style={{ marginBottom: '4px' }} onClick={() => setActiveView('blocks')}>
                      <span className={`status-dot ${b.status?.toLowerCase()}`} />
                      <span>{b.name}</span>
                      <span className={`vendor-badge ${b.targetVendor === 'Siemens' ? 'vendor-siemens' : 'vendor-abb'}`} style={{ marginLeft: 'auto', fontSize: '0.68rem' }}>{b.targetVendor}</span>
                    </div>
                  ))}
                </div>
              )}
            </>
          )}

          {/* Blocks View */}
          {selectedProject && activeView === 'blocks' && (
            <div>
              {blocks.length === 0 ? (
                <div className="card">
                  <div className="empty-state">
                    <div className="empty-state-icon">📑</div>
                    <div className="empty-state-text">No code blocks yet. Use the Generator to create your first block.</div>
                    <button className="btn btn-primary mt-4" onClick={() => setActiveView('generator')}>⚡ Go to Generator</button>
                  </div>
                </div>
              ) : (
                blocks.map(block => (
                  <BlockEditor key={block.id} block={block} onUpdate={handleBlockUpdate} onDelete={handleBlockDelete} />
                ))
              )}
            </div>
          )}

          {/* Hardware Templates View */}
          {selectedProject && activeView === 'hardware' && (
            <div className="card">
              <div className="card-header">
                <span className="card-title">🖥️ Hardware Templates</span>
                <span className="text-muted text-sm">{hwTemplates.length} available</span>
              </div>
              {hwTemplates.length === 0 ? (
                <div className="empty-state">
                  <div className="empty-state-icon">🔌</div>
                  <div className="empty-state-text">Start the backend and database to load hardware templates.</div>
                </div>
              ) : (
                <div style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fill, minmax(280px, 1fr))', gap: '1rem' }}>
                  {hwTemplates.map(t => (
                    <div key={t.id} style={{ background: 'var(--bg-elevated)', border: '1px solid var(--border-subtle)', borderRadius: '10px', padding: '1rem' }}>
                      <div className="flex items-center justify-between mb-2">
                        <strong style={{ fontSize: '0.9rem' }}>{t.name}</strong>
                        <span className={`vendor-badge ${t.vendor === 'Siemens' ? 'vendor-siemens' : 'vendor-abb'}`}>{t.vendor}</span>
                      </div>
                      <div className="text-muted text-sm" style={{ display: 'flex', flexDirection: 'column', gap: '3px' }}>
                        <span>📟 CPU: {t.cpuModel}</span>
                        <span>🏭 {t.manufacturer}</span>
                        <span>🔧 FW: {t.firmwareVersion}</span>
                      </div>
                    </div>
                  ))}
                </div>
              )}
            </div>
          )}

          {/* Version History View */}
          {selectedProject && activeView === 'versions' && (
            <div className="card">
              <div className="card-title" style={{ marginBottom: '1rem' }}>📜 Version History</div>
              {blocks.length === 0 ? (
                <div className="empty-state"><div className="empty-state-icon">📜</div><div className="empty-state-text">No blocks in this project yet.</div></div>
              ) : (
                blocks.flatMap(b => (b.history ?? []).map(v => ({ ...v, blockName: b.name }))).sort((a, b) => new Date(b.savedAt) - new Date(a.savedAt)).slice(0, 30).map(v => (
                  <div key={v.id} style={{ display: 'flex', alignItems: 'center', gap: '12px', padding: '10px 12px', borderRadius: '8px', background: 'var(--bg-elevated)', marginBottom: '6px' }}>
                    <span style={{ fontSize: '0.8rem', fontFamily: 'var(--font-mono)', color: 'var(--accent-primary)', minWidth: '50px' }}>v{v.version}</span>
                    <span style={{ fontWeight: 600, fontSize: '0.85rem' }}>{v.blockName}</span>
                    <span className="text-muted text-sm" style={{ flex: 1 }}>{v.changeNote}</span>
                    <span className="text-muted text-sm">{new Date(v.savedAt).toLocaleString()}</span>
                  </div>
                ))
              )}
            </div>
          )}
        </main>
      </div>

      <ToastContainer toasts={toasts} />
    </div>
  );
}
