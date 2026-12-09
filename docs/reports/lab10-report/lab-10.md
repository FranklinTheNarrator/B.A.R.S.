## Проверки

- После миграции и заполнения тестовыми данными: 2 места обслуживания, 4 пользователя, 4 демонстрационные заявки.
- `GET /api/tickets` вернул `200`; создание заявки вернуло `201` и ID `5`.
- Неверный `siteId` и короткая тема отклонены с `400`; неизвестный ID заявки вернул `404`.
- Заявка `5` назначена пользователю `3` (роль `Technician`) и переведена в `InProgress`.
- API остановлен и запущен повторно. `GET /api/tickets/5` вернул ту же заявку со статусом `InProgress` и исполнителем `3`, что подтверждает сохранение в PostgreSQL.

## LINQ и SQL

LINQ-запрос для получения списка заявок:

```csharp
await dbContext.Tickets
    .AsNoTracking()
    .ToListAsync(cancellationToken);
```

Эквивалентный SQL по смыслу:

```sql
SELECT id, number, title, site_id, description, status,
       created_at, created_by_user_id, assignee_user_id
FROM tickets;
```


## Обязательный рестарт-тест


### Запрос через /api/tickets/ перед перезагрузкой бэкенда:
![alt text](get_req.png)

### Запрос через /api/tickets/{id} после перезагрузки бэкенда:
![alt text](get_req_after_restart.png)