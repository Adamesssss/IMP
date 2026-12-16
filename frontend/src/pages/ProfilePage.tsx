import { useEffect, useState, type FormEvent } from 'react'
import { ApiError, apiFetch } from '../api'
import { useAuth } from '../authContext'
import { GOALS, LEVELS } from '../options'
import type { Profile } from '../types'

// Profil uživatele. Cíl, úroveň a hmotnost využívá AI trenér.
export default function ProfilePage() {
  const { user, updateUser, logout } = useAuth()

  const [email, setEmail] = useState('')
  const [displayName, setDisplayName] = useState('')
  const [heightCm, setHeightCm] = useState('')
  const [weightKg, setWeightKg] = useState('')
  const [level, setLevel] = useState('')
  const [goal, setGoal] = useState('')
  const [loaded, setLoaded] = useState(false)
  const [errors, setErrors] = useState<string[]>([])
  const [saved, setSaved] = useState(false)
  const [saving, setSaving] = useState(false)

  // Načtení profilu a předvyplnění formuláře.
  useEffect(() => {
    apiFetch<Profile>('/api/profile')
      .then((p) => {
        setEmail(p.email)
        setDisplayName(p.displayName)
        setHeightCm(p.heightCm ? String(p.heightCm) : '')
        setWeightKg(p.weightKg ? String(p.weightKg) : '')
        setLevel(p.level ?? '')
        setGoal(p.goal ?? '')
        setLoaded(true)
      })
      .catch((err) => setErrors(err instanceof ApiError ? err.messages : ['Profil se nepodařilo načíst.']))
  }, [])

  function validate(): string[] {
    const list: string[] = []
    if (!displayName.trim()) list.push('Zadej jméno.')
    if (heightCm.trim()) {
      const h = Number(heightCm)
      if (!Number.isInteger(h) || h < 100 || h > 250) list.push('Výška musí být 100 až 250 cm.')
    }
    if (weightKg.trim()) {
      const w = Number(weightKg.replace(',', '.'))
      if (Number.isNaN(w) || w < 30 || w > 300) list.push('Hmotnost musí být 30 až 300 kg.')
    }
    return list
  }

  async function handleSubmit(e: FormEvent) {
    e.preventDefault()
    setSaved(false)
    const list = validate()
    setErrors(list)
    if (list.length > 0) return

    setSaving(true)
    try {
      const result = await apiFetch<Profile>('/api/profile', {
        method: 'PUT',
        body: {
          displayName: displayName.trim(),
          heightCm: heightCm.trim() ? Number(heightCm) : null,
          weightKg: weightKg.trim() ? Number(weightKg.replace(',', '.')) : null,
          level: level || null,
          goal: goal || null,
        },
      })
      // Nové jméno se hned ukáže i v menu.
      if (user) updateUser({ ...user, displayName: result.displayName })
      setSaved(true)
    } catch (err) {
      setErrors(err instanceof ApiError ? err.messages : ['Profil se nepodařilo uložit.'])
    } finally {
      setSaving(false)
    }
  }

  if (!loaded) {
    return errors.length > 0 ? <div className="error-box">{errors[0]}</div> : <p className="muted">Načítám…</p>
  }

  return (
    <form className="narrow" onSubmit={handleSubmit} noValidate>
      <div>
        <h1>Profil</h1>
        <p className="muted">Cíl, úroveň a hmotnost využívá AI trenér při doporučeních.</p>
      </div>

      <div className="card stack">
        <label className="field">
          <span>E-mail</span>
          <input value={email} disabled />
        </label>
        <label className="field">
          <span>Jméno</span>
          <input value={displayName} onChange={(e) => setDisplayName(e.target.value)} maxLength={50} />
        </label>
        <div className="row wrap">
          <label className="field grow">
            <span>Výška (cm)</span>
            <input type="number" min={100} max={250} value={heightCm} onChange={(e) => setHeightCm(e.target.value)} />
          </label>
          <label className="field grow">
            <span>Hmotnost (kg)</span>
            <input
              type="number"
              step="0.1"
              min={30}
              max={300}
              value={weightKg}
              onChange={(e) => setWeightKg(e.target.value)}
            />
          </label>
        </div>
        <div className="row wrap">
          <label className="field grow">
            <span>Úroveň</span>
            <select value={level} onChange={(e) => setLevel(e.target.value)}>
              <option value="">Neuvedeno</option>
              {LEVELS.map((l) => (
                <option key={l}>{l}</option>
              ))}
            </select>
          </label>
          <label className="field grow">
            <span>Cíl</span>
            <select value={goal} onChange={(e) => setGoal(e.target.value)}>
              <option value="">Neuvedeno</option>
              {GOALS.map((g) => (
                <option key={g}>{g}</option>
              ))}
            </select>
          </label>
        </div>
      </div>

      {saved && <div className="success-box">Profil je uložený.</div>}
      {errors.length > 0 && (
        <div className="error-box" role="alert">
          {errors.map((m) => (
            <div key={m}>{m}</div>
          ))}
        </div>
      )}

      {/* Podle návrhu je v profilu i odhlášení (na mobilu jediné místo, kde je). */}
      <div className="row space-between">
        <button type="button" className="btn btn-secondary" onClick={logout}>
          Odhlásit se
        </button>
        <button className="btn btn-primary" disabled={saving}>
          {saving ? 'Ukládám…' : 'Uložit profil'}
        </button>
      </div>
    </form>
  )
}