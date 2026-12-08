# Shop API — клиент (React + Vite)

Отдельный фронтенд для проверки JWT, авторизации и CORS API из папки `WebApplication4`.
Работает на своём origin `http://localhost:5173` и ходит в API на `https://localhost:7218`
(адрес — в `.env`, переменная `VITE_API_URL`).

## Запуск

1. Запустить API (профиль **https**) из Visual Studio.
2. Из корня решения (первый раз — `npm install`):

   ```bash
   npm run dev
   ```

3. Открыть http://localhost:5173

## Тестовые учётные записи

| Логин | Пароль | Роль |
|---|---|---|
| `test_user1` | `TestUser123` | User |
| `test_admin1` | `TestAdmin123` | Admin |

## Что показывает экран

1. **Вход** — логин и пароль отправляются на `POST /api/auth/login`, полученный JWT
   сохраняется в localStorage. Неверный пароль — `401`, больше 5 попыток в минуту — `429`.
2. **Запрос к защищённому эндпоинту** — `GET /api/users/{id}` с заголовком
   `Authorization: Bearer <токен>`, ответ выводится как JSON:
   - свой Id — `200` и профиль;
   - чужой Id под User — `403` (resource-based политика), под Admin — `200`.

## Как показать отказ CORS

```bash
npm run dev:cors-fail
```

Тот же фронтенд откроется на `http://localhost:5174` — этого origin нет в
`Cors:AllowedOrigins`. Вход получит статус **BLOCKED**, а в консоли браузера (F12) —
«blocked by CORS policy».
