
\# CooperativeProcurement — Система управления закупками



\## Описание проекта

Веб-приложение и REST API на платформе .NET 10 для автоматизации процесса закупок, формирования заказов поставщикам и контроля их статусов.



\## Архитектура решения

Проект построен по принципам чистой архитектуры (Clean Architecture) и разделён на модули:

\- \*\*Core\*\* — доменные модели (`PurchaseOrder`, `OrderItem`), перечисления (`OrderStatus`), интерфейсы репозиториев и бизнес-логика (`PurchaseOrderService`).

\- \*\*Infrastructure\*\* — реализация хранения данных (`JsonPurchaseOrderRepository`).

\- \*\*WebAPI\*\* — REST API контроллеры (`PurchaseOrdersController`) и документация Swagger.

\- \*\*Analyzers\*\* — пользовательские синтаксические и семантические анализаторы кода на базе Roslyn.

\- \*\*Tests\*\* — модульные тесты на базе xUnit и Moq.



\## Основные эндпоинты API

\- `GET /api/PurchaseOrders` — получить список всех заказов

\- `GET /api/PurchaseOrders/{id}` — получить заказ по идентификатору

\- `POST /api/PurchaseOrders` — создать новый заказ

\- `PUT /api/PurchaseOrders/{id}/status` — обновить статус заказа

\- `DELETE /api/PurchaseOrders/{id}` — удалить заказ



\## Тестирование и покрытие кода

Для запуска модульных тестов и сбора покрытия выполните:



`dotnet test --collect:"XPlat Code Coverage" --results-directory ./TestResults`



\## CI/CD и контейнеризация (Docker)

Настроен рабочий процесс GitHub Actions (`.github/workflows/dotnet-build.yml`), выполняющий сборку, прогон тестов, проверку форматирования и публикацию Docker-образа в GitHub Container Registry (`ghcr.io`).



\## Автор: Алексеев Ю.Д

Разработано в рамках курса «Технологии разработки программного обеспечения».

