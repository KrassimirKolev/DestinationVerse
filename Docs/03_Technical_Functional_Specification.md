# Техническа функционална спецификация (Technical Functional Specification - TFS)
**Проект:** DestinationVerse  
**Платформа:** ASP.NET Core MVC (.NET 8.0) / Entity Framework Core / MS SQL Server  
**Дата:** 18 декември 2026 г.  

---

## 1. Системна и софтуерна архитектура
Приложението следва класическа **трислойна архитектура (3-Tier Architecture)** с ясно разделение на отговорностите (Separation of Concerns) и внедряване на зависимостите (Dependency Injection):

1. **Data Layer (`DestinationVerse.Data`):**
   * Съдържа `ApplicationDbContext` (наследяващ `IdentityDbContext`), Entity моделите и EF Core Code-First миграциите.
2. **Service Layer (`DestinationVerse.Services`):**
   * Съдържа бизнес логиката, капсулирана чрез интерфейси (`IDestinationService`, `IRegionService`, `ICommentService`), регистрирани в IoC контейнера със `Scoped` жизнен цикъл.
3. **Presentation / Web Layer (`DestinationVerse`):**
   * Съдържа MVC контролери, `Admin` Area, ViewModels със сървърна и клиентска DataAnnotations валидация и Razor изгледи.
4. **Test Layer (`DestinationVerse.Tests`):**
   * Самостоятелен NUnit тестов проект, използващ `Microsoft.EntityFrameworkCore.InMemory` за изолирано тестване на бизнес услугите.

---

## 2. Схема на базата данни (Database Schema & Entities)

Базата данни се състои от ASP.NET Core Identity таблиците и **8 потребителски Entity модела**:

1. **`Region`**: `Id` (PK), `Name` (Required, 3–20 символа). Връзка `1:N` с `Destination`.
2. **`Category`**: `Id` (PK), `Name` (Required, 3–30 символа). Връзка `1:N` с `Destination`.
3. **`Destination`**: `Id` (PK), `Title` (3–80), `Description` (10–250), `CoverImageUrl`, `PublishedOn`, `IsDeleted` (Soft Delete флаг), `PublisherId` (FK -> `IdentityUser`), `RegionId` (FK -> `Region`, `Restrict`), `CategoryId` (FK -> `Category`, `Restrict`).
4. **`UserDestination`**: Композитен първичен ключ `(UserId, DestinationId)`. Реализира релация `M:N` между потребители и дестинации за личния пътеводител. Конфигурирана с `DeleteBehavior.Restrict` към `Destination` за избягване на *Multiple Cascade Paths* в SQL Server.
5. **`Comment`**: `Id` (PK), `Text` (4–500), `Rating` (1–5), `CreatedOn`, `DestinationId` (FK, `Cascade`), `AuthorId` (FK, `Restrict`).
6. **`Album`**: `Id` (PK), `Title` (3–60), `Description` (до 200), `CreatedOn`, `DestinationId` (FK -> `Destination`, `Cascade`).
7. **`DestinationPhoto`**: `Id` (PK), `ImageUrl` (до 2048), `Caption` (до 100), `UploadedOn`, `DestinationId` (FK, `Cascade`), `AlbumId` (незадължителен FK -> `Album`, `DeleteBehavior.NoAction`). Позволява както самостоятелни снимки (`AlbumId = NULL`), така и групови снимки в албум.
8. **`DestinationVisit`**: Композитен първичен ключ `(UserId, DestinationId)`, `VisitedOn`, `Note` (до 150). Регистрира посещенията на потребителите.

---

## 3. Компоненти на Web слоя (Controllers & Routing)

| Контролер / Зона | Отговорност | Ниво на достъп |
| :--- | :--- | :--- |
| `HomeController` | Начална страница, поверителност и обработка на грешки (`StatusCodeError` за `404`/`500`) | Публичен (`AllowAnonymous`) |
| `DestinationController` | Каталог с търсене/филтриране/странициране, детайли, създаване, редакция и Soft Delete | `[Authorize]` + проверка за собственост |
| `RegionController` | Създаване, редакция и изтриване на региони | `[Authorize]` / `Administrator` за Edit и Delete |
| `CategoryController` | Пълен CRUD за категории с проверка за активни дестинации | `[Authorize(Roles = "Administrator")]` |
| `CommentController` | Публикуване и изтриване на отзиви и рейтинги | `[Authorize]` + автор или `Administrator` |
| `GuideController` | Управление на любими дестинации (`MyGuide`) и отбелязване на посещения | `[Authorize]` |
| `PhotoController` | Добавяне и премахване на самостоятелни снимки | `[Authorize]` + автор или `Administrator` |
| `AlbumController` | Създаване на албуми, масово качване на снимки по URL списък и триене | `[Authorize]` + автор или `Administrator` |
| `Areas/Admin/AdminController` | Административно табло със статистики и преглед на каталога | `[Area("Admin")]` + `[Authorize(Roles = "Administrator")]` |

---

## 4. Сигурност и валидация
* **Автентикация и авторизация:** ASP.NET Core Identity с ролев модел (`Administrator`, `User`) и детерминиран seed в `ApplicationDbContext`.
* **Защита на формите:** Всички променящи състоянието `POST` заявки са защитени с `[ValidateAntiForgeryToken]`.
* **Защита на данните:** Входните данни се валидират чрез `DataAnnotations` атрибути в ViewModels и сървърни проверки в `Services` слоя; Razor автоматично извършва HTML encoding срещу XSS.

---

## 5. Тестване и качество на кода
* Тестовият проект `DestinationVerse.Tests` съдържа **30 NUnit теста**, разпределени в `RegionServiceTests` (12 теста), `CommentServiceTests` (7 теста) и `DestinationServiceTests` (11 теста).
* Покрити са всички положителни и гранични сценарии (невалидни входни данни, дублиращи се имена, защита при изтриване на използвани региони/категории, Soft Delete филтриране, пагинация, изчисляване на рейтинг по последен глас, масово качване на снимки в албум и дневник на посещенията).

