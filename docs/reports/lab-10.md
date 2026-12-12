# ЛР10. EF Core и PostgreSQL

В «Лифт-Сервисе» ASP.NET Core читает и сохраняет заявки через `AppDbContext` и провайдер Npgsql. Порядок запуска и настройка подключения описаны в [README](../../README.md#лр10-ef-core-и-postgresql).

## Модель и миграция

| Сущность C# | Таблица PostgreSQL | Примеры полей |
|---|---|---|
| `Building` | `buildings` | `Id` → `id`, `Name` → `name` |
| `Lift` | `lifts` | `BuildingId` → `building_id` |
| `User` | `users` | `FullName` → `full_name`, `BuildingId` → `building_id` |
| `LiftRequest` | `lift_requests` | `LiftId` → `lift_id`, `CreatedAt` → `created_at`, `CreatedByUserId` → `created_by_user_id`, `AssigneeUserId` → `assignee_user_id` |

[Миграция `InitialCreate`](../../backend/Migrations) создаёт таблицы со связями и ограничениями из [схемы ЛР9](../../db/schema.sql). Уникальность номера обеспечивается уникальным индексом. Для примеров из ЛР8 миграция добавляет два лифта и пять пользователей с заданными ID. Сами заявки появляются после вызова API.

При создании PostgreSQL выдаёт ID, а сервер формирует номер по шаблону `ЛФТ-год-ID`. Вставка и обновление номера выполняются в одной транзакции. При совпадении номера API возвращает `409 Conflict` и откатывает вставку. При одновременных изменениях EF Core сверяет прочитанные значения статуса и исполнителя с текущими значениями в базе.

## Фильтрация в LINQ и SQL

Для запроса `GET /api/lift-requests?status=New` условие LINQ имеет вид:

```csharp
query.Where(ticket => ticket.Status == LiftRequestStatus.New);
```

Это тот же фильтр по статусу, что в [первом запросе ЛР9](../../db/queries.sql):

```sql
SELECT id, number, title, status
FROM lift_requests
WHERE status = 'New';
```

API также читает названия лифта и корпуса и сортирует выдачу по ID согласно прежнему контракту.

## Проверка на PostgreSQL

`dotnet ef database update` применил миграцию `20261207101741_InitialCreate` на PostgreSQL 18.7. В `__EFMigrationsHistory` появилась запись о миграции. Сверка через системный каталог PostgreSQL показала, что у четырёх таблиц совпадают столбцы, первичные и внешние ключи и ограничения `CHECK` со схемой ЛР9.

| Действие | Результат |
|---|---|
| POST с темой «Не открываются двери лифта» | `201 Created`, ID `2`, номер `ЛФТ-2026-0002`, статус `New` |
| PATCH исполнителя и затем статуса | Оба ответа `200 OK`, исполнитель `8`, статус `InProgress` |
| GET после остановки и повторного запуска API | `200 OK`, тот же ID `2`, номер, тема, статус и исполнитель |
| GET по отсутствующему ID | `404 Not Found` |
| POST с отсутствующим лифтом | `400 Bad Request` |
| Переход в работу от другого лифтёра | `409 Conflict` |
| POST при занятом номере | `409 Conflict`, частичная запись отсутствует |

После перезапуска строка проверена напрямую в PostgreSQL:

```sql
SELECT id, number, title, status, assignee_user_id
FROM lift_requests
WHERE id = 2;
```

```text
2 | ЛФТ-2026-0002 | Не открываются двери лифта | InProgress | 8
```

Все 11 запросов из [коллекции ЛР8](../api-collection/lift-requests.postman_collection.json) вернули ожидаемые коды. Дополнительная проверка с 12 параллельными POST подтвердила, что у каждой заявки свой ID и номер.

## Пример подключения для повторного запуска

Добавлен [appsettings.Development.json.example](../../backend/appsettings.Development.json.example) с ключом `ConnectionStrings:Default`. Пример задаёт базу `lift_service_lab10`, пользователя `postgres`, порт `5432` и поле `Password={PUT_YOUR_PASSWORD_HERE}`. Для своего стенда реквизиты вводятся через `dotnet user-secrets set` по [инструкции README](../../README.md#лр10-ef-core-и-postgresql).

Файл `.example` служит образцом структуры JSON. Настройку для работающего API читает стандартный провайдер `user-secrets` в Development. [Замечание преподавателя №4](https://github.com/jarmenyu/ris-web-2026/issues/4)

При повторной проверке строка из примера была заполнена реквизитами отдельной тестовой PostgreSQL и сохранена в изолированном хранилище `user-secrets`. Переменная `ConnectionStrings__Default` в процессе отсутствовала. Команда обновления базы применила три актуальные миграции. Запущенный API принял вход вахтёра и вернул `200` с пустым списком заявок из новой базы. После проверки временная запись секрета удалена. В отслеживаемых `appsettings*.json` значения пароля и JWT-ключа отсутствуют.
