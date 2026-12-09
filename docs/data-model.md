## Сущность Ticket

Основной объект системы — заявка на обслуживание сети, компьютера, принтера или программного обеспечения.

| Поле | Тип | Назначение |
|---|---|---|
| `id` | int | Внутренний идентификатор |
| `number` | string | Номер заявки, формируется сервером |
| `title` | string | Краткая тема неисправности |
| `site_id` / `siteId` | int | ID корпуса или другого места обслуживания |
| `description` | string | Подробности неисправности |
| `status` | string | `New`, `InProgress`, `Closed` или `Cancelled` |
| `created_at` | timestamptz | Дата и время создания |
| `created_by_user_id` | int | Сотрудник, создавший заявку |
| `assigneeUserId` | int? | ID назначенного специалиста; изначально пустой |

Справочник `sites` хранит названия корпусов и мест обслуживания. Таблица `users` содержит `login`, `full_name`, роль (`sysadmin`, `student` или `teacher`) и `password_hash`, созданный ASP.NET Identity `PasswordHasher`. `tickets.site_id`, `created_by_user_id` и `assignee_user_id` ссылаются на эти справочники.

Заявка создаётся со статусом `New`, автор определяется по JWT. Student и teacher видят только созданные ими заявки. Sysadmin может назначать исполнителей, а статус менять только у назначенных ему заявок. API использует EF Core и PostgreSQL; миграции находятся в `backend/Migrations`.

## Сущность User

| Поле | Тип | Назначение |
|---|---|---|
| `id` | int | Идентификатор пользователя |
| `login` | string | Уникальный логин |
| `full_name` | string | Имя для интерфейса |
| `role` | string | `sysadmin`, `student` или `teacher` |
| `password_hash` | string | Хэш ASP.NET Identity `PasswordHasher`, не исходный пароль |
