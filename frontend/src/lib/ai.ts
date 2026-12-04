import axios from 'axios';
import type { JSONContent } from '@tiptap/react';
import api from './api';
import { problemMessage } from './problem';

export type ProposalAction = 'replace' | 'insert';

export interface ParsedReply {
  proposal: { action: ProposalAction; content: string } | null;
  text: string; // proposal değilse normal mesaj
}

/** AI yanıtındaki [ÖNERI:*] etiketini ayrıştırır. */
export function parseProposal(raw: string): ParsedReply {
  const stripped = stripOuterFence(raw);
  const replace = '[ÖNERI:DEĞİŞTİR]';
  const insert = '[ÖNERI:EKLE]';

  if (stripped.startsWith(replace)) {
    return { proposal: { action: 'replace', content: stripped.slice(replace.length).trim() }, text: '' };
  }
  if (stripped.startsWith(insert)) {
    return { proposal: { action: 'insert', content: stripped.slice(insert.length).trim() }, text: '' };
  }
  return { proposal: null, text: stripped };
}

/** AI bazen tüm yanıtı ``` ile sarıyor — dış fence'i soyar. */
export function stripOuterFence(text: string): string {
  const t = text.trim();
  if (!t.startsWith('```') || !t.endsWith('```') || t.length <= 6) return t;

  const lines = t.split(/\r?\n/);
  // Tek satırlık fence: ```metin```
  if (lines.length === 1) return t.slice(3, -3).trim();

  // Yalnızca ilk ve son satır fence ise soy. Arada başka fence varsa yanıt dış sarmal değil,
  // ayrı kod bloklarıyla başlayıp bitiyordur — dokunma.
  const fenceLines = lines.filter(l => l.trimStart().startsWith('```')).length;
  if (fenceLines !== 2 || lines[lines.length - 1].trim() !== '```') return t;
  return lines.slice(1, -1).join('\n').trim();
}

/** TipTap JSON dokümanını düz metne çevirir (özyinelemeli). */
export function jsonToText(json: JSONContent | null | undefined): string {
  if (!json) return '';
  const blockTypes = new Set(['paragraph', 'heading', 'blockquote', 'codeBlock', 'listItem', 'horizontalRule']);
  let out = '';
  const walk = (n: JSONContent) => {
    if (n.text) out += n.text;
    if (n.content) n.content.forEach(walk);
    if (n.type && blockTypes.has(n.type)) out += '\n';
  };
  walk(json);
  return out.replace(/\n{3,}/g, '\n\n').trim();
}

export interface ChatTurn {
  role: 'user' | 'assistant';
  content: string;
}

export interface NoteContext {
  title: string;
  text: string;
}

interface ChatOptions {
  context: NoteContext;
  history: ChatTurn[];
  message: string;
  signal?: AbortSignal;
}

/**
 * Not editörü AI sohbeti. İstek backend'e (/ai/chat) gider; OpenAI anahtarı yalnızca
 * sunucuda tutulur ve tarayıcıya hiç ulaşmaz. System prompt da backend'de oluşturulur.
 */
export async function chatWithNoteContext({
  context,
  history,
  message,
  signal,
}: ChatOptions): Promise<string> {
  try {
    const { data } = await api.post<{ result: string }>(
      '/ai/chat',
      { title: context.title, noteText: context.text, history, message },
      { signal },
    );
    return data.result ?? '';
  } catch (err) {
    if (axios.isCancel(err)) {
      throw new DOMException('İstek iptal edildi', 'AbortError');
    }
    if (axios.isAxiosError(err)) {
      const serverMsg = problemMessage(err.response?.data);
      throw new Error(serverMsg || `AI isteği başarısız (${err.response?.status ?? 'ağ hatası'})`);
    }
    throw err;
  }
}
