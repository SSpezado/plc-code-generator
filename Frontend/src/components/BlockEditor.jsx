import { useState } from 'react';
import { lintBlock, updateBlock, exportBlock } from '../api';
import CodeEditor from './CodeEditor';

function downloadBlob(blob, filename) {
    const url = window.URL.createObjectURL(blob);
    const a = document.createElement('a');
    a.href = url; a.download = filename; a.click();
    window.URL.revokeObjectURL(url);
}

export default function BlockEditor({ block, onUpdate, onDelete }) {
    const [code, setCode] = useState(block.structuredTextCode);
    const [lintResult, setLintResult] = useState(null);
    const [saving, setSaving] = useState(false);
    const [linting, setLinting] = useState(false);
    const [exporting, setExporting] = useState(false);
    const [changeNote, setChangeNote] = useState('');

    const isDirty = code !== block.structuredTextCode;

    const handleSave = async () => {
        setSaving(true);
        try {
            const updated = await updateBlock(block.id, { structuredTextCode: code, changeNote: changeNote || 'Manual edit' });
            onUpdate(updated);
            setChangeNote('');
            setLintResult(null);
        } finally { setSaving(false); }
    };

    const handleLint = async () => {
        setLinting(true);
        try {
            // Save first if dirty
            if (isDirty) await handleSave();
            const result = await lintBlock(block.id);
            setLintResult(result);
            if (result.isValid) onUpdate({ ...block, status: 'Validated' });
        } finally { setLinting(false); }
    };

    const handleExport = async () => {
        setExporting(true);
        try {
            const response = await exportBlock(block.id);
            const disposition = response.headers['content-disposition'] || '';
            const match = disposition.match(/filename[^;=\n]*=((['"]).*?\2|[^;\n]*)/);
            const filename = match ? match[1].replace(/['"]/g, '') : `${block.name}_export.xml`;
            downloadBlob(response.data, filename);
            onUpdate({ ...block, status: 'Exported' });
        } catch (e) {
            alert(e.response?.data?.error || 'Export failed. Make sure the block is validated first.');
        } finally { setExporting(false); }
    };

    const statusClass = block.status?.toLowerCase() ?? 'draft';
    const vendorClass = block.targetVendor === 'Siemens' ? 'vendor-siemens' : 'vendor-abb';
    const canExport = block.status === 'Validated' || block.status === 'Exported';

    return (
        <div className="card" style={{ marginBottom: '1rem' }}>
            {/* Header */}
            <div className="card-header" style={{ flexWrap: 'wrap', gap: '0.5rem' }}>
                <div className="flex items-center gap-3">
                    <span className={`status-dot ${statusClass}`} title={block.status} />
                    <strong style={{ fontSize: '1rem' }}>{block.name}</strong>
                    <span className={`vendor-badge ${vendorClass}`}>{block.targetVendor}</span>
                    <span className="text-muted text-sm">v{block.version}</span>
                </div>
                <div className="flex gap-2 items-center">
                    {isDirty && (
                        <input
                            className="form-input" style={{ width: '180px', height: '32px', fontSize: '0.78rem', padding: '0 8px' }}
                            placeholder="Change note…" value={changeNote} onChange={e => setChangeNote(e.target.value)}
                        />
                    )}
                    {isDirty && <button className="btn btn-secondary btn-sm" onClick={handleSave} disabled={saving}>{saving ? <span className="spinner" /> : '💾 Save'}</button>}
                    <button className="btn btn-secondary btn-sm" onClick={handleLint} disabled={linting} id={`lint-btn-${block.id}`}>
                        {linting ? <span className="spinner" /> : '🔍 Lint'}
                    </button>
                    <button className="btn btn-success btn-sm" onClick={handleExport} disabled={exporting || !canExport} id={`export-btn-${block.id}`} title={!canExport ? 'Validate code first' : 'Export to XML'}>
                        {exporting ? <span className="spinner" /> : '📦 Export'}
                    </button>
                    <button className="btn btn-danger btn-sm" onClick={() => onDelete(block.id)}>🗑</button>
                </div>
            </div>

            {/* Prompt info */}
            {block.naturalLanguagePrompt && (
                <div style={{ background: 'rgba(0,212,255,0.05)', border: '1px solid rgba(0,212,255,0.1)', borderRadius: '6px', padding: '8px 12px', marginBottom: '0.75rem', fontSize: '0.8rem', color: 'var(--text-secondary)' }}>
                    🤖 <em>"{block.naturalLanguagePrompt}"</em>
                </div>
            )}

            {/* Monaco Editor */}
            <CodeEditor value={code} onChange={setCode} />

            {/* Lint Results */}
            {lintResult && (
                <div className="lint-panel mt-4">
                    {lintResult.isValid && lintResult.errors.length === 0 && (
                        <div className="lint-success">✅ Code validated successfully — ready for export.</div>
                    )}
                    {lintResult.errors.map((e, i) => (
                        <div key={i} className="lint-error">
                            <span className="lint-code">{e.code}</span>
                            {e.message}
                            {e.line && <span className="lint-line">Line {e.line}</span>}
                        </div>
                    ))}
                    {lintResult.warnings.map((w, i) => (
                        <div key={i} className="lint-warning">
                            <span className="lint-code">{w.code}</span>
                            {w.message}
                        </div>
                    ))}
                </div>
            )}
        </div>
    );
}
