# reCon — Telegram PC Controller

Control your Windows PC remotely via Telegram with a beautiful multilingual interface. Take screenshots, manage processes, control power, and much more — all from your smartphone!

## 📦 Installation

### Requirements
- Windows 10 / 11
- .NET SDK 9.0+ (download: https://dotnet.microsoft.com/download)
- Telegram account

### Step 1: Clone the repository
```bash
git clone https://github.com/YOUR_USERNAME/reCon.git
cd reCon
```

### Step 2: Install NuGet packages
Open terminal in the project folder and run:
```bash
dotnet add package Telegram.Bot --version 20.0.0
dotnet add package SkiaSharp --version 2.88.8
dotnet restore
```

### Step 3: Configure credentials
Open `Program.cs` and replace placeholders at the bottom:
```csharp
private const string BOT_TOKEN = "YOUR_BOT_TOKEN_HERE"; // ← Get from @BotFather
private const long ALLOWED_USER_ID = 000000000L;         // ← Get from @userinfobot
```

**How to get these values:**
1. Message [@BotFather](https://t.me/BotFather) in Telegram → `/newbot` → follow the instructions → copy the token
2. Message [@userinfobot](https://t.me/userinfobot) → copy your ID

### Step 4: Run the bot
```bash
dotnet run
```

Then open Telegram and send `/start` to your bot.

---

## ✨ Features

### 📸 Screenshots
- Instant screenshot of all monitors
- Screenshot of a specific monitor
- High-quality images via SkiaSharp

### 🎮 Remote Control
- **Power Management:** Sleep, Lock, Logout, Restart, Shutdown (with scheduling support)
- **Monitor Control:** Turn off/on monitors, monitor timer, multi-monitor list
- **Volume Control:** Mute, Increase/Decrease volume
- **Task Manager:** View top processes, kill processes by name
- **Clipboard Sync:** Copy text from your phone to your PC's clipboard
- **App Launcher:** Launch applications by name or path
- **File Receiver:** Send files and URLs to your PC directly from Telegram

### 🌐 Network & Security
- **Geolocation:** Determine PC location by IP (via ipwho.is)
- **PC Finder:** Play a sound to physically locate your computer in the room
- **Single-user access:** Only your Telegram ID can control the PC

### 🎵 Easter Egg
- **Last Christmas 🎄:** Built-in New Year's easter egg — just ask the bot to play music!

### 🌍 Multi-language support
- **Russian / English**
- Language selection persists across restarts
- All settings are saved in `settings.json` for subsequent launches

### 🔒 Privacy and security
- **Single-user access:** Only your Telegram ID can control your PC
- **No cloud storage:** All data remains on your local computer
- **No background telemetry:** Zero data collection

---

## 🚨 Troubleshooting

**Exception during making request**
Check your internet connection → verify VPN is active → restart the bot

**Screenshots are black**
This can happen on virtual machines without proper video drivers → install Guest Additions (VirtualBox) or VMware Tools (VMware)

**Volume/Monitor control doesn't work**
These features use Windows API and require appropriate permissions → run the bot as administrator

**NuGet packages not restored**
Run: `dotnet restore` → restart the bot

**Bot doesn't start**
Check your bot token is correct (no extra spaces) → make sure only one instance of the bot is running (Telegram allows only one connection per token)

**Required Windows Components**
Make sure the following Windows components are enabled:
- PowerShell 5.1+ (enabled by default)
- Windows Management Instrumentation (WMI) (for system information)
- Location Services (for geolocation)

💡 *How to enable WMI:* Control Panel → Programs → Turn Windows features on or off → Check "Windows Management Instrumentation (WMI)"

---

## 🌍 Localization support

The bot supports two languages with a fully translated interface: Russian and English.

**Change the language at any time:**
1. Open the bot menu
2. Click 🌐 Language
3. Select your preferred language
4. The settings will be saved immediately in `settings.json`

---

## 🙏 Required components

- **Telegram.Bot** - Framework for Telegram bots (install: `dotnet add package Telegram.Bot --version 20.0.0`)
- **SkiaSharp** - Cross-platform 2D graphics for screenshots (install: `dotnet add package SkiaSharp --version 2.88.8`)
- **.NET SDK 9.0+** - Runtime and development kit (download: https://dotnet.microsoft.com/download)
- **Windows API** - user32.dll, gdi32.dll, powrprof.dll, winmm.dll (included in Windows)
- **ipwho.is** - Geolocation service (free, no API key required)
- **@BotFather & @userinfobot** - Telegram bot infrastructure

---

## 📄 License

MIT License — feel free to use, modify, and distribute.

**Made with ❤️ and C#**

---
---

# reCon — Удалённое управление ПК через Telegram

Управляйте своим ПК с Windows удаленно через Telegram с красивым многоязычным интерфейсом. Делайте скриншоты, управляйте процессами, контролируйте питание и многое другое — всё с вашего смартфона!

## 📦 Установка

### Требования
- Windows 10 / 11
- .NET SDK 9.0+ (скачать: https://dotnet.microsoft.com/download)
- Telegram-аккаунт

### Шаг 1: Клонируйте репозиторий
```bash
git clone https://github.com/YOUR_USERNAME/reCon.git
cd reCon
```

### Шаг 2: Установите пакеты NuGet
Откройте терминал в папке проекта и выполните:
```bash
dotnet add package Telegram.Bot --version 20.0.0
dotnet add package SkiaSharp --version 2.88.8
dotnet restore
```

### Шаг 3: Настройте доступы
Откройте `Program.cs` и замените плейсхолдеры в конце файла:
```csharp
private const string BOT_TOKEN = "YOUR_BOT_TOKEN_HERE"; // ← Получите у @BotFather
private const long ALLOWED_USER_ID = 000000000L;         // ← Получите у @userinfobot
```

**Как получить эти значения:**
1. Напишите [@BotFather](https://t.me/BotFather) в Telegram → `/newbot` → следуйте инструкциям → скопируйте токен
2. Напишите [@userinfobot](https://t.me/userinfobot) → скопируйте ваш ID

### Шаг 4: Запустите бота
```bash
dotnet run
```

Затем откройте Telegram и отправьте `/start` вашему боту.

---

## ✨ Возможности

### 📸 Скриншоты
- Мгновенный скриншот всех мониторов
- Скриншот конкретного монитора
- Высокое качество изображений благодаря SkiaSharp

### 🎮 Удалённое управление
- **Управление питанием:** Сон, Блокировка, Выход из системы, Перезагрузка, Выключение (с поддержкой планирования)
- **Управление мониторами:** Выключение/включение мониторов, таймер монитора, список мониторов
- **Управление громкостью:** Вкл/выкл звук, увеличение/уменьшение громкости
- **Диспетчер задач:** Просмотр топ-процессов, завершение процессов по имени
- **Синхронизация буфера обмена:** Копирование текста с телефона в буфер ПК
- **Запуск приложений:** Запуск программ по имени или пути
- **Приём файлов:** Отправка файлов и URL на ПК прямо из Telegram

### 🌐 Сеть и безопасность
- **Геолокация:** Определение местоположения ПК по IP (через ipwho.is)
- **Поиск ПК:** Воспроизведение звукового сигнала для физического поиска компьютера в комнате
- **Доступ только для одного пользователя:** Только ваш Telegram ID может управлять ПК

### 🎵 Пасхалка
- **Last Christmas 🎄:** Встроенная новогодняя пасхалка — просто попросите бота включить музыку!

### 🌍 Поддержка нескольких языков
- **Русский / English**
- Выбор языка сохраняется между перезапусками
- Все настройки сохраняются в `settings.json` для последующих запусков

### 🔒 Приватность и безопасность
- **Доступ только для одного пользователя:** Только ваш Telegram ID может управлять ПК
- **Нет облачного хранения:** Все данные остаются на вашем локальном компьютере
- **Нет фоновой телеметрии:** Нулевой сбор данных

---

## 🚨 Устранение неполадок

**Exception during making request / Ошибка запроса**
Проверьте подключение к интернету → убедитесь, что VPN активен → перезапустите бота

**Скриншоты чёрные**
Это может происходить на виртуальных машинах без правильных видеодрайверов → установите Guest Additions (VirtualBox) или VMware Tools (VMware)

**Управление громкостью/монитором не работает**
Эти функции используют Windows API и требуют соответствующих разрешений → запустите бота от имени администратора

**Пакеты NuGet не восстановлены**
Выполните: `dotnet restore` → перезапустите бота

**Бот не запускается**
Убедитесь, что токен бота указан правильно (без лишних пробелов) → убедитесь, что запущен только один экземпляр бота (Telegram разрешает только одно подключение на токен)

**Требуемые компоненты Windows**
Убедитесь, что включены следующие компоненты Windows:
- PowerShell 5.1+ (включен по умолчанию)
- Среда управления Windows (WMI) (для информации о системе)
- Службы определения местоположения (для функции геолокации)

💡 *Как включить WMI:* Панель управления → Программы → Включение или отключение компонентов Windows → Отметьте "Среда управления Windows (WMI)"

---

## 🌍 Поддержка локализации

Бот поддерживает два языка с полным переводом интерфейса: Русский и Английский.

**Изменить язык в любое время:**
1. Откройте меню бота
2. Нажмите 🌐 Язык / 🌐 Language
3. Выберите предпочитаемый язык
4. Настройки сохранятся немедленно в `settings.json`

---

## 🙏 Необходимые компоненты

- **Telegram.Bot** - Фреймворк для Telegram ботов (установить: `dotnet add package Telegram.Bot --version 20.0.0`)
- **SkiaSharp** - Кроссплатформенная 2D-графика для скриншотов (установить: `dotnet add package SkiaSharp --version 2.88.8`)
- **.NET SDK 9.0+** - Среда выполнения и набор разработчика (скачать: https://dotnet.microsoft.com/download)
- **Windows API** - user32.dll, gdi32.dll, powrprof.dll, winmm.dll (встроены в Windows)
- **ipwho.is** - Сервис геолокации (бесплатно, без API-ключа)
- **@BotFather & @userinfobot** - Инфраструктура ботов Telegram

---

## 📄 Лицензия

MIT License — используйте, изменяйте и распространяйте свободно.

**Сделано с ❤️ и C#**
