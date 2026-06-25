# Rental Manager API

**Rental Manager API** — учебный backend-сервис аренды оборудования на C# и ASP.NET Core Minimal API. Проект сделан в архитектурном стиле примера `rut-shop.net`: endpoint'ы вынесены в папку `api`, доменные модели — в `model`, DTO — в `dto`, бизнес-логика — в `services`, интерфейсы — в `interfaces`, а EF Core `DbContext` — в `database`.

Проект без фронтенда. Его удобно демонстрировать через Swagger, `.http` файл, Postman или curl.

## Предметная область

Сервис управляет арендой техники: ноутбуков, проекторов, камер, инструментов и другого оборудования.

Основные сущности:

- `Customer` — арендатор;
- `Equipment` — оборудование;
- `RentalOrder` — заказ аренды;
- `RentalItem` — позиция в заказе аренды;
- `Payment` — платеж по аренде;
- `MaintenanceRecord` — запись обслуживания оборудования.

## Главная идея проекта

Обычный CRUD здесь дополнен бизнес-логикой. Создание аренды не просто добавляет строку в таблицу, а выполняет связанную операцию:

1. проверяет арендатора;
2. проверяет рейтинг надежности арендатора;
3. запрещает больше 3 активных аренд на одного арендатора;
4. проверяет оборудование;
5. запрещает арендовать оборудование на обслуживании;
6. проверяет доступное количество;
7. списывает доступный остаток оборудования;
8. считает стоимость по дням;
9. применяет скидку за длительную аренду;
10. считает депозит;
11. создает заказ аренды;
12. создает ожидающий платеж.

Возврат аренды тоже является бизнес-операцией:

1. меняет статус аренды;
2. возвращает оборудование на склад;
3. считает количество дней просрочки;
4. начисляет штраф за просрочку;
5. добавляет оплату повреждений, если они есть;
6. обновляет итоговую сумму платежа;
7. снижает рейтинг надежности арендатора при нарушениях.

В проект добавлен endpoint для генерации текстового **акта аренды**:

```http
GET /api/rentals/{rentalId}/act
```

Он формирует `.txt` файл с данными аренды: клиент, период, оборудование, ставка, скидка, депозит, штрафы, итоговая сумма и статус платежа. Это учебный аналог генерации чека из `rut-shop`, но адаптированный под предметную область аренды.

Также есть обслуживание оборудования:

```http
POST /api/equipment/{equipmentId}/maintenance
POST /api/equipment/{equipmentId}/finish-maintenance
GET  /api/equipment/{equipmentId}/maintenance-history
```

Пока оборудование находится на обслуживании, его нельзя арендовать. Это усложняет проект и показывает влияние одной сущности на другую.

## Архитектура проекта

```text
RentalManager/
  app/
    api/
      CustomersEndpoints.cs
      EquipmentEndpoints.cs
      RentalsEndpoints.cs
      PaymentsEndpoints.cs
    database/
      RentalDbContext.cs
    dto/
      IMapper.cs
      Mapper.cs
      request/
      response/
    interfaces/
      ICustomerService.cs
      IEquipmentService.cs
      IRentalService.cs
      IPaymentService.cs
      IMaintenanceService.cs
      IActService.cs
    model/
      Customer.cs
      Equipment.cs
      RentalOrder.cs
      RentalItem.cs
      Payment.cs
      MaintenanceRecord.cs
      ActFile.cs
      EquipmentStatus.cs
      RentalStatus.cs
      PaymentStatus.cs
    services/
      CustomerService.cs
      EquipmentService.cs
      RentalService.cs
      PaymentService.cs
      MaintenanceService.cs
      ActService.cs
    Program.cs
    appsettings.json
    appsettings.Development.json
    rental-manager.http
    RentalManager.csproj
  README.md
  RentalManager.sln
```

## Что за что отвечает

### `Program.cs`

Точка входа приложения. В нем подключаются:

- Swagger/OpenAPI;
- PostgreSQL через EF Core и Npgsql;
- сервисы через Dependency Injection;
- группы endpoint'ов.

В режиме `Development` используется:

```csharp
await db.Database.EnsureCreatedAsync();
```

Это удобно для учебного запуска: таблицы создаются автоматически, если база пустая.

### `api`

Здесь находятся endpoint'ы Minimal API. Они тонкие: принимают запрос, вызывают сервис и возвращают HTTP-ответ.

Например, `RentalsEndpoints.cs` не считает штрафы сам. Он вызывает `IRentalService`, а вся логика находится в `RentalService`.

### `services`

Здесь находится бизнес-логика.

Главный сервис — `RentalService`:

- создает аренду;
- списывает оборудование;
- считает стоимость, скидку и депозит;
- создает платеж;
- обрабатывает возврат;
- считает просрочку и штраф;
- возвращает оборудование на склад.

