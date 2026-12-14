import { useEffect, useState, type FormEvent } from 'react'
import { Link, useNavigate, useParams } from 'react-router'
import { ApiError, apiFetch } from '../api'
import { formatKg, todayIso } from '../format'
import type { CreateWorkoutRequest, Exercise, WorkoutDetail } from '../types'

// Série a cviky ve formuláři se drží jako text (tak jak je uživatel napsal).
// Na čísla se převedou až při uložení.
interface SetForm {
  reps: string
  weightKg: string
}

interface ExerciseForm {
  exercise: Exercise
  sets: SetForm[]
}

// Formulář pro nový trénink (/treninky/novy) i pro úpravu existujícího (/treninky/5/upravit).
export default function WorkoutFormPage() {
  const navigate = useNavigate()
  // V režimu úprav je v adrese id tréninku, u nového tréninku id chybí.
  const { id } = useParams()
  const isEdit = id !== undefined

  const [allExercises, setAllExercises] = useState<Exercise[]>([])
  const [date, setDate] = useState(todayIso())
  const [name, setName] = useState('')
  const [durationMin, setDurationMin] = useState('')
  const [note, setNote] = useState('')
  const [items, setItems] = useState<ExerciseForm[]>([])
  const [pickedId, setPickedId] = useState('')
  const [errors, setErrors] = useState<string[]>([])
  const [showFieldErrors, setShowFieldErrors] = useState(false)
  const [saving, setSaving] = useState(false)
  // U úpravy se nejdřív načte uložený trénink, do té doby se formulář neukazuje.
  const [loaded, setLoaded] = useState(!isEdit)

  // Po otevření stránky se načte databáze cviků pro výběr.
  // V režimu úprav k tomu i uložený trénink a je jím předvyplněný formulář.
  useEffect(() => {
    async function load() {
      try {
        const exercises = await apiFetch<Exercise[]>('/api/exercises')
        setAllExercises(exercises)
        if (!isEdit) return

        const workout = await apiFetch<WorkoutDetail>(`/api/workouts/${id}`)
        setDate(workout.date)
        setName(workout.name ?? '')
        setDurationMin(workout.durationMin ? String(workout.durationMin) : '')
        setNote(workout.note ?? '')
        setItems(
          workout.exercises.map((ex) => ({
            // Celý cvik (název, skupina…) najdu v načtené databázi cviků.
            exercise: exercises.find((e) => e.id === ex.exerciseId)!,
            sets: ex.sets.map((s) => ({ reps: String(s.reps), weightKg: String(s.weightKg) })),
          })),
        )
        setLoaded(true)
      } catch (err) {
        setErrors(err instanceof ApiError ? err.messages : ['Nepodařilo se načíst data.'])
      }
    }
    load()
  }, [id, isEdit])

  // ---------- Úpravy formuláře ----------

  function addExercise() {
    const exercise = allExercises.find((e) => e.id === Number(pickedId))
    if (!exercise) return
    setItems([...items, { exercise, sets: [{ reps: '', weightKg: '' }] }])
    setPickedId('')
  }

  function removeExercise(index: number) {
    setItems(items.filter((_, i) => i !== index))
  }

  function addSet(exerciseIndex: number) {
    setItems(
      items.map((item, i) => {
        if (i !== exerciseIndex) return item
        // Nová série převezme hodnoty z poslední série (většinou se cvičí stejně).
        const last = item.sets[item.sets.length - 1] ?? { reps: '', weightKg: '' }
        return { ...item, sets: [...item.sets, { ...last }] }
      }),
    )
  }

  function removeSet(exerciseIndex: number, setIndex: number) {
    setItems(
      items.map((item, i) =>
        i === exerciseIndex ? { ...item, sets: item.sets.filter((_, j) => j !== setIndex) } : item,
      ),
    )
  }

  function changeSet(exerciseIndex: number, setIndex: number, field: keyof SetForm, value: string) {
    setItems(
      items.map((item, i) =>
        i === exerciseIndex
          ? { ...item, sets: item.sets.map((s, j) => (j === setIndex ? { ...s, [field]: value } : s)) }
          : item,
      ),
    )
  }

  // ---------- Kontrola hodnot ----------

  function repsError(value: string): string | null {
    if (value.trim() === '') return 'Zadej opakování'
    const n = Number(value)
    if (!Number.isInteger(n) || n <= 0) return 'Musí být větší než 0'
    if (n > 1000) return 'Nejvýš 1000'
    return null
  }

  function weightError(value: string): string | null {
    if (value.trim() === '') return 'Zadej váhu (0 = vlastní váha)'
    const n = Number(value.replace(',', '.'))
    if (Number.isNaN(n) || n < 0) return 'Nesmí být záporná'
    if (n > 1000) return 'Nejvýš 1000 kg'
    return null
  }

  function validate(): string[] {
    const list: string[] = []
    if (!date) list.push('Zadej datum tréninku.')
    if (durationMin.trim() !== '') {
      const d = Number(durationMin)
      if (!Number.isInteger(d) || d < 1 || d > 600) list.push('Délka musí být 1 až 600 minut.')
    }
    if (items.length === 0) list.push('Přidej aspoň jeden cvik.')
    for (const item of items) {
      if (item.sets.length === 0) list.push(`${item.exercise.name}: přidej aspoň jednu sérii.`)
      if (item.sets.some((s) => repsError(s.reps) || weightError(s.weightKg)))
        list.push(`${item.exercise.name}: oprav červeně označené hodnoty.`)
    }
    return list
  }

  // Objem = součet (opakování × váha) přes všechny vyplněné série.
  const volume = items
    .flatMap((item) => item.sets)
    .reduce((sum, s) => {
      const reps = Number(s.reps)
      const weight = Number(s.weightKg.replace(',', '.'))
      return repsError(s.reps) || weightError(s.weightKg) ? sum : sum + reps * weight
    }, 0)
  const setCount = items.reduce((sum, item) => sum + item.sets.length, 0)

  // ---------- Uložení ----------

  async function handleSubmit(e: FormEvent) {
    e.preventDefault()
    setShowFieldErrors(true)
    const list = validate()
    setErrors(list)
    if (list.length > 0) return

    const body: CreateWorkoutRequest = {
      date,
      name: name.trim() || null,
      note: note.trim() || null,
      durationMin: durationMin.trim() ? Number(durationMin) : null,
      exercises: items.map((item) => ({
        exerciseId: item.exercise.id,
        sets: item.sets.map((s) => ({ reps: Number(s.reps), weightKg: Number(s.weightKg.replace(',', '.')) })),
      })),
    }

    setSaving(true)
    try {
      // Nový trénink: POST /api/workouts, úprava: PUT /api/workouts/5. Tělo požadavku je stejné.
      const saved = isEdit
        ? await apiFetch<WorkoutDetail>(`/api/workouts/${id}`, { method: 'PUT', body })
        : await apiFetch<WorkoutDetail>('/api/workouts', { method: 'POST', body })
      navigate(`/treninky/${saved.id}`, { state: { justSaved: true } })
    } catch (err) {
      setErrors(err instanceof ApiError ? err.messages : ['Trénink se nepodařilo uložit.'])
    } finally {
      setSaving(false)
    }
  }

  // Cviky seskupené podle svalové skupiny pro rozbalovací seznam.
  const groups = [...new Set(allExercises.map((e) => e.muscleGroup))]
  // Kam vede „Zpět“ a „Zrušit“: u úpravy zpět na detail, u nového na seznam.
  const backTo = isEdit ? `/treninky/${id}` : '/treninky'

  // Úprava: dokud se trénink nenačte, ukáže jen stav načítání (nebo chybu).
  if (!loaded) {
    return (
      <div className="narrow">
        <Link to={backTo} className="back-link">
          ← Zpět
        </Link>
        {errors.length > 0 ? <div className="error-box">{errors[0]}</div> : <p className="muted">Načítám…</p>}
      </div>
    )
  }

  return (
    <form className="narrow" onSubmit={handleSubmit} noValidate>
      <Link to={backTo} className="back-link">
        {isEdit ? '← Zpět na detail tréninku' : '← Zpět na tréninky'}
      </Link>
      <h1>{isEdit ? 'Upravit trénink' : 'Nový trénink'}</h1>

      <div className="card stack">
        <div className="row wrap">
          <label className="field grow">
            <span>Datum</span>
            <input type="date" value={date} onChange={(e) => setDate(e.target.value)} />
          </label>
          <label className="field grow-2">
            <span>Název</span>
            <input value={name} onChange={(e) => setName(e.target.value)} placeholder="např. Push den" maxLength={100} />
          </label>
          <label className="field grow">
            <span>Délka (min)</span>
            <input
              type="number"
              min={1}
              max={600}
              value={durationMin}
              onChange={(e) => setDurationMin(e.target.value)}
            />
          </label>
        </div>
        <label className="field">
          <span>Poznámka</span>
          <textarea
            value={note}
            onChange={(e) => setNote(e.target.value)}
            placeholder="Jak ses cítil, co příště zlepšit…"
            maxLength={1000}
            rows={2}
          />
        </label>
      </div>

      {items.map((item, i) => (
        <div className="card stack" key={i}>
          <div className="row space-between">
            <div>
              <h2>
                {i + 1} · {item.exercise.name}
              </h2>
              <div className="muted small">
                {item.exercise.muscleGroup}
                {item.exercise.equipment ? ` · ${item.exercise.equipment}` : ''}
              </div>
            </div>
            <button type="button" className="btn btn-danger" onClick={() => removeExercise(i)}>
              Odebrat cvik
            </button>
          </div>

          <div className="set-row set-head muted small">
            <span>Série</span>
            <span>Váha (kg)</span>
            <span>Opakování</span>
            <span />
          </div>
          {item.sets.map((s, j) => {
            const wErr = showFieldErrors ? weightError(s.weightKg) : null
            const rErr = showFieldErrors ? repsError(s.reps) : null
            return (
              <div className="set-row" key={j}>
                <span className="bold">{j + 1}</span>
                <label className="field">
                  <input
                    type="number"
                    step="0.5"
                    min={0}
                    aria-label={`Váha, série ${j + 1}`}
                    className={wErr ? 'invalid' : ''}
                    value={s.weightKg}
                    onChange={(e) => changeSet(i, j, 'weightKg', e.target.value)}
                  />
                  {wErr && <small className="error-text">{wErr}</small>}
                </label>
                <label className="field">
                  <input
                    type="number"
                    step="1"
                    min={1}
                    aria-label={`Opakování, série ${j + 1}`}
                    className={rErr ? 'invalid' : ''}
                    value={s.reps}
                    onChange={(e) => changeSet(i, j, 'reps', e.target.value)}
                  />
                  {rErr && <small className="error-text">{rErr}</small>}
                </label>
                <button
                  type="button"
                  className="icon-btn"
                  aria-label={`Smazat sérii ${j + 1}`}
                  onClick={() => removeSet(i, j)}
                >
                  ×
                </button>
              </div>
            )
          })}
          <button type="button" className="link-btn" onClick={() => addSet(i)}>
            + Přidat sérii
          </button>
        </div>
      ))}

      <div className="card row wrap add-exercise">
        <label className="field grow">
          <span>Přidat cvik z databáze</span>
          <select value={pickedId} onChange={(e) => setPickedId(e.target.value)}>
            <option value="">Vyber cvik…</option>
            {groups.map((g) => (
              <optgroup key={g} label={g}>
                {allExercises
                  .filter((e) => e.muscleGroup === g)
                  .map((e) => (
                    <option key={e.id} value={e.id}>
                      {e.name}
                    </option>
                  ))}
              </optgroup>
            ))}
          </select>
        </label>
        <button type="button" className="btn btn-secondary" onClick={addExercise} disabled={!pickedId}>
          + Přidat cvik
        </button>
      </div>

      {errors.length > 0 && (
        <div className="error-box" role="alert">
          {errors.map((m) => (
            <div key={m}>{m}</div>
          ))}
        </div>
      )}

      <div className="footer-bar">
        <div>
          Zvednuto celkem: <span className="bold">{formatKg(volume)}</span> · {setCount}{' '}
          {setCount >= 1 && setCount <= 4 ? 'série' : 'sérií'}
        </div>
        <div className="row">
          <Link to={backTo} className="btn btn-secondary">
            Zrušit
          </Link>
          <button className="btn btn-primary" disabled={saving}>
            {saving ? 'Ukládám…' : isEdit ? 'Uložit změny' : 'Uložit trénink'}
          </button>
        </div>
      </div>
    </form>
  )
}