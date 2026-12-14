# Лабораторна робота №1 — Модульне тестування ПЗ (Варіант 21)

Курс: **Автоматизовані системи тестування програмного продукту**

**Завдання (варіант 21):** написати набір модульних тестів з максимальним
покриттям коду для методу **`Format`** бібліотеки **`AnalaizerClassLibrary`**
додатка «Калькулятор».

## Структура рішення

| Проєкт | Призначення |
|--------|-------------|
| `CalcClassBr` | Математичні функції (Add, Sub, Mult, Div, Mod, ABS, IABS) |
| `AnalizerClassLibrary` | Аналіз і обчислення виразу (метод `Format` — об'єкт тестування) |
| `ErrorLibrary` | Константи повідомлень про помилки |
| `GraphInterface` | Графічний інтерфейс (WinForms) |
| **`FormatTests`** | **Модульні тести методу `Format` (додано в цій роботі)** |
| `Database/CalcTestDB.sql` | Скрипт створення БД з тестовими даними |

## Тести

Тестовий проєкт `FormatTests` містить дві групи тестів:

1. **`FormatInlineTests`** — тести з `[DataRow]`, що покривають усі гілки
   методу `Format` (коректні вирази та всі види помилок 01–07). Працюють
   без підключення до БД.
2. **`FormatDatabaseTests`** — **data-driven** тест `[DataSource]`, який читає
   35 тест-кейсів з таблиці `FormatCases` бази **MS SQL Server** `CalcTestDB`.

### Як запустити

1. Створити базу даних: виконати `Database/CalcTestDB.sql` у SQL Server
   (за замовчуванням використовується `(localdb)\MSSQLLocalDB`; за потреби
   змінити рядок підключення у `FormatTests/App.config`).
2. Відкрити `Calculator_Exam_CommandProject.sln` у Visual Studio.
3. Відновити NuGet-пакети (виконається автоматично при білді).
4. **Test → Run All Tests** (Test Explorer).
5. Покриття коду: **Test → Analyze Code Coverage → All Tests**.

### Як запустити на macOS (без Visual Studio)

Повноцінний .NET Framework + WinForms на Mac не працює, тому для перевірки є
окремий допоміжний проєкт `MacRun` (net10.0, MSTest), який компілює **той самий
вихідний код** методу `Format` із заглушкою замість WinForms і проганяє
inline-тести (усі гілки, без БД):

```bash
cd MacRun
dotnet test
```

Очікуваний результат: `Passed! - Failed: 0, Passed: 36`. Проєкт `MacRun` — лише
для локальної перевірки на Mac і **не входить** у здачу (здається рішення
`Calculator_Exam_CommandProject.sln`).

> Data-driven тест з БД (`FormatDatabaseTests`) потребує MS SQL Server. На Mac
> його можна підняти в Docker (`mcr.microsoft.com/azure-sql-edge`), але для здачі
> це роблять на Windows у лабораторії/ВМ.

## GitHub

Репозиторій: `https://github.com/<username>/Calculator_Lab1_Var21`  <!-- замінити на своє посилання -->
