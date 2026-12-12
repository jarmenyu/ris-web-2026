# Лифт-Сервис — учёт заявок на неисправность лифтов КГЭУ

- **Студент:** Тухватуллин Арслан Русланович
- **Группа:** ТРИС-1-23
- **Курс:** Б1.В.ДЭ.01.02.02 · КГЭУ · 2026/2027
- **Стек:** Vue 3 + ASP.NET Core + PostgreSQL
- **Статус темы:** ждём утверждения

Для ЛР13 разверните стенд по инструкции ниже. Материалы предзащиты: [сценарий на семь минут](docs/predefense-check.md), [пояснительная записка](docs/kursovaya-zapiska.md) и [отчёт ЛР13](docs/reports/lab-13.md).

## ЛР12. Запуск с нуля

Вахтёр сообщает о неисправности лифта, мастер назначает исполнителя, лифтёр берёт заявку в ремонт. Все трое работают с одной записью в PostgreSQL.

Для локального стенда нужны Node.js 24.12 или новее, .NET SDK 10 и запущенный PostgreSQL 18 с утилитами `createdb` и `psql` в PATH. Версии библиотек зафиксированы в `frontend/package-lock.json` и `backend/backend.csproj`. Дальше команды для PowerShell. Каждый терминал откройте в корне репозитория.

### 1. База и API

Один раз создайте пустую базу. При другом имени пользователя замените `postgres` и в команде, и в строке подключения.

```powershell
createdb -h localhost -p 5432 -U postgres -E UTF8 lift_service_lab12
cd backend
dotnet restore
dotnet tool install --global dotnet-ef --version 10.0.15
```

Если инструмент уже установлен, проверьте `dotnet ef --version`. Для перехода на указанную версию используйте `dotnet tool update --global dotnet-ef --version 10.0.15`.

В том же терминале введите полную строку подключения вида `Host=localhost;Port=5432;Database=lift_service_lab12;Username=postgres;Password=ВАШ_ПАРОЛЬ`. Настройка действует до закрытия терминала. [Пример конфигурации Development](backend/appsettings.Development.json.example) показывает структуру настройки. Для этого раздела подставьте имя базы `lift_service_lab12`.

```powershell
$dbConnection = Read-Host 'Строка подключения PostgreSQL' -AsSecureString
$env:ConnectionStrings__Default = [System.Net.NetworkCredential]::new('', $dbConnection).Password
Remove-Variable dbConnection
dotnet ef database update -- --environment Development
dotnet run -- --init-lab-accounts
dotnet run
```

Миграции создают таблицы, корпуса, лифты и пользователей. SQL-скрипты ЛР9 относятся к отдельной базе. Сохраните локально пароли, выданные командой `--init-lab-accounts`: при повторном запуске она пропустит настроенные записи. С существующей базой ЛР11 укажите её имя и примените миграции. Ранее выданные пароли продолжат работать.

