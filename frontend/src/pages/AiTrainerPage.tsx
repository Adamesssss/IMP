import { useEffect, useRef, useState, type FormEvent } from 'react'
import { Link } from 'react-router'
import { ApiError, apiFetch } from '../api'
import { formatKg } from '../format'
import type { ChatHistory, ChatMessage, ChatReply } from '../types'

// Návrhy otázek, které se ukážou, když konverzace ještě nezačala.
const SUGGESTIONS = ['Co mám dnes cvičit?', 'Jak zlepšit bench press?', 'Kolik sérií týdně na nohy?']

// Konverzace s AI trenérem. Trenér zná cíl, úroveň, hmotnost a poslední tréninky uživatele.
export default function AiTrainerPage() {
  const [chat, setChat] = useState<ChatHistory | null>(null)
  const [text, setText] = useState('')
  const [sending, setSending] = useState(false)
  const [error, setError] = useState('')
  const bottomRef = useRef<HTMLDivElement>(null)

  // Načtení historie konverzace a stavu limitu.
  useEffect(() => {
    apiFetch<ChatHistory>('/api/ai/chat')
      .then(setChat)
      .catch((err) => setError(err instanceof ApiError ? err.message : 'Konverzaci se nepodařilo načíst.'))
  }, [])

  // Po každé nové zprávě posun stránky na konec konverzace.
  useEffect(() => {
    bottomRef.current?.scrollIntoView({ behavior: 'smooth', block: 'end' })
  }, [chat?.messages.length, sending])

  async function send(message: string) {
    if (!chat || !message.trim() || sending) return
    setError('')
    setSending(true)
    try {
      const result = await apiFetch<ChatReply>('/api/ai/chat', { method: 'POST', body: { message } })
      setChat({
        ...chat,
        remaining: result.remaining,
        messages: [...chat.messages, result.userMessage, result.reply],
      })
      setText('')
    } catch (err) {
      // 429 = vyčerpaný limit, 503 = AI služba neodpovídá. Text zprávy nechám v poli pro další pokus.
      setError(err instanceof ApiError ? err.message : 'Zprávu se nepodařilo odeslat.')
    } finally {
      setSending(false)
    }
  }

  function handleSubmit(e: FormEvent) {
    e.preventDefault()
    send(text)
  }

  if (!chat) {
    return error ? <div className="error-box">{error}</div> : <p className="muted">Načítám…</p>
  }

  const ctx = chat.context
  const canSend = chat.configured && chat.remaining > 0 && !sending

  return (
    <div className="narrow">
      <div>
        <h1>AI trenér</h1>
        <p className="muted">Ptej se na trénink, výživu a regeneraci. Odpovědi jsou doporučení, nenahrazují lékaře.</p>
      </div>

      <div className="card ai-context">
        <div className="bold">Co o tobě trenér ví</div>
        <div className="muted small">
          Cíl: {ctx.goal ?? 'neuvedeno'} · Úroveň: {ctx.level ?? 'neuvedeno'} · Hmotnost:{' '}
          {ctx.weightKg ? formatKg(ctx.weightKg) : 'neuvedeno'} · Posledních tréninků: {ctx.recentWorkoutCount}
        </div>
        {(!ctx.goal || !ctx.level) && (
          <div className="small">
            <Link to="/profil">Doplň cíl a úroveň v profilu</Link>, ať jsou doporučení přesnější.
          </div>
        )}
      </div>

      {!chat.configured && <div className="error-box">AI trenér zatím není na serveru nastavený.</div>}

      <div className="chat">
        {chat.messages.length === 0 && (
          <div className="card center">
            <p className="bold">Zatím jste si nepsali.</p>
            <div className="row wrap suggestions">
              {SUGGESTIONS.map((s) => (
                <button key={s} type="button" className="btn btn-secondary btn-small" disabled={!canSend} onClick={() => send(s)}>
                  {s}
                </button>
              ))}
            </div>
          </div>
        )}
        {chat.messages.map((m: ChatMessage) => (
          <div key={m.id} className={m.role === 'user' ? 'bubble bubble-user' : 'bubble bubble-ai'}>
            {m.content}
          </div>
        ))}
        {sending && <div className="bubble bubble-ai muted">Trenér píše…</div>}
        <div ref={bottomRef} />
      </div>

      {error && (
        <div className="error-box" role="alert">
          {error}
        </div>
      )}

      <form className="card stack" onSubmit={handleSubmit} noValidate>
        <label className="field">
          <span>Tvoje zpráva</span>
          <textarea
            value={text}
            onChange={(e) => setText(e.target.value)}
            rows={2}
            maxLength={1000}
            placeholder="Napiš trenérovi…"
            disabled={!chat.configured}
          />
        </label>
        <div className="row space-between wrap">
          <span className="muted small">
            Zbývá {chat.remaining} z {chat.limit} zpráv za hodinu
          </span>
          <button className="btn btn-primary" disabled={!canSend || !text.trim()}>
            {sending ? 'Odesílám…' : 'Odeslat'}
          </button>
        </div>
      </form>
    </div>
  )
}