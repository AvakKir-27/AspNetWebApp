# GradStep

Веб-платформа для студентов и выпускников колледжей, которые делают первые шаги в профессии. Позволяет создавать резюме, просматривать каталог других кандидатов и вести личный кабинет.

---

## Стек

- **ASP.NET Core Razor Pages** (.NET 10)
- **Entity Framework Core** + **SQLite**
- **ASP.NET Core Identity** (аутентификация и авторизация)
- **HTML / CSS / JavaScript** (без внешних CSS-фреймворков)

---

## Возможности

### Аутентификация
- Регистрация по email и паролю
- Вход / выход из аккаунта
- Пароль: минимум 6 символов, обязательно с цифрой
- Защита страниц через `[Authorize]`

### Резюме
- **Создание** — форма с полями: имя, телефон, email, город, специальность, курс, дата рождения, форма обучения, основной язык, технологии, о себе
- **Каталог** — просмотр всех резюме с фильтрацией по имени и специальности (поиск в sticky-сайдбаре)
- **Просмотр** — детальная страница резюме
- **Редактирование** — доступно только владельцу
- **Удаление** — через AJAX, только для владельца
- **Мои резюме** — личный список с быстрыми действиями

### Профиль пользователя
- Отображение основной информации (email, телефон, город, специальность, о себе, количество резюме)
- Редактирование 5 полей: имя, телефон, город, специальность, о себе
- Валидация на клиенте и сервере

### Дополнительно
- Страница «О проекте»
- Адаптивная вёрстка (мобильные, планшеты, десктоп)

---

## Дизайн

Единая фиолетовая палитра (Tor-inspired):

| Роль | Цвет |
|------|------|
| Основной тёмный | `#2E1B3D` |
| Акцент | `#7D4698` |
| Акцент hover | `#5B2E74` |
| Светлый тинт карточек | `#FAF4FE` |
| Фон-градиент | `#E8DAEF → #D4B8E0` |
| Ошибки | `#C0392B` |
| Успех | `#2D6A3E` |

Особенности вёрстки:
- Тёмный header в тон футеру с фиолетовой полосой
- Карточки с цветными акцентами (top/left border) вместо белых блоков
- Hero-блоки с инициалом-аватаром (квадрат со скруглением)
- Собственная стилизация для каждой страницы — без Bootstrap

---
## Структура проекта

