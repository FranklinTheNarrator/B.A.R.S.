# B.A.R.S.

* Группа: ТРИС-3-23
* ФИО: Гильфанов Искандер Ленарович
* Тема проекта: Система заявок университетской ИТ-службы
* Стек: Vue 3 + ASP.NET Core + PostgreSQL
* Статус темы: в работе

## Отчет по работе
Скрины и текствые отчеты расположены по пути /docs/reports/

## Вход и роли (ЛР11)

Для входа используется JWT Bearer. Токен хранится только в памяти вкладки; после обновления страницы войдите снова.

| Учётная запись | Роль | Учебный пароль |
|---|---|---|
| `sysadmin.one` | sysadmin | `SysadminLab11!` |
| `sysadmin.two` | sysadmin | `SysadminLab11!` |
| `student.one` | student | `StudentLab11!` |
| `teacher.one` | teacher | `TeacherLab11!` |

Это публичные учебные данные. Роли и разрешения описаны в `docs/role-matrix.md`.

## Запуск API

    cd backend
    dotnet ef database update
    dotnet run

Swagger: http://localhost:5000/swagger

## Запуск клиента

Нужен Node.js LTS.

    cd frontend
    npm install
    npm run dev

Открыть http://localhost:5173.