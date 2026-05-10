# Switcher

Switcher - маленькое Windows-приложение в трее, которое исправляет текст, набранный не в той русской/английской раскладке.

## Горячие клавиши

- `Ctrl+Alt+Space`: автоопределение и замена выделенного текста в активном приложении.
- `Ctrl+Alt+R`: принудительно перевести выделенный текст из английских клавиш в русские буквы.
- `Ctrl+Alt+E`: принудительно перевести выделенный текст из русских букв в английские клавиши.

В меню трея также есть команды для конвертации только буфера обмена.
Горячие клавиши, автозапуск, историю и сообщения после перекодировки можно изменить через `Настройки...` в меню трея. Настройки сохраняются в `%AppData%\Switcher\settings.json`.

## История

Пункт `История...` в меню трея открывает последние перекодировки. Из окна истории можно скопировать исходный текст, результат или очистить историю. История хранится локально в `%AppData%\Switcher\history.json`.

## Запуск

```powershell
dotnet run --project src\Switcher.App\Switcher.App.csproj
```

После сборки можно запускать готовый exe:

```powershell
src\Switcher.App\bin\Debug\net7.0-windows\Switcher.App.exe
```

## Проверка ядра конвертации

```powershell
dotnet run --project tests\Switcher.Tests\Switcher.Tests.csproj
```

## Установка

Собрать portable-пакет:

```powershell
.\scripts\publish.ps1
```

Скрипт очищает `dist\Switcher`, публикует свежий exe и создает `dist\Switcher.zip`.

Установить в `%LocalAppData%\Programs\Switcher` и создать ярлык в Start Menu:

```powershell
.\scripts\install.ps1
```

По умолчанию установка пересобирает свежий portable-пакет. Чтобы поставить уже существующий билд из `dist\Switcher`, используйте:

```powershell
.\scripts\install.ps1 -UseExistingBuild
```

Установить и сразу включить автозапуск:

```powershell
.\scripts\install.ps1 -EnableAutostart
```

Удалить установленную копию:

```powershell
.\scripts\uninstall.ps1
```

## Как это работает

Приложение хранит физическую карту стандартных раскладок Russian JCUKEN и English QWERTY. Когда срабатывает горячая клавиша, Switcher копирует текущее выделение, перекодирует символы, вставляет исправленный текст обратно и восстанавливает прежнее содержимое буфера обмена.