`MaintenanceService` отвечает за обслуживание оборудования. `PaymentService` отвечает за оплату. `ActService` формирует текстовый акт аренды.

### `model`

Здесь находятся доменные сущности, которые EF Core хранит в PostgreSQL.

### `dto`

DTO отделяют внешний контракт API от внутренних EF-моделей. Это важно, потому что API не должен напрямую отдавать внутренние сущности базы данных.

### `database`

`RentalDbContext` описывает таблицы, связи, ограничения, типы decimal-полей и enum-конвертацию в строки.

## Endpoint'ы

### Customers

```http
GET    /api/customers
GET    /api/customers/{id}
GET    /api/customers/{id}/rental-history
POST   /api/customers
PUT    /api/customers/{id}
DELETE /api/customers/{id}
```

### Equipment

```http
GET    /api/equipment
GET    /api/equipment/{id}
POST   /api/equipment
PUT    /api/equipment/{id}
DELETE /api/equipment/{id}
POST   /api/equipment/{id}/maintenance
POST   /api/equipment/{id}/finish-maintenance
GET    /api/equipment/{id}/maintenance-history
```

### Rentals

```http
GET    /api/rentals
GET    /api/rentals/{id}
POST   /api/rentals
POST   /api/rentals/{id}/return
GET    /api/rentals/{id}/act
DELETE /api/rentals/{id}
```

### Payments

```http
GET    /api/payments
GET    /api/payments/{id}
POST   /api/payments/{id}/pay
```

## Правила расчета

### Срок аренды

Срок считается в днях между `startsAtUtc` и `dueAtUtc`. Минимум — 1 день. Максимум — 30 дней.

### Скидка

- от 3 дней — 5%;
- от 7 дней — 10%.

### Депозит

Депозит считается по каждой позиции:

```text
depositTotal = equipment.depositAmount * quantity
```

### Штраф за просрочку

При возврате после `dueAtUtc` считается штраф:

```text
penalty = overdueDays * dailyPenaltyBase * 0.5 + damageFee
```

где `dailyPenaltyBase` — дневная стоимость всего выданного оборудования.

## Запуск PostgreSQL

Можно запустить PostgreSQL через Docker:

```bash
docker run --name rental-postgres \
  -e POSTGRES_USER=postgres \
  -e POSTGRES_PASSWORD=postgres \
  -e POSTGRES_DB=rental_manager_db_dev \
  -p 5432:5432 \
  -d postgres:17
```

Если контейнер уже создан, но остановлен:

```bash
docker start rental-postgres
```

Строка подключения находится в `app/appsettings.Development.json`:

```json
{
  "ConnectionStrings": {
    "Postgres": "Host=localhost;Port=5432;Database=rental_manager_db_dev;Username=postgres;Password=postgres"
  }
}
```

## Запуск приложения

Из корня проекта:

```bash
dotnet run --project app/RentalManager.csproj
```

Адрес приложения:

```text
http://localhost:5210
```

Swagger:

```text
http://localhost:5210/swagger
```

## Демонстрация для преподавателя

В файле `app/rental-manager.http` есть готовый сценарий:

1. проверить `GET /`;
2. создать арендатора;
3. создать оборудование;
4. посмотреть остатки до аренды;
5. создать аренду;
6. убедиться, что остатки уменьшились;
7. скачать акт аренды;
8. вернуть оборудование с просрочкой;
9. увидеть штраф и обновленную итоговую сумму;
10. посмотреть историю арендатора;
11. получить пример `404 Not Found`;
12. отправить оборудование на обслуживание;
13. получить пример `400 Bad Request` при попытке арендовать оборудование на обслуживании;
14. завершить обслуживание.

## Почему проект соответствует заданию

В проекте есть:

- backend на ASP.NET Core Minimal API;
- PostgreSQL;
- Entity Framework Core;
- Npgsql;
- Swagger/OpenAPI;
- структура `api`, `model`, `dto`, `services`, `interfaces`, `database`;
- больше трех связанных сущностей;
- больше 10 endpoint'ов;
- CRUD для основных сущностей;
- бизнес-операция создания аренды;
- бизнес-операция возврата аренды;
- генерация текстового акта;
- обработка `404 Not Found`;
- обработка бизнес-ошибок через `400 Bad Request`.

## Рекомендации для защиты

На защите лучше акцентировать внимание не на количестве endpoint'ов, а на бизнес-операциях:

- `POST /api/rentals` меняет сразу несколько сущностей: `Customer`, `Equipment`, `RentalOrder`, `RentalItem`, `Payment`;
- `POST /api/rentals/{id}/return` возвращает оборудование, считает штрафы и меняет платеж;
- `POST /api/equipment/{id}/maintenance` блокирует оборудование для аренды;
- `GET /api/rentals/{id}/act` показывает дополнительную прикладную функцию.

Это показывает, что проект не является простым набором CRUD-таблиц.
