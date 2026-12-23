# API Контракт

## Таблица запросов
| Метод и путь | Тело | Успех | Возможная ошибка |
| :--- | :--- | :--- | :--- |
| POST /api/auth/register-student | name, login, password | 200, созданный Student | 400, 409 |\n| POST /api/admin/teachers | name, login, password (cookie администратора) | 201, созданный Teacher | 400, 401, 403, 409 |\n| GET /api/slots | — | 200, массив или [] | 401 |
| GET /api/slots/{id} | — | 200, объект | 401, 403, 404 |
| GET /api/disciplines | — | 200, справочник | 401 |
| POST /api/slots | dateTime, endDateTime, description, disciplineId | 201, id, number, status: New | 400, 401, 403 |
| PATCH /api/slots/{id}/student | studentId | 200 | 401, 403, 404, 409 |
| PATCH /api/slots/{id}/status | status | 200 | 401, 403, 404, 409 |

## Пример тела создания (POST /api/slots)
```json
{
  "dateTime": "2026-12-28T14:00:00Z",
  "endDateTime": "2026-12-28T14:45:00Z",
  "description": "Разбор лабораторной работы по теме REST API",
  "disciplineId": 3
}
```

Преподаватель определяется по cookie-сессии, поэтому teacherId клиент не передаёт. Окончание обязательно в пользовательской форме и должно быть позже начала. Для обратной совместимости старых API-клиентов при отсутствии endDateTime сервер задаёт длительность 30 минут; при отсутствии описания сохраняется пустая строка.

Поле description — пользовательский текст. Vue отображает его через интерполяцию, которая экранирует HTML. Не использовать v-html для этого поля.
