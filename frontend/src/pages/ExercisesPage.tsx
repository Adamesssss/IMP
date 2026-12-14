import { useEffect, useState, type FormEvent } from 'react'
import { ApiError, apiFetch } from '../api'
import { useAuth } from '../authContext'
import ConfirmDialog from '../components/ConfirmDialog'
import { EQUIPMENT, LEVELS, MUSCLE_GROUPS } from '../options'
import type { Exercise, ExerciseRequest } from '../types'

// Databáze cviků: filtr podle svalové skupiny a vybavení, hledání podle názvu.
// Administrátor tu navíc může cviky přidávat, upravovat a mazat.
export default function ExercisesPage() {
  const { user } = useAuth()
  const isAdmin = user?.role === 'admin'

  const [muscleGroup, setMuscleGroup] = useState('')
  const [equipment, setEquipment] = useState('')
  const [search, setSearch] = useState('')
  const [exercises, setExercises] = useState<Exercise[] | null>(null)
  const [error, setError] = useState('')
  const [message, setMessage] = useState('')
  // Číslo, které zvětším, když chci seznam načíst znovu (po přidání, úpravě, smazání).
  const [reloadKey, setReloadKey] = useState(0)

  // Správa (jen admin): který cvik se upravuje / maže. 'new' = přidání nového.
  const [editing, setEditing] = useState<Exercise | 'new' | null>(null)
  const [deleting, setDeleting] = useState<Exercise | null>(null)
  const [busy, setBusy] = useState(false)

  // Při každé změně filtru se zeptám backendu znovu: GET /api/exercises?muscleGroup=…&equipment=…&search=…
  useEffect(() => {
    const params = new URLSearchParams()
    if (muscleGroup) params.set('muscleGroup', muscleGroup)
    if (equipment) params.set('equipment', equipment)
    if (search.trim()) params.set('search', search.trim())

    apiFetch<Exercise[]>(`/api/exercises?${params}`)
      .then((list) => {
        setExercises(list)
        setError('')
      })
      .catch((err) => setError(err instanceof ApiError ? err.message : 'Nepodařilo se načíst cviky.'))
  }, [muscleGroup, equipment, search, reloadKey])

  function afterChange(text: string) {
    setEditing(null)
    setDeleting(null)
    setMessage(text)
    setReloadKey((k) => k + 1)
  }

  async function handleDelete() {
    if (!deleting) return
    setBusy(true)
    try {
      await apiFetch<null>(`/api/admin/exercises/${deleting.id}`, { method: 'DELETE' })
      afterChange(`Cvik „${deleting.name}“ byl smazán.`)
    } catch (err) {
      // Typicky 409: cvik je použitý v tréninku.
      setError(err instanceof ApiError ? err.message : 'Cvik se nepodařilo smazat.')
      setDeleting(null)
    } finally {
      setBusy(false)
    }
  }

  return (
    <>
      <div className="page-header">
        <div>
          <h1>Databáze cviků</h1>
          <p className="muted">Cviky, ze kterých skládáš tréninky a které doporučuje AI trenér</p>
        </div>
        {isAdmin && (
          <button
            type="button"
            className="btn btn-primary"
            onClick={() => {
              setMessage('')
              setEditing('new')
            }}
          >
            + Přidat cvik
          </button>
        )}
      </div>

      <div className="card row wrap filters">
        <label className="field grow">
          <span>Hledat podle názvu</span>
          <input value={search} onChange={(e) => setSearch(e.target.value)} placeholder="např. dřep" />
        </label>
        <label className="field grow">
          <span>Svalová skupina</span>
          <select value={muscleGroup} onChange={(e) => setMuscleGroup(e.target.value)}>
            <option value="">Všechny</option>
            {MUSCLE_GROUPS.map((g) => (
              <option key={g}>{g}</option>
            ))}
          </select>
        </label>
        <label className="field grow">
          <span>Vybavení</span>
          <select value={equipment} onChange={(e) => setEquipment(e.target.value)}>
            <option value="">Jakékoli</option>
            {EQUIPMENT.map((g) => (
              <option key={g}>{g}</option>
            ))}
          </select>
        </label>
      </div>

      {message && <div className="success-box">{message}</div>}
      {error && <div className="error-box">{error}</div>}
      {editing === 'new' && (
        <ExerciseForm exercise={null} onSaved={afterChange} onCancel={() => setEditing(null)} />
      )}
      {exercises === null && !error && <p className="muted">Načítám…</p>}
      {exercises?.length === 0 && <p className="muted">Žádný cvik neodpovídá filtru.</p>}

      <div className="list">
        {exercises?.map((ex) =>
          editing !== 'new' && editing?.id === ex.id ? (
            <ExerciseForm key={ex.id} exercise={ex} onSaved={afterChange} onCancel={() => setEditing(null)} />
          ) : (
            <div key={ex.id} className="card stack exercise-card">
              <div className="row space-between">
                <div>
                  <h2>{ex.name}</h2>
                  <div className="muted small">
                    {[ex.muscleGroup, ex.equipment, ex.difficulty].filter(Boolean).join(' · ')}
                  </div>
                </div>
                {ex.rating !== null && <div className="rating">Hodnocení {ex.rating}/10</div>}
              </div>
              {ex.description && <p>{ex.description}</p>}
              {ex.source && (
                <div className="small muted">
                  Zdroj:{' '}
                  {ex.source.startsWith('http') ? (
                    <a href={ex.source} target="_blank" rel="noreferrer">
                      {ex.source}
                    </a>
                  ) : (
                    ex.source
                  )}
                </div>
              )}
              {isAdmin && (
                <div className="row">
                  <button
                    type="button"
                    className="btn btn-secondary btn-small"
                    onClick={() => {
                      setMessage('')
                      setEditing(ex)
                    }}
                  >
                    Upravit
                  </button>
                  <button type="button" className="btn btn-danger btn-small" onClick={() => setDeleting(ex)}>
                    Smazat
                  </button>
                </div>
              )}
            </div>
          ),
        )}
      </div>

      {deleting && (
        <ConfirmDialog
          title="Opravdu smazat cvik?"
          confirmLabel="Smazat cvik"
          busy={busy}
          onConfirm={handleDelete}
          onCancel={() => setDeleting(null)}
        >
          Cvik „{deleting.name}“ zmizí z databáze cviků. Cvik použitý v nějakém tréninku smazat nejde.
        </ConfirmDialog>
      )}
    </>
  )
}

