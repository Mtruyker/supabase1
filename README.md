# ServiceCenter

WPF-приложение для сервисного центра и склада запчастей.

Проект включает:
- учет клиентов и заказов;
- управление номенклатурой и поставщиками;
- складские остатки, резервы и движения товаров;
- простые отчеты по складу, заказам и клиентам;
- SQL Server в Docker с готовой схемой и демо-данными.
- PostgreSQL/Supabase-скрипт для миграции схемы и seed-данных.

## Функциональные модули

- **Клиенты**: поиск, добавление, редактирование, удаление.
- **Заказы**: создание/редактирование, фильтр по этапу, поиск, состав заказа.
- **Запчасти**: справочник номенклатуры, цены, минимальные остатки, привязка к поставщику.
- **Склад**: остатки по зонам, фильтры, индикация низкого остатка.
- **Поставщики**: CRUD по поставщикам.
- **Отчеты**: складской отчет, заказы за период, отчет по клиентам.

## Технологии

- .NET Framework 4.7.2
- WPF
- Entity Framework 5 (Database First, EDMX)
- SQL Server (Docker, образ `mcr.microsoft.com/mssql/server:2019-latest`)

## Структура проекта

- `Pages/` - основные страницы приложения (Clients, Orders, Parts, Warehouse, Suppliers, Reports)
- `Windows/` - диалоговые окна редактирования сущностей
- `0000/` - EF-модель (`Model1.edmx`, контекст и сущности)
- `db/init/001_schema.sql` - создание схемы БД и демо-данных
- `db/init/001_schema_postgres.sql` - PostgreSQL/Supabase версия схемы и демо-данных
- `docker-compose.yml` - запуск SQL Server и инициализация БД
- `App.config` - строка подключения EF

## Как устроена логика

1. `MainWindow` открывает страницу клиентов по умолчанию и переключает модули через `Frame`.
2. Каждая страница работает через EF-контекст `ServiceBitDBEntities.GetContext()`.
3. CRUD-операции выполняются напрямую через EF (`Add/Remove/SaveChanges`).
4. Данные хранятся в SQL Server `ServiceBitDB`.
5. Для быстрой проверки проекта используются стартовые (seed) данные из SQL-скрипта.

## Требования

- Windows 10/11
- Visual Studio 2019/2022 с workload: **.NET desktop development**
- Docker Desktop
- Доступ к запуску Docker (иногда нужен терминал от администратора)

## Быстрый старт

### 1) Поднять базу данных в Docker

Из корня проекта (`C:\Users\kab\Desktop\ServiceCenter`):

```powershell
copy .env.example .env
```

При необходимости измените пароль `MSSQL_SA_PASSWORD` в `.env`.

Запуск SQL Server:

```powershell
docker compose up -d db
```

Инициализация схемы + демо-данных:

```powershell
docker compose up --abort-on-container-exit db-init
```

Проверка, что контейнер жив:

```powershell
docker compose ps
```

### 2) Запустить WPF-приложение

1. Откройте `ServiceCenter.sln` в Visual Studio.
2. Убедитесь, что выбран профиль `Debug | Any CPU`.
3. Нажмите `F5` (или `Start`).

## Параметры подключения

По умолчанию приложение использует подключение из `App.config`:

- Server: `localhost,14333`
- Database: `ServiceBitDB`
- User: `sa`
- Password: `ServiceCenter_123!` (или значение, которое вы выставили и синхронизировали)

Если вы изменили пароль в `.env`, обновите пароль и в `App.config`, чтобы приложение могло подключиться.

## Полезные Docker-команды

Остановить контейнеры:

```powershell
docker compose down
```

Пересоздать только данные схемы/сиды:

```powershell
docker compose up --abort-on-container-exit db-init
```

Полный сброс БД (включая volume):

```powershell
docker compose down -v
docker compose up -d db
docker compose up --abort-on-container-exit db-init
```

## Частые проблемы

- **Ошибка доступа к Docker pipe / Access is denied**:
  - запустите терминал/IDE от имени администратора;
  - проверьте, что Docker Desktop запущен.
- **Не подключается к БД из приложения**:
  - проверьте, что `db` контейнер в статусе `running`;
  - проверьте совпадение пароля в `.env` и `App.config`;
  - проверьте порт `14333`.
- **Пустые таблицы**:
  - повторно выполните `docker compose up --abort-on-container-exit db-init`.

## Примечание

В проекте используется singleton-контекст EF (`ServiceBitDBEntities.GetContext()`), поэтому при развитии проекта рекомендуется внимательно следить за жизненным циклом контекста и обновлением данных в UI.

## Supabase (этап миграции БД)

В репозиторий добавлен скрипт `db/init/001_schema_postgres.sql`, который поднимает PostgreSQL-структуру и демо-данные, совместимые по смыслу с текущей SQL Server схемой.

Важно: текущий WPF-клиент пока работает через `Entity Framework 5 (EDMX)`, это SQL Server-ориентированный слой. Поэтому на данном этапе в Supabase переведена именно база данных; для полноценного переключения приложения нужен отдельный перевод data-layer на PostgreSQL драйвер (например `Npgsql`).

Подробные шаги: `db/supabase/README.md`.
