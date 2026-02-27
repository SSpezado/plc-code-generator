import { useState } from 'react';
import { generateBlock } from '../api';

const VENDOR_OPTIONS = [
    { value: 'Siemens', label: '⚙️ Siemens (TIA Portal)', className: 'vendor-siemens' },
    { value: 'ABB', label: '🔴 ABB (Automation Builder)', className: 'vendor-abb' },
];

const VARIABLE_TYPES = ['BOOL', 'INT', 'UINT', 'DINT', 'REAL', 'LREAL', 'TIME', 'STRING', 'BYTE', 'WORD', 'DWORD'];
const VARIABLE_DIRS = ['VAR_INPUT', 'VAR_OUTPUT', 'VAR'];

const EXAMPLE_PROMPTS = [
    'Create a timer that activates a pump output for 30 seconds after a start signal',
    'Design a conveyor belt control with start, stop and emergency stop',
    'Build a motor control function block with overload protection',
    'Generate a PID temperature controller for a heating system',
    'Create a counter that tracks pieces passing through a sensor',
    'Implement an alarm system that latches on high pressure and requires acknowledge',
];

export default function GeneratorPanel({ projectId, onBlockGenerated }) {
    const [prompt, setPrompt] = useState('');
    const [blockName, setBlockName] = useState('FB_Generated');
    const [vendor, setVendor] = useState('Siemens');
    const [variables, setVariables] = useState([]);
    const [loading, setLoading] = useState(false);
    const [error, setError] = useState(null);

    const addVariable = () => setVariables(v => [...v, { name: '', dataType: 'BOOL', direction: 'VAR_INPUT' }]);
    const removeVariable = (i) => setVariables(v => v.filter((_, idx) => idx !== i));
    const updateVariable = (i, field, value) => setVariables(v => v.map((item, idx) => idx === i ? { ...item, [field]: value } : item));

    const handleGenerate = async () => {
        if (!prompt.trim()) { setError('Please enter a natural language description.'); return; }
        if (!projectId) { setError('Please select or create a project first.'); return; }
        setLoading(true); setError(null);
        try {
            const block = await generateBlock({
                projectId,
                blockName,
                naturalLanguagePrompt: prompt,
                targetVendor: vendor,
                variables: variables.map(v => ({ name: v.name || 'Var1', dataType: v.dataType, direction: v.direction }))
            });
            onBlockGenerated(block);
            setPrompt(''); setVariables([]);
        } catch (e) {
            setError(e.response?.data?.error || 'Generation failed. Is the backend running?');
        } finally {
            setLoading(false);
        }
    };

    return (
        <div className="card">
            <div className="card-header">
                <span className="card-title">🤖 AI Code Generator</span>
                <span className="text-muted text-sm">IEC 61131-3 Structured Text</span>
            </div>

            <div style={{ display: 'flex', flexDirection: 'column', gap: '1rem' }}>
                {/* Block Config Row */}
                <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: '1rem' }}>
                    <div className="form-group">
                        <label className="form-label">Block Name</label>
                        <input className="form-input" value={blockName} onChange={e => setBlockName(e.target.value)} placeholder="FB_MyBlock" />
                    </div>
                    <div className="form-group">
                        <label className="form-label">Target Vendor</label>
                        <select className="form-select" value={vendor} onChange={e => setVendor(e.target.value)}>
                            {VENDOR_OPTIONS.map(o => <option key={o.value} value={o.value}>{o.label}</option>)}
                        </select>
                    </div>
                </div>

                {/* Prompt */}
                <div className="form-group">
                    <label className="form-label">Natural Language Description</label>
                    <textarea
                        className="form-textarea"
                        value={prompt}
                        onChange={e => setPrompt(e.target.value)}
                        placeholder="Describe the control logic in plain language..."
                        style={{ minHeight: '90px' }}
                    />
                    {/* Example prompts */}
                    <div style={{ display: 'flex', flexWrap: 'wrap', gap: '6px', marginTop: '6px' }}>
                        {EXAMPLE_PROMPTS.slice(0, 3).map(p => (
                            <button key={p} className="btn btn-secondary btn-sm" onClick={() => setPrompt(p)} style={{ fontSize: '0.72rem' }}>
                                {p.slice(0, 35)}…
                            </button>
                        ))}
                    </div>
                </div>

                {/* Variables */}
                <div>
                    <div className="flex items-center justify-between mb-2">
                        <label className="form-label">Variables (optional)</label>
                        <button className="btn btn-secondary btn-sm" onClick={addVariable}>+ Add Variable</button>
                    </div>
                    {variables.map((v, i) => (
                        <div key={i} style={{ display: 'grid', gridTemplateColumns: '2fr 1.5fr 1.5fr auto', gap: '0.5rem', marginBottom: '0.5rem', alignItems: 'center' }}>
                            <input className="form-input" placeholder="VarName" value={v.name} onChange={e => updateVariable(i, 'name', e.target.value)} />
                            <select className="form-select" value={v.dataType} onChange={e => updateVariable(i, 'dataType', e.target.value)}>
                                {VARIABLE_TYPES.map(t => <option key={t}>{t}</option>)}
                            </select>
                            <select className="form-select" value={v.direction} onChange={e => updateVariable(i, 'direction', e.target.value)}>
                                {VARIABLE_DIRS.map(d => <option key={d}>{d}</option>)}
                            </select>
                            <button className="btn btn-danger btn-sm" onClick={() => removeVariable(i)}>✕</button>
                        </div>
                    ))}
                </div>

                {error && <div className="lint-error" style={{ borderRadius: '6px' }}><span className="lint-code">ERROR</span>{error}</div>}

                <button className="btn btn-primary btn-lg w-full" onClick={handleGenerate} disabled={loading} id="generate-btn">
                    {loading ? <><span className="spinner" /> Generating…</> : '⚡ Generate Structured Text'}
                </button>
            </div>
        </div>
    );
}