// Formulář pro přidání (exercise = null) nebo úpravu cviku. Vidí ho jen administrátor.
function ExerciseForm({
  exercise,
  onSaved,
  onCancel,
}: {
  exercise: Exercise | null
  onSaved: (message: string) => void
  onCancel: () => void
}) {
  const [name, setName] = useState(exercise?.name ?? '')
  const [muscleGroup, setMuscleGroup] = useState(exercise?.muscleGroup ?? '')
  const [equipment, setEquipment] = useState(exercise?.equipment ?? '')
  const [difficulty, setDifficulty] = useState(exercise?.difficulty ?? '')
  const [rating, setRating] = useState(exercise?.rating ? String(exercise.rating) : '')
  const [description, setDescription] = useState(exercise?.description ?? '')
  const [source, setSource] = useState(exercise?.source ?? '')
  const [errors, setErrors] = useState<string[]>([])
  const [saving, setSaving] = useState(false)

  function validate(): string[] {
    const list: string[] = []
    if (!name.trim()) list.push('Zadej název cviku.')
    if (!muscleGroup) list.push('Vyber svalovou skupinu.')
    if (rating.trim()) {
      const r = Number(rating)
      if (!Number.isInteger(r) || r < 1 || r > 10) list.push('Hodnocení musí být 1 až 10.')
    }
    return list
  }

  async function handleSubmit(e: FormEvent) {
    e.preventDefault()
    const list = validate()
    setErrors(list)
    if (list.length > 0) return

    const body: ExerciseRequest = {
      name: name.trim(),
      muscleGroup,
      equipment: equipment || null,
      difficulty: difficulty || null,
      description: description.trim() || null,
      rating: rating.trim() ? Number(rating) : null,
      source: source.trim() || null,
    }

    setSaving(true)
    try {
      if (exercise) {
        await apiFetch<Exercise>(`/api/admin/exercises/${exercise.id}`, { method: 'PUT', body })
        onSaved(`Cvik „${body.name}“ byl upraven.`)
      } else {
        await apiFetch<Exercise>('/api/admin/exercises', { method: 'POST', body })
        onSaved(`Cvik „${body.name}“ byl přidán.`)
      }
    } catch (err) {
      setErrors(err instanceof ApiError ? err.messages : ['Cvik se nepodařilo uložit.'])
      setSaving(false)
    }
  }

  return (
    <form className="card stack exercise-form" onSubmit={handleSubmit} noValidate>
      <h2>{exercise ? `Upravit cvik: ${exercise.name}` : 'Nový cvik'}</h2>
      <div className="row wrap">
        <label className="field grow-2">
          <span>Název</span>
          <input value={name} onChange={(e) => setName(e.target.value)} maxLength={100} />
        </label>
        <label className="field grow">
          <span>Svalová skupina</span>
          <select value={muscleGroup} onChange={(e) => setMuscleGroup(e.target.value)}>
            <option value="">Vyber…</option>
            {MUSCLE_GROUPS.map((g) => (
              <option key={g}>{g}</option>
            ))}
          </select>
        </label>
      </div>
      <div className="row wrap">
        <label className="field grow">
          <span>Vybavení</span>
          <select value={equipment} onChange={(e) => setEquipment(e.target.value)}>
            <option value="">Neuvedeno</option>
            {EQUIPMENT.map((g) => (
              <option key={g}>{g}</option>
            ))}
          </select>
        </label>
        <label className="field grow">
          <span>Obtížnost</span>
          <select value={difficulty} onChange={(e) => setDifficulty(e.target.value)}>
            <option value="">Neuvedeno</option>
            {LEVELS.map((g) => (
              <option key={g}>{g}</option>
            ))}
          </select>
        </label>
        <label className="field grow">
          <span>Hodnocení (1–10)</span>
          <input type="number" min={1} max={10} value={rating} onChange={(e) => setRating(e.target.value)} />
        </label>
      </div>
      <label className="field">
        <span>Popis provedení</span>
        <textarea value={description} onChange={(e) => setDescription(e.target.value)} rows={3} maxLength={2000} />
      </label>
      <label className="field">
        <span>Zdroj (odkaz nebo název)</span>
        <input value={source} onChange={(e) => setSource(e.target.value)} maxLength={200} />
      </label>

      {errors.length > 0 && (
        <div className="error-box" role="alert">
          {errors.map((m) => (
            <div key={m}>{m}</div>
          ))}
        </div>
      )}

      <div className="row">
        <button type="button" className="btn btn-secondary" onClick={onCancel}>
          Zrušit
        </button>
        <button className="btn btn-primary" disabled={saving}>
          {saving ? 'Ukládám…' : 'Uložit cvik'}
        </button>
      </div>
    </form>
  )
}