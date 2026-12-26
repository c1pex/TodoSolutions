# Todo.Core — .NET-библиотека с CI/CD и публикацией в GitHub Packages

Практическая работа №3 по МДК 02.02 «Инструментальные средства разработки программного обеспечения».
Простая библиотека управления списком задач на **.NET 8.0** с unit-тестами **xUnit**, JSON-персистенцией и автоматизированным CI/CD через **GitHub Actions** (сборка, тестирование, упаковка и публикация NuGet-пакета в **GitHub Packages**).

## Структура решения

```text
TodoSolution/
├── .github/
│   └── workflows/
│       ├── ci.yml                  # CI: restore, build, test, pack
│       └── publish-package.yml     # CD: публикация .nupkg в GitHub Packages
├── Todo.Core/
│   ├── Todo.Core.csproj            # Метаданные NuGet-пакета (v0.2.0)
│   ├── TodoItem.cs                 # Модель задачи (Id, Title, IsDone)
│   └── TodoList.cs                 # Управление списком задач и JSON Save/Load
├── Todo.Core.Tests/
│   ├── Todo.Core.Tests.csproj      # Проект unit-тестов (xUnit)
│   ├── TodoListTests.cs            # Тесты основных операций TodoItem/TodoList
│   └── TodoListPersistenceTests.cs # Тесты сохранения и загрузки в JSON
├── .gitignore
├── README.md
└── TodoSolution.sln
```

## Возможности библиотеки

- **`TodoItem`**:
  - свойства `Id` (`Guid`), `Title` (`string`), `IsDone` (`bool`);
  - валидация заголовка в конструкторе и `Rename(string newTitle)`;
  - методы `MarkDone()`, `MarkUndone()`, `Rename(string newTitle)`.
- **`TodoList`**:
  - `Add(string title)` — добавление задачи (с `Trim()`);
  - `Remove(Guid id)` — удаление задачи по идентификатору;
  - `Find(string substring)` — поиск без учёта регистра;
  - `Items` (`IReadOnlyList<TodoItem>`) и `Count`;
  - `Save(string path)` / `Load(string path)` — сохранение и загрузка списка в формате JSON (`System.Text.Json`).

## Пример использования

```csharp
using Todo.Core;

var list = new TodoList();

var milk = list.Add("Buy milk");
var task = list.Add("Configure CI/CD");
task.MarkDone();

// Поиск
var found = list.Find("buy").ToList();

// Сохранение в JSON
list.Save("todos.json");

// Загрузка из JSON
var restored = new TodoList();
restored.Load("todos.json");
```

## Локальная сборка, тесты и упаковка

Требуется установленный **.NET SDK 8.0** или выше.

```bash
dotnet restore
dotnet build --no-restore -c Release
dotnet test --no-build -c Release --verbosity normal
dotnet pack Todo.Core/Todo.Core.csproj -c Release -o ./artifacts
```

После выполнения `dotnet pack` пакет появится в каталоге `./artifacts/Todo.Core.0.2.0.nupkg`.

## Подключение пакета из GitHub Packages (NuGet)

### Вариант 1: через Visual Studio

1. Откройте **Tools → Options → NuGet Package Manager → Package Sources**.
2. Добавьте новый источник:
   - **Name**: `GitHubPackages`
   - **Source**: `https://nuget.pkg.github.com/<OWNER>/index.json`
3. При установке пакета (для приватного репозитория) укажите:
   - **Username**: ваш логин GitHub (`GITHUB_ACTOR`);
   - **Password**: Personal Access Token (PAT) с правом `read:packages`.
4. Откройте **Manage NuGet Packages → Browse**, выберите источник `GitHubPackages` и установите `Todo.Core`.

### Вариант 2: через .NET CLI

```bash
dotnet nuget add source "https://nuget.pkg.github.com/<OWNER>/index.json" \
  --name github \
  --username <GITHUB_USERNAME> \
  --password <GITHUB_PAT> \
  --store-password-in-clear-text

dotnet add package Todo.Core --version 0.2.0 --source github
```

## CI/CD workflows (GitHub Actions)

1. **[`.github/workflows/ci.yml`](.github/workflows/ci.yml)** — `CI / Build & Test`:
   - запускается при `push` и `pull_request` в ветку `main`;
   - устанавливает .NET SDK `8.0.x`, кэширует `~/.nuget/packages`;
   - выполняет `dotnet restore`, `dotnet build`, `dotnet test` и `dotnet pack` в `./artifacts`.
2. **[`.github/workflows/publish-package.yml`](.github/workflows/publish-package.yml)** — `Publish package to GitHub Packages`:
   - запускается через `workflow_run` только после **успешного** завершения `CI / Build & Test` на `push` в ветку `main`;
   - собирает пакет `Todo.Core` (`.nupkg`) и публикует его в GitHub Packages с помощью `secrets.GITHUB_TOKEN` и флага `--skip-duplicate`.

## Ссылки (заполнить после публикации на GitHub)

- Репозиторий: `https://github.com/<OWNER>/<REPO>`
- GitHub Actions: `https://github.com/<OWNER>/<REPO>/actions`
- GitHub Packages: `https://github.com/<OWNER>/<REPO>/packages`
