# Анализатор сетевых подключений

Учебное desktop-приложение на `C#` и `Avalonia UI`, выполненное по заданию из практической работы по дисциплине "Программирование корпоративных систем".

Проект переведен на `Avalonia`, чтобы приложение запускалось на macOS, Windows и Linux без `Xcode`.

## Что реализовано

- отображение списка всех сетевых интерфейсов компьютера;
- вывод информации по выбранному интерфейсу:
  - название;
  - описание;
  - тип интерфейса;
  - состояние подключения;
  - скорость соединения;
  - MAC-адрес;
  - IP-адрес;
  - маска подсети;
  - шлюз;
- поле для ввода URL/URI;
- разбор введенного URL/URI на компоненты:
  - схема;
  - host;
  - port;
  - путь;
  - параметры запроса;
  - фрагмент;
- проверка доступности хоста через `Ping`;
- получение DNS-информации;
- определение типа IP-адреса:
  - локальный;
  - публичный;
  - loopback;
  - multicast;
  - APIPA / link-local;
- сохранение истории последних проверенных URL.

## Технологии

- C#
- .NET 10
- Avalonia UI 11
- `System.Net.NetworkInformation`
- `System.Uri`
- `System.Net.Dns`

## Структура проекта

- `App.axaml`, `App.axaml.cs` — инициализация Avalonia-приложения;
- `Program.cs` — точка входа desktop-приложения;
- `MainWindow.axaml` — интерфейс приложения;
- `MainWindow.axaml.cs` — обработка действий пользователя;
- `Services/NetworkAnalyzerService.cs` — логика анализа сети и URL;
- `Services/UrlAnalysisResult.cs` — результат анализа URL;
- `Models/InterfaceInfo.cs` — модель сетевого интерфейса;
- `Models/UrlHistoryEntry.cs` — модель записи истории.

## Как запустить

Восстановить зависимости:

```bash
dotnet restore AnalyzatorSetevyhPodklyucheniy.csproj --ignore-failed-sources
```

Собрать проект:

```bash
dotnet build AnalyzatorSetevyhPodklyucheniy.csproj
```

Запустить приложение:

```bash
dotnet run --project AnalyzatorSetevyhPodklyucheniy.csproj
```

## Пример сценария проверки

1. Запустить приложение.
2. Выбрать любой сетевой интерфейс из списка.
3. Проверить, что отображаются IP-адрес, маска подсети, MAC-адрес, статус и скорость.
4. Ввести URL, например:

```text
https://learn.microsoft.com/dotnet/api/system.uri?view=net-8.0#examples
```

5. Нажать кнопку "Анализировать".
6. Проверить, что появились:
   - схема;
   - host;
   - port;
   - путь;
   - query string;
   - fragment;
   - DNS-информация;
   - результат `Ping`;
   - тип адреса.
7. Убедиться, что запись добавилась в историю.

## Статус проверки

- `dotnet restore` выполнен успешно;
- `dotnet build` выполнен успешно;
- проект больше не зависит от `Xcode` и `Mac Catalyst`.
