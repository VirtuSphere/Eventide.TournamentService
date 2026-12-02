# Eventide.TournamentService
Сервис управления турнирами

## Локальный тест без PostgreSQL

В режиме `Development` API использует SQLite — встроенную файловую базу данных.
Отдельно устанавливать или запускать PostgreSQL не нужно. Запустите API из корня
репозитория:

```powershell
dotnet run --project .\TournamentService\TournamentService.WebHost
```

Запуск использует профиль `Development` из `launchSettings.json`; SQLite-файл
`tournamentservice-dev.db` создаётся автоматически и сохраняет данные между
перезапусками. Он исключён из Git. Чтобы начать тестирование с чистыми данными,
остановите API и удалите этот файл.

Чтобы проверить интерфейс, в другом терминале из корня репозитория выполните:

```powershell
Copy-Item .\frontend\.env.example .\frontend\.env.local
Push-Location .\frontend
npm ci
npm run dev
Pop-Location
```

Frontend по умолчанию обращается к API по адресу `http://localhost:30406/api`.
Если позднее потребуется PostgreSQL, задайте `Database:Provider` в `PostgreSQL`
и настройте строку подключения `ConnectionStrings:ApplicationDbContext`.

## Отдельный веб-клиент

Клиент находится в `frontend/` и запускается отдельно от .NET API. Для запросов браузер
обращается напрямую к API, поэтому API должен быть доступен с хоста, на котором открыт
браузер. `localhost` в `VITE_API_BASE_URL` означает компьютер пользователя фронтенда,
а не ноутбук с бэкендом.

### Запуск API для доступа по сети

На ноутбуке с бэкендом запустите API, привязав его к сетевому интерфейсу. В PowerShell
из корня репозитория:

```powershell
$env:ASPNETCORE_URLS = "http://0.0.0.0:30406"
$env:Cors__AllowedOrigins__0 = "http://АДРЕС-ФРОНТЕНД-ХОСТА:5173"
dotnet run --no-launch-profile --project .\TournamentService\TournamentService.WebHost
```

Укажите фактический origin фронтенда без завершающего `/` (схема, имя/IP и порт).
На компьютере с фронтендом настройте `frontend/.env.local`:

```dotenv
VITE_API_BASE_URL=http://АДРЕС-НОУТБУКА-С-БЭКЕНДОМ:30406/api
```

Затем из каталога `frontend/` выполните `npm install` и `npm run dev -- --host 0.0.0.0`.
По умолчанию клиент доступен на порту `5173`.

Оба компьютера должны иметь сетевой маршрут друг к другу, а брандмауэр ноутбука
должен разрешать входящие подключения к порту API. Если фронтенд опубликован по
HTTPS, API также должен быть доступен по HTTPS: браузеры блокируют запросы с HTTPS
страницы к HTTP API. В таком случае используйте HTTPS reverse proxy и укажите его URL.

API сейчас не использует аутентификацию. CORS ограничивает браузерные origin, но не
защищает API от прямых запросов; не публикуйте его в интернете без настройки
аутентификации и сетевой защиты.

## Развёртывание API в Render через Docker

В настройках Render укажите корень репозитория в **Root Directory** (оставьте поле
пустым) и `TournamentService/TournamentService.WebHost/Dockerfile` в **Dockerfile Path**.
Dockerfile запускает API на порту из переменной `PORT` и по умолчанию использует SQLite
в `/tmp/tournamentservice.db` для тестов. На бесплатном тарифе этот файл не является
постоянным хранилищем: данные могут пропасть при перезапуске или повторном развёртывании.

После публикации фронтенда задайте в Render переменную `Cors__AllowedOrigins__0` со
значением origin фронтенда, например `https://имя-фронтенда.onrender.com`.
Для постоянного хранения данных переключите `Database__Provider` на `PostgreSQL` и
задайте `ConnectionStrings__ApplicationDbContext` со строкой подключения к PostgreSQL.
