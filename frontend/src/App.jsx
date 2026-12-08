import { useState } from 'react'
import { API_URL, clearSession, loadSession, request, saveSession } from './api'
import './App.css'

export default function App() {
  const [session, setSession] = useState(() => loadSession())

  function onLoggedIn(data) {
    const user = { userId: data.userId, username: data.username, role: data.role }
    saveSession(data.accessToken, user)
    setSession({ token: data.accessToken, user })
  }

  function logout() {
    clearSession()
    setSession(null)
  }

  return (
    <div className="page">
      <h1>Shop API — клиент</h1>
      <p className="muted">
        Фронтенд на <code>{window.location.origin}</code> → API на <code>{API_URL}</code>
      </p>
      <CorsInfo />

      {session ? <Profile session={session} onLogout={logout} /> : <LoginForm onLoggedIn={onLoggedIn} />}
    </div>
  )
}

function LoginForm({ onLoggedIn }) {
  const [username, setUsername] = useState('')
  const [password, setPassword] = useState('')
  const [result, setResult] = useState(null)
  const [pending, setPending] = useState(false)

  async function submit(e) {
    e.preventDefault()
    setPending(true)
    const r = await request('POST', '/api/auth/login', { body: { username, password } })
    setPending(false)
    if (r.ok) onLoggedIn(r.data)
    else setResult(r)
  }

  return (
    <form onSubmit={submit} className="card">
      <h2>Вход</h2>
      <label>
        Логин
        <input value={username} onChange={(e) => setUsername(e.target.value)} autoComplete="username" required />
      </label>
      <label>
        Пароль
        <input
          type="password"
          value={password}
          onChange={(e) => setPassword(e.target.value)}
          autoComplete="current-password"
          required
        />
      </label>
      <button type="submit" disabled={pending}>
        {pending ? 'Вход…' : 'Войти'}
      </button>
      {result && <Response result={result} />}
    </form>
  )
}

function Profile({ session, onLogout }) {
  const [userId, setUserId] = useState(String(session.user.userId))
  const [result, setResult] = useState(null)
  const [pending, setPending] = useState(false)

  async function send() {
    setPending(true)
    setResult(await request('GET', `/api/users/${userId}`, { token: session.token }))
    setPending(false)
  }

  return (
    <div className="card">
      <div className="row">
        <h2>
          {session.user.username} <span className="role">{session.user.role}</span>
        </h2>
        <button className="ghost" onClick={onLogout}>
          Выйти
        </button>
      </div>

      <div className="row">
        <code>GET /api/users/</code>
        <input
          className="id-input"
          value={userId}
          onChange={(e) => setUserId(e.target.value.replace(/\D/g, ''))}
          aria-label="Id пользователя"
        />
        <button onClick={send} disabled={pending || !userId}>
          Отправить
        </button>
      </div>

      {result && <Response result={result} />}
    </div>
  )
}

const EMPTY_BODY_TEXT = {
  0: 'Запрос заблокирован браузером (CORS) или API не запущен',
  401: 'Unauthorized — нужен вход',
  403: 'Forbidden — нет прав на этот ресурс',
  404: 'Not Found — пользователь не найден',
}

function Response({ result }) {
  const body = result.data ?? { error: EMPTY_BODY_TEXT[result.status] ?? `Ответ ${result.status} без тела` }
  const kind = result.status === 0 ? 'blocked' : result.ok ? 'ok' : 'denied'
  return (
    <div className="response">
      <span className={`badge ${kind}`}>{result.status === 0 ? 'BLOCKED' : result.status}</span>
      <pre>{JSON.stringify(body, null, 2)}</pre>
    </div>
  )
}

function CorsInfo() {
  if (window.location.origin === 'http://localhost:5173') {
    return (
      <p className="muted small">
        Отказ CORS: <a href="http://localhost:5174">http://localhost:5174</a>
      </p>
    )
  }
  return (
    <p className="muted small">
      Эта страница открыта с <code>{window.location.origin}</code>, а API разрешает только{' '}
      <code>http://localhost:5173</code> — браузер заблокирует ответы по CORS.
    </p>
  )
}
