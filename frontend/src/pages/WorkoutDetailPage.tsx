import { useEffect, useState } from 'react'
import { Link, useLocation, useNavigate, useParams } from 'react-router'
import { ApiError, apiFetch } from '../api'
import ConfirmDialog from '../components/ConfirmDialog'
import { formatDate, formatKg } from '../format'
import type { WorkoutDetail } from '../types'

// Zobrazení jednoho uloženého tréninku s tlačítky Upravit a Smazat.
export default function WorkoutDetailPage() {
  const { id } = useParams()
  const location = useLocation()
  const navigate = useNavigate()
  const justSaved = (location.state as { justSaved?: boolean } | null)?.justSaved === true

  const [workout, setWorkout] = useState<WorkoutDetail | null>(null)
  const [error, setError] = useState('')
  const [askDelete, setAskDelete] = useState(false)
  const [deleting, setDeleting] = useState(false)

  useEffect(() => {
    apiFetch<WorkoutDetail>(`/api/workouts/${id}`)
      .then(setWorkout)
      .catch((err) => setError(err instanceof ApiError ? err.message : 'Trénink se nepodařilo načíst.'))
  }, [id])

  async function handleDelete() {
    setDeleting(true)
    try {
      // DELETE /api/workouts/5 – server vrátí 204 (bez těla) apiFetch pak vrátí null.
      await apiFetch<null>(`/api/workouts/${id}`, { method: 'DELETE' })
      navigate('/treninky', { state: { deleted: true } })
    } catch (err) {
      setError(err instanceof ApiError ? err.message : 'Trénink se nepodařilo smazat.')
      setAskDelete(false)
      setDeleting(false)
    }
  }

  return (
    <div className="narrow">
      <Link to="/treninky" className="back-link">
        ← Zpět na tréninky
      </Link>

      {justSaved && <div className="success-box">Trénink je uložený.</div>}
      {error && <div className="error-box">{error}</div>}
      {!workout && !error && <p className="muted">Načítám…</p>}

      {workout && (
        <>
          <div className="page-header">
            <div>
              <h1>{workout.name || 'Trénink'}</h1>
              <p className="muted">
                {formatDate(workout.date)}
                {workout.durationMin ? ` · ${workout.durationMin} min` : ''} · zvednuto celkem{' '}
                <span className="bold">{formatKg(workout.volumeKg)}</span>
              </p>
            </div>
            <div className="row">
              <Link to={`/treninky/${workout.id}/upravit`} className="btn btn-secondary">
                Upravit
              </Link>
              <button type="button" className="btn btn-danger" onClick={() => setAskDelete(true)}>
                Smazat
              </button>
            </div>
          </div>
          {workout.note && <div className="card">{workout.note}</div>}

          {workout.exercises.map((ex) => (
            <div className="card stack" key={ex.orderIndex}>
              <div>
                <h2>
                  {ex.orderIndex} · {ex.name}
                </h2>
                <div className="muted small">
                  {ex.muscleGroup}
                  {ex.equipment ? ` · ${ex.equipment}` : ''}
                </div>
              </div>
              <table className="sets-table">
                <thead>
                  <tr>
                    <th>Série</th>
                    <th>Váha</th>
                    <th>Opakování</th>
                  </tr>
                </thead>
                <tbody>
                  {ex.sets.map((s) => (
                    <tr key={s.setNumber}>
                      <td>{s.setNumber}</td>
                      <td>{formatKg(s.weightKg)}</td>
                      <td>{s.reps}×</td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          ))}

          {askDelete && (
            <ConfirmDialog
              title="Opravdu smazat trénink?"
              confirmLabel="Smazat trénink"
              busy={deleting}
              onConfirm={handleDelete}
              onCancel={() => setAskDelete(false)}
            >
              Trénink „{workout.name || 'Trénink'}“ z {formatDate(workout.date)} se smaže i se všemi cviky a sériemi. Tuto
              akci nejde vrátit.
            </ConfirmDialog>
          )}
        </>
      )}
    </div>
  )
}