# DestinationVerse

**DestinationVerse** е уеб приложение, разработено на **ASP.NET Core MVC (.NET 8)** по трислойна архитектура (Data, Services, Web) за споделяне, оценяване и организиране на туристически дестинации в България.

---

## Основни функционалности

* **Каталог с дестинации (CRUD + Soft Delete):** Потребителите могат да разглеждат активните дестинации, да създават нови публикации, както и да редактират или изтриват (Soft Delete чрез флага `IsDeleted`) собствените си публикации.
* **Търсене, филтриране и странициране (Search, Filter & Pagination):** Възможност за търсене по ключова дума в заглавието и описанието, филтриране по географски регион и категория, както и странициране на резултатите.
* **Топ 3 препоръчани дестинации:** Автоматично извличане на най-високо оценените туристически обекти на база средния рейтинг от последния глас на всеки потребител.
* **Коментари и рейтингова система (1–5):** Всяка дестинация поддържа отзиви с оценка от 1 до 5, като средната оценка се преизчислява динамично на база последната актуална оценка от всеки уникален потребител.
* **Фотогалерия към дестинациите (Албуми):** Авторите на публикации и администраторите могат да добавят и премахват допълнителни снимки с описания към всяка дестинация.
* **Личен пътеводител и дневник на посещенията:** Потребителите могат да запазват любими дестинации в личния си пътеводител и да отбелязват реално посетените обекти с дата и лична бележка.
* **Ролева сигурност (Role-Based Authorization) и Admin Area:**
  * **Обикновен потребител (User):** Пълен достъп до каталога, коментарите, личния пътеводител, дневника на посещенията и управление на собствените дестинации.
  * **Системен администратор (Administrator):** Достъп до обособена **Admin Area** (`/Admin/Admin/Index`) със статистики за системата, управление на географски региони и категории (с защита срещу изтриване при наличие на активни дестинации) и модерация на коментари и галерии.
* **Персонализирани страници за грешки:** Обработка на HTTP статус кодове чрез потребителски страници за `404 Not Found` и `500 Internal Server Error`.

---

## Архитектура и База данни

Проектът е разделен на четири самостоятелни проекта:
* **`DestinationVerse.Data`** – Entity Framework Core контекст (`ApplicationDbContext`), миграции и 8 Entity модела:
  1. `Region` – географски региони в страната.
  2. `Category` – тематични категории на туристическите обекти.
  3. `Destination` – основен модел за туристическа дестинация (с връзки към `Region`, `Category` и `IdentityUser`).
  4. `UserDestination` – междинна таблица (Many-to-Many с композитен ключ) за любимите дестинации в личния пътеводител.
  5. `Comment` – потребителски отзиви и оценки (1–5) към дестинациите.
  6. `DestinationPhoto` – допълнителни изображения в галерията на всяка дестинация.
  7. `DestinationVisit` – дневник на посетените от потребителите дестинации (композитен ключ `UserId` + `DestinationId`).
  8. `Album` – тематични фотоалбуми към дестинациите, поддържащи групово добавяне на снимки.
* **`DestinationVerse.Services`** – бизнес логика, капсулирана в интерфейси и услуги (`IDestinationService`, `IRegionService`, `ICommentService`).
* **`DestinationVerse`** – ASP.NET Core MVC уеб слой с 8 контролера (`HomeController`, `DestinationController`, `RegionController`, `CategoryController`, `CommentController`, `GuideController`, `PhotoController`,`AlbumController`), `Admin` Area, ViewModels и Razor изгледи.
* **`DestinationVerse.Tests`** – NUnit тестов проект (30 Unit теста с `EF Core InMemory`), покриващ бизнес логиката на услугите.

---

## Инсталация и стартиране

1. **Клониране на репозиторито:**
   ```bash
   git clone https://github.com/KrassimirKolev/DestinationVerse.git
   cd DestinationVerse
   ```

2. **Настройка на връзката с базата данни (`DestinationVerse/appsettings.json`):**
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=aspnet-DestinationVerse-34e53625-5730-442e-bd6e-e389c4579dcc;Trusted_Connection=True;MultipleActiveResultSets=true"
   }
   ```

3. **Прилагане на миграциите (в Package Manager Console):**
   ```powershell
   Update-Database -Project DestinationVerse.Data
   ```

4. **Стартиране на Unit тестовете:**
   ```bash
   dotnet test
   ```

5. **Стартиране на уеб приложението:**
   ```bash
   dotnet run --project DestinationVerse
   ```

---

## Тестов Администраторски Акаунт (Seed)

* **Email:** `admin@destinationverse.com`
* **Парола:** `123`

---

## Проектна документация (Docs)

В папка `Docs/` са приложени пълните проектни спецификации:
* `Docs/01_Business_Specification.md` – Бизнес спецификация
* `Docs/02_Functional_Specification.md` – Функционална спецификация
* `Docs/03_Technical_Functional_Specification.md` – Техническа функционална спецификация (TFS)
* `Docs/04_RDARR_Architecture_Risk_Review.md` – Оценка на архитектурните решения и рисковете (RDARR)

* [GitHub Scrum Project Board (Sprint 1 – Sprint 5)](https://github.com) – проследяване на задачите по спринтове (всички Acceptance Criteria са детайлизирани във функционалната спецификация и QA протокола).

