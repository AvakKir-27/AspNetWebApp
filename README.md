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
aspnetWebApp/
│
├── Data/
│   └── ApplicationDBContext.cs          # DbContext, маппинг Student.Technologies (JSON),
│                                        # каскадное удаление Student → User
│
├── Models/
│   ├── ApplicationUser.cs               # IdentityUser + DisplayName, City, Speciality, About
│   └── Student.cs                       # Модель резюме
│
├── Pages/
│   ├── Account/
│   │   ├── Login.cshtml                 # Форма входа
│   │   ├── Login.cshtml.cs              # SignInManager.PasswordSignInAsync
│   │   ├── Register.cshtml              # Форма регистрации
│   │   ├── Register.cshtml.cs           # UserManager.CreateAsync + SignIn
│   │   ├── Logout.cshtml                # Подтверждение выхода
│   │   └── Logout.cshtml.cs             # SignInManager.SignOutAsync
│   │
│   ├── Index.cshtml                     # Главная: hero (2 колонки) + шаги + фичи
│   ├── Index.cshtml.cs
│   │
│   ├── Resumes.cshtml                   # Каталог: sticky-сайдбар + карточки с аватарами
│   ├── Resumes.cshtml.cs                # Фильтрация по имени и специальности
│   │
│   ├── Resume.cshtml                    # Детальная страница резюме
│   ├── Resume.cshtml.cs                 # Загрузка по id
│   │
│   ├── CreateResume.cshtml              # Форма создания резюме (AJAX)
│   ├── CreateResume.cshtml.cs           # OnPostAsync, OnGetStudents, OnPostDelete
│   │
│   ├── EditResume.cshtml                # Форма редактирования
│   ├── EditResume.cshtml.cs             # Доступ только владельцу
│   │
│   ├── MyResumes.cshtml                 # Личный список резюме (AJAX-удаление)
│   ├── MyResumes.cshtml.cs
│   │
│   ├── Profile.cshtml                   # Профиль: hero + инфо + форма (5 полей)
│   ├── Profile.cshtml.cs                # OnGet/OnPost через UserManager
│   │
│   ├── About.cshtml                     # О проекте (3 секции-карточки)
│   ├── About.cshtml.cs
│   │
│   ├── Error.cshtml                     # Страница ошибки
│   ├── Error.cshtml.cs
│   │
│   ├── Privacy.cshtml                   # Политика конфиденциальности
│   ├── Privacy.cshtml.cs
│   │
│   └── Shared/
│       ├── _Layout.cshtml               # Общий шаблон: header, footer, подключение CSS
│       └── _ValidationScriptsPartial.cshtml  # jquery-validation-unobtrusive
│
├── wwwroot/
│   └── css/
│       └── site.css                     # Единый файл стилей (палитра Tor)
│
├── Migrations/                          # EF Core миграции
│   ├── 00000000000000_InitialCreate.cs
│   └── ..._AddProfileFields.cs          # Город, специальность, о себе
│
├── Program.cs                           # Конфигурация Identity, DbContext, cookie
├── appsettings.json                     # Строка подключения DefaultConnection
├── appsettings.Development.json
└── aspnetWebApp.csproj                  # Пакеты: Identity, EFCore.Sqlite, EFCore.Design

---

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