Проверка API: [health](http://localhost:5000/health) возвращает `ok`. В среде Development доступен [Swagger](http://localhost:5000/swagger).

### 2. Vue

Во втором терминале создайте локальную настройку и запустите клиент.

```powershell
cd frontend
if (!(Test-Path .env)) { Copy-Item .env.example .env }
npm.cmd ci
npm.cmd run dev
```

Если `.env` остался от предыдущей работы, сверьте две строки с [.env.example](frontend/.env.example) перед запуском: `VITE_USE_MOCK=false` и `VITE_API_BASE_URL=http://localhost:5000`. После изменения перезапустите Vite.

Откройте [http://localhost:5173](http://localhost:5173). Запросы из браузера идут прямо на порт 5000. API разрешает этому origin читать ответы с сессионной cookie. Используйте `localhost` в обоих адресах.

### 3. Проверка одной заявки

| Учебный логин | Действие |
|---|---|
| `watchman-d` | Войдите, откройте «Создать заявку» и выберите лифт №2 корпуса Д. Запишите ID и номер новой строки. |
| `master` | После смены пользователя найдите эту строку и выберите Алексея Иванова в списке исполнителей. Статус останется «Поступила». |
| `mechanic` | Войдите как Алексей Иванов и нажмите «Взять в работу». У той же заявки появится статус «В ремонте». |

Ещё две учётные записи для сравнения прав — `watchman-a` (корпус А) и `mechanic-2` (Дмитрий Смирнов). Для смены пользователя нажмите «Выйти». Как сверить ответ Network, выполнить SELECT и проверить тот же ID после рестарта, описано в [таблице приёмки](docs/acceptance-check.md). Результат прогона и ограничения доступны в [отчёте ЛР12](docs/reports/lab-12.md) и [списке известных дефектов](docs/known-defects.md).

## Документы

- [Заявка на тему](docs/project-proposal.md)
- [ЛР1. Техническое задание](docs/lab-01-requirements.md)
- [ЛР2. Архитектура](docs/architecture.md)
- [ЛР2. Модель данных](docs/data-model.md)
- [ЛР2. Контракт API](docs/api-contract.md)
- [ЛР2. Матрица требований](docs/requirements-matrix.md)

## ЛР3. Запуск клиента

Нужен Node.js LTS версии 24.12 или новее. Выполните в корне репозитория.

```bash
cd frontend
npm install
npm run dev
```

Откройте адрес из терминала. По умолчанию Vite использует `http://localhost:5173`. Если PowerShell блокирует запуск `npm.ps1`, используйте `npm.cmd install` и `npm.cmd run dev`. Для остановки сервера нажмите Ctrl+C.

В шапке можно открыть список, форму создания и экран входа. Список заполнен тестовыми заявками. В ЛР3 отправка форм показывает сообщение о режиме демонстрации. Сохранение заявок и вход в систему появятся в следующих работах.

Поля `title`, `liftId` и `description` соответствуют критерию 1 ЛР1 и контракту создания заявки.

### Проверка разметки

- [x] Рабочая область находится в `main`.
- [x] Создание заявки и вход используют `form`.
- [x] У каждого поля есть связанный `label`.
- [x] Заявки показаны в таблице. Каждая строка имеет ключ `item.id`.
- [x] При открытии формы фокус переходит на первое поле.
- [x] Подписи полей и статусы видны на экране.

## ЛР4. Компоненты и маршруты Vue

Клиент запускается теми же командами. Адреса можно вводить напрямую или открывать через меню.

| Путь | Экран |
|------|-------|
| `/` | Список тестовых заявок |
| `/new` | Форма создания заявки |
| `/login` | Вход |

Шапка остаётся видимой при смене маршрута. Страница списка читает общий массив из `frontend/src/ticketsStore.js` и передаёт его таблице через prop `items`.

- [ЛР4. Отчёт и проверка маршрутов](docs/reports/lab-04.md)

## ЛР5. Форма и список в памяти

Откройте «Создать заявку» и заполните тему, ID лифта и описание. Успешная отправка возвращает к списку с новой строкой «Поступила». Ошибки видны рядом с соответствующими полями. После обновления страницы остаются две исходные тестовые заявки.

- [ЛР5. Отчёт и проверка формы](docs/reports/lab-05.md)

## ЛР6. Клиент API

В версии ЛР6 (коммит `01f1ff8`) клиент поддерживал учебный mock и HTTP-режим. В ЛР11 запросы шли через прокси Vite. В ЛР12 браузер обращается к API напрямую по адресу из `VITE_API_BASE_URL`.

- [ЛР6. Отчёт и проверка ответов API](docs/reports/lab-06.md)

## ЛР7. Запуск ASP.NET Core Web API

Для текущей версии сначала настройте PostgreSQL по [инструкции ЛР10](#лр10-ef-core-и-postgresql).

Установите [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0). Из корня репозитория выполните

```bash
cd backend
dotnet restore
dotnet run
```

Сервер запускается на [http://localhost:5000](http://localhost:5000) в среде Development.

- [Swagger](http://localhost:5000/swagger) показывает доступные маршруты и позволяет вызывать их из браузера.
- [GET /health](http://localhost:5000/health) возвращает `200 OK` и текст `ok`. Это проверка доступности процесса (liveness).
- [GET /info](http://localhost:5000/info) возвращает имя приложения, среду и номер лабораторной.

Данные заявок пока в памяти учебного mock во Vue и исчезают при обновлении страницы. Серверное создание заявок появится в ЛР8. Первое серверное хранилище будет в памяти процесса, поэтому перезапуск backend будет очищать его данные.

- [ЛР7. Отчёт и проверка каркаса API](docs/reports/lab-07.md)

## ЛР8. REST API заявок

Запустите backend по инструкции ЛР7. Базовый адрес — `http://localhost:5000`, список маршрутов доступен в [Swagger](http://localhost:5000/swagger).

- `GET /api/lift-requests` возвращает список. Можно добавить `?status=New`.
- `GET /api/lift-requests/{id}` возвращает одну заявку.
- `POST /api/lift-requests` принимает `title`, `liftId` и `description`. Номер, ID и статус `New` задаёт сервер.
- `PATCH /api/lift-requests/{id}/assignee` принимает `assigneeUserId`.
- `PATCH /api/lift-requests/{id}/status` принимает `status`. В ЛР8 для демонстрации использовался заголовок `X-User-Id`. С ЛР11 сервер определяет исполнителя по сеансу входа.

Для примеров есть лифты с ID `1` и `2`, лифтёры с ID `7` и `8`. В версии ЛР8 заявки хранились в памяти процесса. В текущей версии они записываются в PostgreSQL.

Для воспроизведения ЛР8 на коммите `4b77f9c` импортируйте в Postman [коллекцию ЛР8](docs/api-collection/lift-requests.postman_collection.json). Базовый адрес задан переменной `baseUrl`. Запрос создания записывает ID ответа в `liftRequestId` для следующих шагов.

- [ЛР8. Отчёт и проверка REST API](docs/reports/lab-08.md)

## ЛР9. PostgreSQL и SQL

Установите и запустите PostgreSQL. В PowerShell из корня репозитория выполните команды ниже. Утилиты `createdb` и `psql` находятся в папке `bin` PostgreSQL. Если они не доступны через `PATH`, укажите полные пути. Замените `postgres` на своё имя пользователя при необходимости. При запросе пароля введите его в терминале.

```powershell
createdb -h localhost -U postgres -E UTF8 lift_service_lab09
$env:PGCLIENTENCODING = 'UTF8'
psql -h localhost -U postgres -d lift_service_lab09 -v ON_ERROR_STOP=1 -f db/schema.sql
psql -h localhost -U postgres -d lift_service_lab09 -v ON_ERROR_STOP=1 -f db/seed.sql
psql -h localhost -U postgres -d lift_service_lab09 -v ON_ERROR_STOP=1 -f db/queries.sql
```

Для повторной проверки создайте ещё одну пустую учебную базу и подставьте её имя во все команды. Так можно повторить инициализацию и сохранить результаты первого запуска. Для повторного просмотра данных в уже заполненной базе достаточно запустить `queries.sql`.

Через pgAdmin создайте пустую учебную базу с кодировкой UTF-8. Откройте её в Query Tool и последовательно выполните `db/schema.sql`, `db/seed.sql` и `db/queries.sql`.

PostgreSQL хранит учебные данные на диске. Подключение ASP.NET Core к базе входит в ЛР10.

- [ЛР9. Отчёт и результаты SQL-запросов](docs/reports/lab-09.md)

## ЛР10. EF Core и PostgreSQL

Запустите PostgreSQL и создайте отдельную пустую базу `lift_service_lab10`. Это можно сделать в pgAdmin или командой `createdb -h localhost -U postgres -E UTF8 lift_service_lab10`. База `lift_service_lab09` с результатами SQL-практики используется отдельно.

Откройте [backend/appsettings.Development.json.example](backend/appsettings.Development.json.example). В `ConnectionStrings:Default` приведены адрес, порт, имя базы, пользователь и заглушка `Password={PUT_YOUR_PASSWORD_HERE}`. Подставьте свои реквизиты при вводе строки в следующей команде. Сохранённое значение `user-secrets` ASP.NET Core прочитает в среде Development при миграциях и запуске API.

В PowerShell из корня репозитория выполните:

```powershell
cd backend
dotnet tool install --global dotnet-ef --version 10.0.15
dotnet restore
$dbConnection = Read-Host 'Введите строку подключения PostgreSQL целиком' -AsSecureString
dotnet user-secrets set 'ConnectionStrings:Default' ([System.Net.NetworkCredential]::new('', $dbConnection).Password)
Remove-Variable dbConnection
dotnet ef database update -- --environment Development
dotnet run
```

Для строки подключения используйте формат `Host=localhost;Port=5432;Database=lift_service_lab10;Username=postgres;Password=ВАШ_ПАРОЛЬ` со своими реквизитами. `user-secrets` хранит строку вне репозитория. Вместо него можно задать переменную окружения `ConnectionStrings__Default`. Если `dotnet-ef` уже установлен, проверьте его версию через `dotnet ef --version` и при необходимости выполните `dotnet tool update --global dotnet-ef --version 10.0.15`.

Миграция `InitialCreate` создаёт таблицы и заполняет справочники. В новой базе список заявок пуст. Для этой базы достаточно `database update`.

В версии ЛР10 рестарт проверялся созданием заявки через `POST /api/lift-requests` и повторным чтением через `GET /api/lift-requests/{id}`. С ЛР11 для повторения проверки сначала войдите как вахтёр в [Swagger](http://localhost:5000/swagger) через `POST /api/auth/login`.

- [ЛР10. Отчёт и результаты проверки](docs/reports/lab-10.md)

## ЛР11. Вход и права

Для первого запуска настройте подключение к PostgreSQL по разделу ЛР10. С существующей базой ЛР10 продолжайте с той же строкой подключения. Из корня репозитория выполните в PowerShell

```powershell
cd backend
dotnet ef database update -- --environment Development
dotnet run -- --init-lab-accounts
dotnet run
```

Команда настройки выдаёт отдельный случайный пароль каждому учебному логину. Сохраните выданные пары при первом запуске. Повторный запуск пропускает уже настроенные записи. В PostgreSQL хранится хэш ASP.NET Core Identity с индивидуальной солью.

Во втором терминале из корня репозитория запустите клиент

```powershell
cd frontend
npm.cmd ci
npm.cmd run dev
```

В версии ЛР11 запросы к `/api` проходили через прокси Vite. Сервер выдаёт HttpOnly-cookie со сроком сеанса один час. Кнопка «Выйти» удаляет cookie из браузера. Для текущей версии используйте инструкцию ЛР12 в начале README.

Ключи для защиты cookie ASP.NET Core хранит в профиле пользователя. При запуске с отдельным профилем для тестов каталог можно задать переменной `DataProtection__KeyDirectory` вне репозитория.

1. Войдите как `watchman-d` и создайте заявку на лифт корпуса Д.
2. Выйдите, войдите как `master` и назначьте Алексея Иванова.
3. Войдите как `mechanic`, возьмите заявку в работу и завершите ремонт. Для проверки границ доступа есть второй лифтёр `mechanic-2` и вахтёр другого корпуса `watchman-a`.

[Матрица ролей](docs/role-matrix.md) · [Отчёт и снимок экрана](docs/reports/lab-11.md)
