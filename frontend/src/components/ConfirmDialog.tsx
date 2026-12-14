import { useEffect, type ReactNode } from 'react'

// Potvrzovací okno (např. „Opravdu smazat trénink?“). Zobrazí se přes celou stránku.
interface Props {
  title: string
  children: ReactNode
  confirmLabel: string
  busy?: boolean
  onConfirm: () => void
  onCancel: () => void
}

export default function ConfirmDialog({ title, children, confirmLabel, busy = false, onConfirm, onCancel }: Props) {
  // Klávesa Escape okno zavře (stejně jako tlačítko Zrušit).
  useEffect(() => {
    function onKey(e: KeyboardEvent) {
      if (e.key === 'Escape') onCancel()
    }
    window.addEventListener('keydown', onKey)
    return () => window.removeEventListener('keydown', onKey)
  }, [onCancel])

  return (
    <div className="dialog-backdrop" onClick={onCancel}>
      {/* Klik dovnitř okna ho nezavře, klik na tmavé pozadí ano. */}
      <div
        className="dialog card"
        role="dialog"
        aria-modal="true"
        aria-labelledby="dialog-title"
        onClick={(e) => e.stopPropagation()}
      >
        <h2 id="dialog-title">{title}</h2>
        <div className="muted">{children}</div>
        <div className="row dialog-buttons">
          <button type="button" className="btn btn-secondary" onClick={onCancel} disabled={busy}>
            Zrušit
          </button>
          <button type="button" className="btn btn-danger-solid" onClick={onConfirm} disabled={busy}>
            {busy ? 'Pracuji…' : confirmLabel}
          </button>
        </div>
      </div>
    </div>
  )
}