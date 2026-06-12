const fileInput = document.getElementById('fileInput');
const clearBtn = document.getElementById('clearBtn');
const dropZone = document.getElementById('dropZone');
const emptyState = document.getElementById('emptyState');
const preview = document.getElementById('preview');
const fileName = document.getElementById('fileName');
const fileMeta = document.getElementById('fileMeta');
const lineCount = document.getElementById('lineCount');
const wordCount = document.getElementById('wordCount');

const escapeHtml = (value) => value
  .replaceAll('&', '&amp;')
  .replaceAll('<', '&lt;')
  .replaceAll('>', '&gt;')
  .replaceAll('"', '&quot;')
  .replaceAll("'", '&#039;');

const inlineMarkdown = (value) => escapeHtml(value)
  .replace(/`([^`]+)`/g, '<code>$1</code>')
  .replace(/!\[([^\]]*)\]\(([^)\s]+)(?:\s+"[^"]*")?\)/g, '<img alt="$1" src="$2" class="max-w-full rounded-md border border-slate-200" />')
  .replace(/\[([^\]]+)\]\(([^)\s]+)(?:\s+"[^"]*")?\)/g, '<a href="$2" target="_blank" rel="noopener noreferrer">$1</a>')
  .replace(/\*\*([^*]+)\*\*/g, '<strong>$1</strong>')
  .replace(/__([^_]+)__/g, '<strong>$1</strong>')
  .replace(/\*([^*]+)\*/g, '<em>$1</em>')
  .replace(/_([^_]+)_/g, '<em>$1</em>');

function parseTable(lines, start) {
  if (start + 1 >= lines.length) return null;
  const header = lines[start].trim();
  const divider = lines[start + 1].trim();
  if (!header.includes('|') || !/^\|?\s*:?-{3,}:?\s*(\|\s*:?-{3,}:?\s*)+\|?$/.test(divider)) return null;

  const split = (row) => row.replace(/^\||\|$/g, '').split('|').map((cell) => inlineMarkdown(cell.trim()));
  const headers = split(header);
  const rows = [];
  let index = start + 2;
  while (index < lines.length && lines[index].includes('|') && lines[index].trim()) {
    rows.push(split(lines[index].trim()));
    index += 1;
  }

  const thead = `<thead><tr>${headers.map((cell) => `<th>${cell}</th>`).join('')}</tr></thead>`;
  const tbody = `<tbody>${rows.map((row) => `<tr>${row.map((cell) => `<td>${cell}</td>`).join('')}</tr>`).join('')}</tbody>`;
  return { html: `<table>${thead}${tbody}</table>`, next: index };
}

function renderMarkdown(markdown) {
  const lines = markdown.replace(/\r\n/g, '\n').split('\n');
  const html = [];
  let i = 0;

  while (i < lines.length) {
    const line = lines[i];
    const trimmed = line.trim();

    if (!trimmed) {
      i += 1;
      continue;
    }

    if (trimmed.startsWith('```')) {
      const code = [];
      i += 1;
      while (i < lines.length && !lines[i].trim().startsWith('```')) {
        code.push(lines[i]);
        i += 1;
      }
      html.push(`<pre><code>${escapeHtml(code.join('\n'))}</code></pre>`);
      i += 1;
      continue;
    }

    const table = parseTable(lines, i);
    if (table) {
      html.push(table.html);
      i = table.next;
      continue;
    }

    const heading = trimmed.match(/^(#{1,6})\s+(.+)$/);
    if (heading) {
      const level = Math.min(heading[1].length, 4);
      html.push(`<h${level}>${inlineMarkdown(heading[2])}</h${level}>`);
      i += 1;
      continue;
    }

    if (/^[-*_]{3,}$/.test(trimmed)) {
      html.push('<hr />');
      i += 1;
      continue;
    }

    if (trimmed.startsWith('>')) {
      const quote = [];
      while (i < lines.length && lines[i].trim().startsWith('>')) {
        quote.push(lines[i].trim().replace(/^>\s?/, ''));
        i += 1;
      }
      html.push(`<blockquote>${quote.map(inlineMarkdown).join('<br />')}</blockquote>`);
      continue;
    }

    if (/^[-*+]\s+/.test(trimmed) || /^\d+\.\s+/.test(trimmed)) {
      const ordered = /^\d+\.\s+/.test(trimmed);
      const items = [];
      const pattern = ordered ? /^\d+\.\s+/ : /^[-*+]\s+/;
      while (i < lines.length && pattern.test(lines[i].trim())) {
        items.push(`<li>${inlineMarkdown(lines[i].trim().replace(pattern, ''))}</li>`);
        i += 1;
      }
      html.push(`<${ordered ? 'ol' : 'ul'}>${items.join('')}</${ordered ? 'ol' : 'ul'}>`);
      continue;
    }

    const paragraph = [trimmed];
    i += 1;
    while (i < lines.length && lines[i].trim() && !/^(#{1,6})\s+/.test(lines[i].trim()) && !lines[i].trim().startsWith('```')) {
      if (/^[-*+]\s+/.test(lines[i].trim()) || /^\d+\.\s+/.test(lines[i].trim()) || lines[i].trim().startsWith('>')) break;
      paragraph.push(lines[i].trim());
      i += 1;
    }
    html.push(`<p>${inlineMarkdown(paragraph.join(' '))}</p>`);
  }

  return html.join('\n');
}

function updateStats(text, file) {
  fileName.textContent = file.name;
  fileMeta.textContent = `${(file.size / 1024).toFixed(1)} KB - Cập nhật: ${new Date(file.lastModified).toLocaleString('vi-VN')}`;
  lineCount.textContent = text ? text.split(/\r\n|\r|\n/).length.toString() : '0';
  wordCount.textContent = (text.match(/[\p{L}\p{N}_-]+/gu) || []).length.toString();
}

function openFile(file) {
  if (!file) return;
  const allowed = /\.(md|markdown|txt)$/i.test(file.name) || ['text/markdown', 'text/plain', ''].includes(file.type);
  if (!allowed) {
    alert('Vui lòng chọn file Markdown hoặc text.');
    return;
  }

  const reader = new FileReader();
  reader.onload = () => {
    const text = String(reader.result || '');
    preview.innerHTML = renderMarkdown(text);
    preview.classList.remove('hidden');
    emptyState.classList.add('hidden');
    updateStats(text, file);
  };
  reader.readAsText(file, 'utf-8');
}

fileInput.addEventListener('change', (event) => openFile(event.target.files[0]));
clearBtn.addEventListener('click', () => {
  fileInput.value = '';
  preview.innerHTML = '';
  preview.classList.add('hidden');
  emptyState.classList.remove('hidden');
  fileName.textContent = 'Chưa chọn file';
  fileMeta.textContent = 'Kéo file Markdown vào vùng bên phải.';
  lineCount.textContent = '0';
  wordCount.textContent = '0';
});

['dragenter', 'dragover'].forEach((name) => {
  dropZone.addEventListener(name, (event) => {
    event.preventDefault();
    dropZone.classList.add('drop-active');
  });
});

['dragleave', 'drop'].forEach((name) => {
  dropZone.addEventListener(name, (event) => {
    event.preventDefault();
    dropZone.classList.remove('drop-active');
  });
});

dropZone.addEventListener('drop', (event) => openFile(event.dataTransfer.files[0]));
