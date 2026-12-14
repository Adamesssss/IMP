import { Navigate, Route, Routes } from 'react-router'
import Layout from './components/Layout'
import RequireAuth from './components/RequireAuth'
import AiTrainerPage from './pages/AiTrainerPage'
import ExercisesPage from './pages/ExercisesPage'
import LoginPage from './pages/LoginPage'
import ProfilePage from './pages/ProfilePage'
import WorkoutDetailPage from './pages/WorkoutDetailPage'
import WorkoutFormPage from './pages/WorkoutFormPage'
import WorkoutsPage from './pages/WorkoutsPage'

// Která adresa zobrazí kterou stránku.
export default function App() {
  return (
    <Routes>
      <Route path="/prihlaseni" element={<LoginPage key="login" mode="login" />} />
      <Route path="/registrace" element={<LoginPage key="register" mode="register" />} />

      <Route
        element={
          <RequireAuth>
            <Layout />
          </RequireAuth>
        }
      >
        <Route path="/treninky" element={<WorkoutsPage />} />
        {/* Stejný formulář slouží pro nový trénink i pro úpravu existujícího. */}
        <Route path="/treninky/novy" element={<WorkoutFormPage key="new" />} />
        <Route path="/treninky/:id/upravit" element={<WorkoutFormPage key="edit" />} />
        <Route path="/treninky/:id" element={<WorkoutDetailPage />} />
        <Route path="/cviky" element={<ExercisesPage />} />
        <Route path="/ai-trener" element={<AiTrainerPage />} />
        <Route path="/profil" element={<ProfilePage />} />
      </Route>

      <Route path="*" element={<Navigate to="/treninky" replace />} />
    </Routes>
  )
}