**Data/**
- `ApplicationDBContext.cs` — DbContext, маппинг `Student.Technologies` в JSON через `HasConversion`, каскадное удаление `Student → User`.

**Models/**
- `ApplicationUser.cs` — наследует `IdentityUser`, добавлены поля `DisplayName`, `City`, `Speciality`, `About`.
- `Student.cs` — модель резюме.

**Pages/Account/**
- `Login.cshtml` + `Login.cshtml.cs` — форма входа, `SignInManager.PasswordSignInAsync`.
- `Register.cshtml` + `Register.cshtml.cs` — регистрация, `UserManager.CreateAsync` + автоматический вход.
- `Logout.cshtml` + `Logout.cshtml.cs` — подтверждение выхода, `SignInManager.SignOutAsync`.

**Pages/** (основные)
- `Index.cshtml` + `Index.cshtml.cs` — главная: hero в 2 колонки (текст + шаги 01/02/03), 3 фичи с номерами-водяными знаками.
- `Resumes.cshtml` + `Resumes.cshtml.cs` — каталог резюме: sticky-сайдбар с фильтром (имя, специальность), карточки с аватарами-инициалами.
- `Resume.cshtml` + `Resume.cshtml.cs` — детальная страница резюме по id.
- `CreateResume.cshtml` + `CreateResume.cshtml.cs` — форма создания резюме, AJAX-отправка, `OnGetStudents`, `OnPostDelete`.
- `EditResume.cshtml` + `EditResume.cshtml.cs` — редактирование резюме, доступ только владельцу.
- `MyResumes.cshtml` + `MyResumes.cshtml.cs` — личный список резюме с AJAX-удалением.
- `Profile.cshtml` + `Profile.cshtml.cs` — профиль: hero с аватаром, инфо-карточка `<dl>`, форма редактирования 5 полей.
- `About.cshtml` + `About.cshtml.cs` — страница «О проекте», 3 секции-карточки.
- `Error.cshtml` + `Error.cshtml.cs` — страница ошибки.
- `Privacy.cshtml` + `Privacy.cshtml.cs` — политика конфиденциальности.

**Pages/Shared/**
- `_Layout.cshtml` — общий шаблон: header, footer, подключение `site.css`.
- `_ValidationScriptsPartial.cshtml` — подключение `jquery-validation-unobtrusive`.

**wwwroot/css/**
- `site.css` — единый файл стилей, палитра Tor (без Bootstrap).

**Migrations/**
- EF Core миграции, включая `AddProfileFields` (столбцы `City`, `Speciality`, `About` в `AspNetUsers`).

**Корень проекта**
- `Program.cs` — конфигурация Identity, DbContext, cookie (`LoginPath`, `AccessDeniedPath`).
- `appsettings.json` — строка подключения `DefaultConnection`.
- `appsettings.Development.json` — настройки для разработки.
- `aspnetWebApp.csproj` — пакеты: `Identity.EntityFrameworkCore`, `EFCore.Sqlite`, `EFCore.Design`.

## Запуск

### Требования
- .NET SDK 10.0+
- `dotnet-ef` (глобальный инструмент)

Установка `dotnet-ef` (если ещё не установлен):
```bash
dotnet tool install --global dotnet-ef

### Первый запуск
bash
# 1. Восстановить пакеты
dotnet restore

# 2. Применить миграции (создаст SQLite-базу)
dotnet ef database update

# 3. Запустить
dotnet run
```

Приложение будет доступно по адресу из вывода консоли (обычно `https://localhost:7xxx`).

### Строка подключения
По умолчанию — SQLite-файл, задаётся в `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=app.db"
  }
}
```

---

## Модели данных

### `ApplicationUser`
Наследует `IdentityUser`. Дополнительные поля:
- `DisplayName` — отображаемое имя
- `City` — город
- `Speciality` — специальность
- `About` — о себе

### `Student` (резюме)
- `Id`, `Name`, `Phone`, `Email`
- `Speciality`, `Course`, `BirthDate`, `ModeOfStudy`
- `City`, `MainLanguage`, `Story`
- `Technologies` — массив строк, сериализуется в JSON
- `UserId` — внешний ключ на `ApplicationUser` (каскадное удаление)

Связь: один пользователь — много резюме.

---

## Особенности реализации

- **Технологии** хранятся как JSON-строка в SQLite, конвертируются через `HasConversion` в `ApplicationDBContext`.
- **AJAX-удаление** резюме — `fetch` + anti-forgery токен (`MyResumes.cshtml`).
- **Валидация** — Data Annotations на `Input`-классах моделей страниц + `jquery-validation-unobtrusive` на клиенте.
- **Авторизация** — через cookie, `LoginPath = "/Account/Login"`, `AccessDeniedPath = "/Account/AccessDenied"`.
- **Bootstrap отключён** — вся стилизация выполнена вручную в `site.css`.

---

## Страницы и маршруты

| Путь | Описание | Доступ |
|------|----------|--------|
| `/` | Главная | все |
| `/Resumes` | Каталог резюме | все |
| `/Resume/{id}` | Просмотр резюме | все |
| `/CreateResume` | Создание резюме | авторизованные |
| `/EditResume/{id}` | Редактирование | владелец |
| `/MyResumes` | Мои резюме | авторизованные |
| `/Profile` | Профиль | авторизованные |
| `/About` | О проекте | все |
| `/Account/Login` | Вход | гости |
| `/Account/Register` | Регистрация | гости |
| `/Account/Logout` | Выход | авторизованные |
| `/Error` | Ошибка | все |

---

## Возможные доработки

- Пагинация в каталоге резюме
- Загрузка аватара пользователя (сейчас — инициал)
- Расширенная фильтрация (город, технологии, курс)
- Email-подтверждение при регистрации
- Смена пароля в профиле

---

## Автор
Кирилл
