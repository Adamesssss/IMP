// Typy dat, která posílá backend. odpovídají třídám v MyWorkout.Api/Dtos.

export interface User {
  id: number
  email: string
  displayName: string
  role: string
}

export interface AuthResponse {
  token: string
  expiresAt: string
  user: User
}

export interface Exercise {
  id: number
  name: string
  muscleGroup: string
  equipment: string | null
  difficulty: string | null
  description: string | null
  rating: number | null
  source: string | null
}

// Co posílá administrátor při přidání nebo úpravě cviku.
export interface ExerciseRequest {
  name: string
  muscleGroup: string
  equipment: string | null
  difficulty: string | null
  description: string | null
  rating: number | null
  source: string | null
}

export interface WorkoutListItem {
  id: number
  date: string
  name: string | null
  durationMin: number | null
  exerciseCount: number
  setCount: number
  volumeKg: number
}

export interface WorkoutSet {
  setNumber: number
  reps: number
  weightKg: number
}

export interface WorkoutExercise {
  exerciseId: number
  name: string
  muscleGroup: string
  equipment: string | null
  orderIndex: number
  sets: WorkoutSet[]
}

export interface WorkoutDetail {
  id: number
  date: string
  name: string | null
  note: string | null
  durationMin: number | null
  volumeKg: number
  exercises: WorkoutExercise[]
}

// Co se posílá při uložení tréninku (nový i úprava).
export interface CreateWorkoutRequest {
  date: string
  name: string | null
  note: string | null
  durationMin: number | null
  exercises: {
    exerciseId: number
    sets: { reps: number; weightKg: number }[]
  }[]
}

export interface Profile {
  email: string
  displayName: string
  heightCm: number | null
  weightKg: number | null
  level: string | null
  goal: string | null
}

export interface ChatMessage {
  id: number
  role: 'user' | 'assistant'
  content: string
  createdAt: string
}

export interface AiContext {
  goal: string | null
  level: string | null
  weightKg: number | null
  recentWorkoutCount: number
}

export interface ChatHistory {
  configured: boolean
  limit: number
  remaining: number
  context: AiContext
  messages: ChatMessage[]
}

export interface ChatReply {
  userMessage: ChatMessage
  reply: ChatMessage
  limit: number
  remaining: number
}