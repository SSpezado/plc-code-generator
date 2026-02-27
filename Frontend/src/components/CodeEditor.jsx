import Editor from '@monaco-editor/react';

const ST_KEYWORDS = [
    'IF', 'THEN', 'ELSE', 'ELSIF', 'END_IF',
    'FOR', 'TO', 'BY', 'DO', 'END_FOR',
    'WHILE', 'END_WHILE', 'REPEAT', 'UNTIL', 'END_REPEAT',
    'CASE', 'OF', 'END_CASE', 'RETURN', 'EXIT',
    'PROGRAM', 'END_PROGRAM', 'FUNCTION', 'END_FUNCTION',
    'FUNCTION_BLOCK', 'END_FUNCTION_BLOCK',
    'VAR', 'VAR_INPUT', 'VAR_OUTPUT', 'VAR_IN_OUT', 'VAR_GLOBAL', 'END_VAR',
    'TRUE', 'FALSE', 'AND', 'OR', 'NOT', 'XOR', 'MOD',
    'BOOL', 'INT', 'UINT', 'DINT', 'REAL', 'LREAL', 'TIME', 'DATE',
    'STRING', 'BYTE', 'WORD', 'DWORD', 'TON', 'TOF', 'CTU', 'CTD', 'R_TRIG', 'F_TRIG',
    'SEL', 'MAX', 'MIN', 'ABS', 'SQRT', 'SIN', 'COS', 'LN', 'LOG',
];

function defineSTLanguage(monaco) {
    if (monaco.languages.getLanguages().find(l => l.id === 'structured-text')) return;

    monaco.languages.register({ id: 'structured-text', extensions: ['.st', '.scl'], aliases: ['Structured Text', 'IEC 61131-3'] });

    monaco.languages.setMonarchTokensProvider('structured-text', {
        keywords: ST_KEYWORDS,
        ignoreCase: true,
        tokenizer: {
            root: [
                [/\(\*/, 'comment', '@comment'],
                [/\/\/.*$/, 'comment'],
                [/[a-zA-Z_][\w]*/, {
                    cases: {
                        '@keywords': 'keyword',
                        '@default': 'identifier'
                    }
                }],
                [/'[^']*'/, 'string'],
                [/"[^"]*"/, 'string'],
                [/T#[\dmsdhMS_]+/, 'number.time'],
                [/\d+\.\d*([eE][\-+]?\d+)?/, 'number.float'],
                [/\d+/, 'number'],
                [/:=|=>|<>|<=|>=|[+\-*\/=<>]/, 'operator'],
                [/[;,.:()[\]{}]/, 'delimiter'],
            ],
            comment: [
                [/[^(*]+/, 'comment'],
                [/\*\)/, 'comment', '@pop'],
                [/[(*]/, 'comment'],
            ],
        }
    });

    monaco.languages.registerCompletionItemProvider('structured-text', {
        provideCompletionItems: (model, position) => {
            const range = { startLineNumber: position.lineNumber, endLineNumber: position.lineNumber, startColumn: 1, endColumn: position.column };
            const kw = ST_KEYWORDS.map(k => ({
                label: k,
                kind: monaco.languages.CompletionItemKind.Keyword,
                insertText: k,
                range
            }));
            const snippets = [
                { label: 'IF..END_IF', insertText: 'IF ${1:condition} THEN\n\t${2:// statements}\nEND_IF;', kind: monaco.languages.CompletionItemKind.Snippet, insertTextRules: monaco.languages.CompletionItemInsertTextRule.InsertAsSnippet, range },
                { label: 'FOR..END_FOR', insertText: 'FOR ${1:i} := ${2:0} TO ${3:10} DO\n\t${4:// statements}\nEND_FOR;', kind: monaco.languages.CompletionItemKind.Snippet, insertTextRules: monaco.languages.CompletionItemInsertTextRule.InsertAsSnippet, range },
                { label: 'VAR block', insertText: 'VAR\n\t${1:varName} : ${2:BOOL};\nEND_VAR', kind: monaco.languages.CompletionItemKind.Snippet, insertTextRules: monaco.languages.CompletionItemInsertTextRule.InsertAsSnippet, range },
                { label: 'FUNCTION_BLOCK', insertText: 'FUNCTION_BLOCK ${1:FB_Name}\nVAR_INPUT\n\t${2:Enable} : BOOL;\nEND_VAR\nVAR_OUTPUT\n\t${3:Done} : BOOL;\nEND_VAR\nVAR\nEND_VAR\n\n${4:(* Logic here *)}\n\nEND_FUNCTION_BLOCK', kind: monaco.languages.CompletionItemKind.Snippet, insertTextRules: monaco.languages.CompletionItemInsertTextRule.InsertAsSnippet, range },
                { label: 'TON timer', insertText: '${1:Timer}(IN := ${2:Enable}, PT := ${3:T#1S});\n${4:Done} := ${1:Timer}.Q;', kind: monaco.languages.CompletionItemKind.Snippet, insertTextRules: monaco.languages.CompletionItemInsertTextRule.InsertAsSnippet, range },
            ];
            return { suggestions: [...kw, ...snippets] };
        }
    });

    monaco.editor.defineTheme('st-dark', {
        base: 'vs-dark',
        inherit: true,
        rules: [
            { token: 'keyword', foreground: '00d4ff', fontStyle: 'bold' },
            { token: 'comment', foreground: '4a5568', fontStyle: 'italic' },
            { token: 'string', foreground: 'a0c4ff' },
            { token: 'number', foreground: 'fbbf24' },
            { token: 'number.float', foreground: 'fbbf24' },
            { token: 'number.time', foreground: 'fb923c' },
            { token: 'operator', foreground: 'e879f9' },
            { token: 'identifier', foreground: 'e2e8f0' },
            { token: 'delimiter', foreground: '64748b' },
        ],
        colors: {
            'editor.background': '#0a0e1a',
            'editor.foreground': '#e2e8f0',
            'editorLineNumber.foreground': '#2d3748',
            'editorLineNumber.activeForeground': '#4a5568',
            'editor.selectionBackground': '#1e3a5f',
            'editor.lineHighlightBackground': '#111827',
            'editorCursor.foreground': '#00d4ff',
            'editorBracketMatch.background': '#1e3a5f',
        }
    });
}

export default function CodeEditor({ value, onChange, readOnly = false }) {
    const handleMount = (editor, monaco) => {
        defineSTLanguage(monaco);
        monaco.editor.setTheme('st-dark');
    };

    return (
        <div className="editor-container">
            <div className="editor-toolbar">
                <span className="editor-lang-badge">IEC 61131-3 ST</span>
                <span className="text-muted text-sm">Monaco Editor</span>
            </div>
            <Editor
                height="420px"
                language="structured-text"
                value={value}
                onChange={onChange}
                theme="st-dark"
                onMount={handleMount}
                options={{
                    fontSize: 13,
                    fontFamily: "'JetBrains Mono', monospace",
                    fontLigatures: true,
                    minimap: { enabled: true, scale: 0.7 },
                    scrollBeyondLastLine: false,
                    automaticLayout: true,
                    lineNumbers: 'on',
                    renderLineHighlight: 'gutter',
                    suggestOnTriggerCharacters: true,
                    wordWrap: 'on',
                    folding: true,
                    bracketPairColorization: { enabled: true },
                    readOnly,
                }}
            />
        </div>
    );
}
