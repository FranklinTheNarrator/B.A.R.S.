## Проверка ошибки и лог

При тесте сервер записал:

```text
Unhandled request failure; method=GET; path=/api/tickets/debug-error; error=InvalidOperationException
```

Клиент получил безопасный ответ `500` без текста исключения и stack trace.

Запросы для проверки находятся в [коллекции Postman](../../api-collection/tickets.postman_collection.json).
