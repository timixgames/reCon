using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.NetworkInformation;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using Telegram.Bot;
using Telegram.Bot.Polling;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.ReplyMarkups;

namespace reCon
{
    public class BotSettings
    {
        public string Language { get; set; }

        public BotSettings()
        {
            Language = "en";
        }
    }

    public static class SettingsManager
    {
        private static readonly string SettingsDir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "reCon");
        private static readonly string SettingsFilePath = Path.Combine(SettingsDir, "settings.json");

        public static BotSettings LoadOrCreate()
        {
            if (!Directory.Exists(SettingsDir))
                Directory.CreateDirectory(SettingsDir);

            if (System.IO.File.Exists(SettingsFilePath))
            {
                try
                {
                    string json = System.IO.File.ReadAllText(SettingsFilePath);
                    var settings = JsonSerializer.Deserialize<BotSettings>(json);

                    if (settings == null || string.IsNullOrEmpty(settings.Language))
                    {
                        settings = new BotSettings();
                        Save(settings);
                    }
                    return settings;
                }
                catch
                {
                    return new BotSettings();
                }
            }
            else
            {
                var settings = new BotSettings();
                Save(settings);
                return settings;
            }
        }

        public static void Save(BotSettings settings)
        {
            try
            {
                var options = new JsonSerializerOptions { WriteIndented = true };
                System.IO.File.WriteAllText(SettingsFilePath, JsonSerializer.Serialize(settings, options));
            }
            catch { }
        }
    }

    public static class Localization
    {
        private static readonly Dictionary<string, Dictionary<string, string>> Texts = new()
        {
            ["ru"] = new Dictionary<string, string>
            {
                ["btn_reboot"] = "Перезагрузка",
                ["btn_shutdown"] = "Выключить",
                ["btn_cancel"] = "Отмена выключения",
                ["btn_status"] = "Статус",
                ["btn_specs"] = "🖥️ Характеристики ПК",
                ["btn_language"] = "Язык",
                ["btn_help"] = "Помощь",
                ["btn_all_features"] = "📚 Все функции",
                ["btn_lock"] = "Блокировка",
                ["btn_sleep"] = "Спящий режим",
                ["btn_logoff"] = "Выход",
                ["btn_vol_plus"] = "Громкость +",
                ["btn_vol_minus"] = "Громкость -",
                ["btn_mute"] = "Без звука",
                ["btn_screenshot"] = "Скриншот",
                ["btn_monitor_shot"] = "📸 Скриншот монитора",
                ["btn_clipboard"] = "📋 Скопировать на ПК",
                ["btn_run_app"] = "Запустить приложение",
                ["btn_location"] = "🌍 Локация",
                ["btn_stop"] = "Остановить бота",
                ["btn_now"] = "Сейчас",
                ["btn_later"] = "Позже",
                ["btn_cancel_input"] = "Отмена",
                ["btn_ru"] = "Русский",
                ["btn_en"] = "English",
                ["btn_back"] = "Назад",
                ["btn_find_pc_inline"] = "🔍 Найти ПК (Звук)",
                ["btn_stop_find_pc"] = "🛑 Остановить звук",
                ["btn_processes"] = "🗑️ Диспетчер задач",
                ["btn_monitor_off"] = "🖥️ Выкл. монитор",
                ["btn_monitor_on"] = "🖥️ Вкл. монитор",
                ["btn_monitor_off_timed"] = "⏱️ Выкл. на время",
                ["btn_monitor_list"] = "📺 Список мониторов",
                ["btn_music"] = "🎵 Послушать музыку",
                ["btn_listen_rick"] = "🎧 Послушать",

                ["msg_bot_started"] = "✅ *Бот reCon успешно запущен!*\n\n🖥️ ПК: `{0}`\n⏰ Время: `{1}`\n🌐 Язык: `{2}`\n\nИспользуй кнопки ниже для управления.",
                ["msg_shutdown_confirm"] = "Когда выключить компьютер?",
                ["msg_reboot_confirm"] = "Когда перезагрузить компьютер?",
                ["msg_logoff_confirm"] = "Когда выполнить выход из системы?",
                ["msg_sleep_confirm"] = "Когда перевести компьютер в спящий режим?",
                ["msg_lock_confirm"] = "Когда заблокировать рабочий стол?",
                ["msg_time_prompt"] = "Введите время в формате ЧЧ:ММ:СС\n(пример: 01:30:00 = 1 час 30 минут)",
                ["msg_invalid_time"] = "Неверный формат времени. Используйте ЧЧ:ММ:СС",
                ["msg_shutdown_now"] = "Выполняю выключение СЕЙЧАС...",
                ["msg_reboot_now"] = "Выполняю перезагрузку СЕЙЧАС...",
                ["msg_logoff_now"] = "Выполняю выход СЕЙЧАС...",
                ["msg_sleep_now"] = "Переводю компьютер в спящий режим СЕЙЧАС...",
                ["msg_lock_now"] = "Блокирую рабочий стол СЕЙЧАС...",
                ["msg_shutdown_later"] = "Компьютер будет выключен через {0}.",
                ["msg_reboot_later"] = "Компьютер будет перезагружен через {0}.",
                ["msg_logoff_later"] = "Выход из системы будет выполнен через {0}.",
                ["msg_sleep_later"] = "Компьютер будет переведён в спящий режим через {0}.",
                ["msg_lock_later"] = "Рабочий стол будет заблокирован через {0}.",
                ["msg_cancel"] = "Отменяю запланированное действие...",
                ["msg_cancel_success"] = "Действие отменено!",
                ["msg_no_scheduled"] = "Нет запланированных действий.",
                ["msg_vol_changed"] = "🔊 Громкость изменена.",
                ["msg_mute"] = "🔇 Звук переключён.",
                ["msg_help"] = "Бот reCon для управления ПК запущен. Используйте кнопки ниже.",
                ["msg_all_features"] = "📚 *Все функции бота reCon:*\n\n" +
                    "🔌 *Управление питанием:*\n" +
                    "• Выключить / Перезагрузка / Выход\n" +
                    "• Спящий режим / Блокировка\n" +
                    "• Отмена выключения\n\n" +
                    "🔊 *Громкость:*\n" +
                    "• Громкость + / - / Без звука\n\n" +
                    "📸 *Медиа:*\n" +
                    "• Скриншот всех мониторов\n" +
                    "• Скриншот конкретного монитора\n" +
                    "• Скопировать текст на ПК (буфер обмена)\n\n" +
                    "🚀 *Приложения:*\n" +
                    "• Запустить приложение по имени или пути\n\n" +
                    "🌍 *Информация:*\n" +
                    "• Статус системы (uptime, ОС)\n" +
                    "• Полные характеристики ПК (CPU, RAM, GPU, диски)\n" +
                    "• Геолокация по IP\n" +
                    "• 🔍 Найти ПК (звуковой сигнал 1 мин)\n\n" +
                    "🗑️ *Диспетчер задач:*\n" +
                    "• Просмотр топ-5 процессов по RAM\n" +
                    "• Завершение процессов по имени\n\n" +
                    "🖥️ *Мониторы:*\n" +
                    "• Выключение всех мониторов\n" +
                    "• Включение всех мониторов\n" +
                    "• Выключение на заданное время\n" +
                    "• Список мониторов со скриншотом каждого\n\n" +
                    "🎵 *Пасхалка:*\n" +
                    "• Новогодняя песня 🎄\n\n" +
                    "📎 *Файлы:*\n" +
                    "• Отправьте любой файл — он откроется на ПК\n\n" +
                    "🔗 *Ссылки:*\n" +
                    "• Отправьте ссылку — она откроется в браузере\n\n" +
                    "⚙️ *Настройки:*\n" +
                    "• Язык (RU/EN)\n" +
                    "• Остановить бота",
                ["msg_lang_prompt"] = "Выберите язык:",
                ["msg_lang_changed_ru"] = "Язык изменён на Русский.",
                ["msg_lang_changed_en"] = "Language changed to English.",
                ["msg_unknown"] = "Неизвестная команда. Используйте меню.",
                ["msg_clipboard_prompt"] = "📋 Введите текст, который нужно скопировать в буфер обмена на ПК:",
                ["msg_clipboard_success"] = "✅ Текст скопирован в буфер обмена на ПК!",
                ["msg_clipboard_error"] = "❌ Ошибка при копировании: {0}",
                ["msg_status_info"] = "🖥️ *Статус системы*\n\n⏱️ Бот работает: `{0}`\n💻 ОС: {1}",
                ["msg_screenshot_taking"] = "📸 Делаю скриншот всех мониторов...",
                ["msg_screenshot_done"] = "✅ Скриншот готов! Мониторов: {0}",
                ["msg_screenshot_error"] = "❌ Ошибка при создании скриншота: {0}",
                ["msg_run_app_prompt"] = "Введите имя программы или полный путь (например: `notepad` или `C:\\Games\\game.exe`):",
                ["msg_run_app_success"] = "✅ Программа `{0}` успешно запущена.",
                ["msg_run_app_error"] = "❌ Не удалось запустить: {0}",
                ["msg_location_fetching"] = "📡 Определяю местоположение...",
                ["msg_location_result"] = "🌍 *Геолокация ПК*\n\n📍 Город: `{0}`\n🗺️ Регион: `{1}`\n🏳️ Страна: `{2}`\n🌐 IP: `{3}`",
                ["msg_location_error"] = "❌ Не удалось определить местоположение: {0}",
                ["msg_vpn_warning"] = "⚠️ _Примечание:_ Если включён VPN, местоположение может быть неточным (показывает сервер VPN).",
                ["msg_file_received"] = "📎 Получен файл: `{0}`\n💾 Размер: {1} байт\n\nОткрываю на ПК...",
                ["msg_file_opened"] = "✅ Файл открыт на ПК.",
                ["msg_file_open_error"] = "❌ Не удалось открыть файл: {0}",
                ["msg_file_save_error"] = "❌ Ошибка сохранения файла: {0}",
                ["msg_specs_loading"] = "🔍 Собираю информацию о системе...",
                ["msg_specs_title"] = "🖥️ *Характеристики ПК*\n\n",
                ["msg_specs_cpu"] = "🧠 *Процессор:*\n`{0}`\nЯдер: `{1}` | Потоков: `{2}`\n\n",
                ["msg_specs_ram"] = "💾 *Оперативная память:*\nВсего: `{0}`\nСвободно: `{1}`\n\n",
                ["msg_specs_gpu"] = "🎮 *Видеокарта:*\n`{0}`\nПамять: `{1}`\n\n",
                ["msg_specs_disks"] = "💿 *Диски:*\n{0}\n\n",
                ["msg_specs_os"] = "⚙️ *Операционная система:*\n`{0}`\nАрхитектура: `{1}`\n\n",
                ["msg_specs_network"] = "🌐 *Сеть:*\nИмя ПК: `{0}`\nIP: `{1}`\n\n",
                ["msg_specs_motherboard"] = "🔧 *Материнская плата:*\n`{0}`\n\n",
                ["msg_specs_error"] = "❌ Ошибка получения характеристик: {0}",
                ["msg_notification_title"] = "Сообщение из Telegram",
                ["msg_notification_text"] = "Получено сообщение:\n\n{0}",
                ["msg_link_opened"] = "🌐 Ссылка открыта в браузере:\n`{0}`",
                ["msg_link_error"] = "❌ Не удалось открыть ссылку: {0}",
                ["msg_find_pc_triggered"] = "🚨 *ВНИМАНИЕ!* На компьютере запущен звуковой сигнал (1 минута) и показано уведомление, чтобы вы могли его найти!\n\nИспользуйте кнопку ниже, чтобы остановить звук.",
                ["msg_find_pc_stopped"] = "🔇 *Звук поиска остановлен.*\n\nМожно запустить его снова при необходимости.",
                ["msg_processes_title"] = "🗑️ *Топ-5 процессов по RAM:*\n\n`{0}`\n\n💡 Чтобы убить процесс, отправьте его имя (например: `chrome` или `spotify`) или нажмите *Отмена*.",
                ["msg_kill_success"] = "✅ Процесс `{0}` успешно завершен.",
                ["msg_kill_error"] = "❌ Не удалось завершить процесс `{0}`. Возможно, он не запущен или требует прав администратора.",
                ["msg_monitor_off"] = "🖥️ Мониторы выключены. Для включения просто пошевелите мышью или нажмите любую клавишу на ПК.",
                ["msg_monitor_on"] = "🖥️ Мониторы разбужены.",
                ["msg_monitor_timed_prompt"] = "⏱️ На сколько минут выключить мониторы?\nВведите число (например: `5` для 5 минут).\n\n💡 Если пошевелите мышью раньше — мониторы включатся сами.",
                ["msg_monitor_timed_invalid"] = "❌ Введите число от 1 до 60 минут.",
                ["msg_monitor_timed_started"] = "🖥️ Мониторы выключены на *{0} минут*. Автопробуждение через таймер.",
                ["msg_monitor_timed_wakeup"] = "⏰ Прошло {0} минут. Мониторы разбужены таймером.",
                ["msg_monitor_list_inline"] = "📺 *Подключённые мониторы:*\n\n{0}\n\n💡 Используйте кнопку под каждым монитором для скриншота. Для выключения/включения всех мониторов используйте главное меню.",
                ["msg_monitor_list_empty"] = "❌ Не удалось получить список мониторов.",
                ["msg_monitor_off_single"] = "✅ Монитор *{0}* выключен.",
                ["msg_monitor_on_single"] = "✅ Монитор *{0}* включён.",
                ["msg_monitor_shot_taking"] = "📸 Делаю скриншот монитора *{0}*...",
                ["msg_monitor_shot_done"] = "✅ Скриншот монитора *{0}* готов!",
                ["msg_monitor_shot_error"] = "❌ Не удалось сделать скриншот монитора: {0}",
                ["msg_monitor_action_error"] = "❌ Ошибка управления монитором: {0}",
                ["msg_music_ask"] = "Какая песня тебе нравится больше всего?\n\nОтвет напиши в формате: **автор или группа - название песни**\n\nНапример: `Linkin Park - Numb`",
                ["msg_music_response"] = "🎵 *{0}* от *{1}*, конечно, шикарная, спору нет.\n\nНо я тебе предлагаю послушать эту классную новогоднюю песню. Как тебе?",
                ["msg_music_final"] = "🎄 *С наступающим Новым годом!* 🎅\n\nПусть этот год будет таким же классным, как твой код! 🥂"
            },
            ["en"] = new Dictionary<string, string>
            {
                ["btn_reboot"] = "Reboot",
                ["btn_shutdown"] = "Shutdown",
                ["btn_cancel"] = "Cancel shutdown",
                ["btn_status"] = "Status",
                ["btn_specs"] = "🖥️ PC Specs",
                ["btn_language"] = "Language",
                ["btn_help"] = "Help",
                ["btn_all_features"] = "📚 All Features",
                ["btn_lock"] = "Lock",
                ["btn_sleep"] = "Sleep",
                ["btn_logoff"] = "Logoff",
                ["btn_vol_plus"] = "Vol+",
                ["btn_vol_minus"] = "Vol-",
                ["btn_mute"] = "Mute",
                ["btn_screenshot"] = "Screenshot",
                ["btn_monitor_shot"] = "📸 Monitor Screenshot",
                ["btn_clipboard"] = "📋 Copy to PC",
                ["btn_run_app"] = "Run App",
                ["btn_location"] = "🌍 Location",
                ["btn_stop"] = "Stop Bot",
                ["btn_now"] = "Now",
                ["btn_later"] = "Later",
                ["btn_cancel_input"] = "Cancel",
                ["btn_ru"] = "Русский",
                ["btn_en"] = "English",
                ["btn_back"] = "Back",
                ["btn_find_pc_inline"] = "🔍 Find PC (Sound)",
                ["btn_stop_find_pc"] = "🛑 Stop Sound",
                ["btn_processes"] = "🗑️ Task Manager",
                ["btn_monitor_off"] = "🖥️ Monitor Off",
                ["btn_monitor_on"] = "🖥️ Monitor On",
                ["btn_monitor_off_timed"] = "⏱️ Timed Off",
                ["btn_monitor_list"] = "📺 Monitor List",
                ["btn_music"] = "🎵 Listen to music",
                ["btn_listen_rick"] = "🎧 Listen",

                ["msg_bot_started"] = "✅ *reCon Bot started successfully!*\n\n🖥️ PC: `{0}`\n⏰ Time: `{1}`\n🌐 Language: `{2}`\n\nUse the buttons below to control.",
                ["msg_shutdown_confirm"] = "When to shutdown the computer?",
                ["msg_reboot_confirm"] = "When to reboot the computer?",
                ["msg_logoff_confirm"] = "When to logoff?",
                ["msg_sleep_confirm"] = "When to put computer to sleep?",
                ["msg_lock_confirm"] = "When to lock the workstation?",
                ["msg_time_prompt"] = "Enter time in HH:MM:SS format\n(example: 01:30:00 = 1 hour 30 minutes)",
                ["msg_invalid_time"] = "Invalid time format. Use HH:MM:SS",
                ["msg_shutdown_now"] = "Shutting down NOW...",
                ["msg_reboot_now"] = "Rebooting NOW...",
                ["msg_logoff_now"] = "Logging off NOW...",
                ["msg_sleep_now"] = "Putting computer to sleep NOW...",
                ["msg_lock_now"] = "Locking workstation NOW...",
                ["msg_shutdown_later"] = "Computer will shutdown in {0}.",
                ["msg_reboot_later"] = "Computer will reboot in {0}.",
                ["msg_logoff_later"] = "Logoff will be performed in {0}.",
                ["msg_sleep_later"] = "Computer will sleep in {0}.",
                ["msg_lock_later"] = "Workstation will be locked in {0}.",
                ["msg_cancel"] = "Canceling scheduled action...",
                ["msg_cancel_success"] = "Action canceled!",
                ["msg_no_scheduled"] = "No scheduled actions.",
                ["msg_vol_changed"] = "🔊 Volume changed.",
                ["msg_mute"] = "🔇 Sound toggled.",
                ["msg_help"] = "reCon PC Control Bot is running. Use the buttons below.",
                ["msg_all_features"] = "📚 *All reCon Bot Features:*\n\n" +
                    "🔌 *Power Control:*\n" +
                    "• Shutdown / Reboot / Logoff\n" +
                    "• Sleep / Lock\n" +
                    "• Cancel shutdown\n\n" +
                    "🔊 *Volume:*\n" +
                    "• Vol+ / Vol- / Mute\n\n" +
                    "📸 *Media:*\n" +
                    "• Screenshot of all monitors\n" +
                    "• Screenshot of specific monitor\n" +
                    "• Copy text to PC clipboard\n\n" +
                    "🚀 *Applications:*\n" +
                    "• Run app by name or path\n\n" +
                    "🌍 *Information:*\n" +
                    "• System status (uptime, OS)\n" +
                    "• Full PC specs (CPU, RAM, GPU, disks)\n" +
                    "• Geolocation by IP\n" +
                    "• 🔍 Find PC (sound signal 1 min)\n\n" +
                    "🗑️ *Task Manager:*\n" +
                    "• View top 5 processes by RAM\n" +
                    "• Kill processes by name\n\n" +
                    "🖥️ *Monitors:*\n" +
                    "• Turn off all monitors\n" +
                    "• Turn on all monitors\n" +
                    "• Turn off for a specified time\n" +
                    "• List of monitors with screenshot option\n\n" +
                    "🎵 *Easter Egg:*\n" +
                    "• New Year's song 🎄\n\n" +
                    "📎 *Files:*\n" +
                    "• Send any file — it will open on PC\n\n" +
                    "🔗 *Links:*\n" +
                    "• Send a link — it will open in the browser\n\n" +
                    "⚙️ *Settings:*\n" +
                    "• Language (RU/EN)\n" +
                    "• Stop bot",
                ["msg_lang_prompt"] = "Choose language:",
                ["msg_lang_changed_ru"] = "Язык изменён на Русский.",
                ["msg_lang_changed_en"] = "Language changed to English.",
                ["msg_unknown"] = "Unknown command. Please use the menu.",
                ["msg_clipboard_prompt"] = "📋 Enter text to copy to PC clipboard:",
                ["msg_clipboard_success"] = "✅ Text copied to PC clipboard!",
                ["msg_clipboard_error"] = "❌ Copy error: {0}",
                ["msg_status_info"] = "🖥️ *System Status*\n\n⏱️ Uptime: `{0}`\n💻 OS: {1}",
                ["msg_screenshot_taking"] = "📸 Taking screenshot of all monitors...",
                ["msg_screenshot_done"] = "✅ Screenshot ready! Monitors: {0}",
                ["msg_screenshot_error"] = "❌ Screenshot error: {0}",
                ["msg_run_app_prompt"] = "Enter the executable name or full path (e.g., `notepad` or `C:\\Games\\game.exe`):",
                ["msg_run_app_success"] = "✅ Program `{0}` launched successfully.",
                ["msg_run_app_error"] = "❌ Failed to launch: {0}",
                ["msg_location_fetching"] = "📡 Fetching location...",
                ["msg_location_result"] = "🌍 *PC Location*\n\n📍 City: `{0}`\n🗺️ Region: `{1}`\n🏳️ Country: `{2}`\n🌐 IP: `{3}`",
                ["msg_location_error"] = "❌ Failed to determine location: {0}",
                ["msg_vpn_warning"] = "⚠️ _Note:_ If VPN is enabled, location may be inaccurate (shows VPN server).",
                ["msg_file_received"] = "📎 File received: `{0}`\n💾 Size: {1} bytes\n\nOpening on PC...",
                ["msg_file_opened"] = "✅ File opened on PC.",
                ["msg_file_open_error"] = "❌ Failed to open file: {0}",
                ["msg_file_save_error"] = "❌ File save error: {0}",
                ["msg_specs_loading"] = "🔍 Gathering system info...",
                ["msg_specs_title"] = "🖥️ *PC Specifications*\n\n",
                ["msg_specs_cpu"] = "🧠 *CPU:*\n`{0}`\nCores: `{1}` | Threads: `{2}`\n\n",
                ["msg_specs_ram"] = "💾 *RAM:*\nTotal: `{0}`\nFree: `{1}`\n\n",
                ["msg_specs_gpu"] = "🎮 *GPU:*\n`{0}`\nMemory: `{1}`\n\n",
                ["msg_specs_disks"] = "💿 *Disks:*\n{0}\n\n",
                ["msg_specs_os"] = "⚙️ *OS:*\n`{0}`\nArchitecture: `{1}`\n\n",
                ["msg_specs_network"] = "🌐 *Network:*\nPC Name: `{0}`\nIP: `{1}`\n\n",
                ["msg_specs_motherboard"] = "🔧 *Motherboard:*\n`{0}`\n\n",
                ["msg_specs_error"] = "❌ Error getting specs: {0}",
                ["msg_notification_title"] = "Message from Telegram",
                ["msg_notification_text"] = "Received message:\n\n{0}",
                ["msg_link_opened"] = "🌐 Link opened in browser:\n`{0}`",
                ["msg_link_error"] = "❌ Failed to open link: {0}",
                ["msg_find_pc_triggered"] = "🚨 *ATTENTION!* A sound signal has been started on the computer (1 minute) and a notification is shown to help you find it!\n\nUse the button below to stop the sound.",
                ["msg_find_pc_stopped"] = "🔇 *Find PC sound stopped.*\n\nYou can restart it if needed.",
                ["msg_processes_title"] = "🗑️ *Top 5 processes by RAM:*\n\n`{0}`\n\n💡 To kill a process, send its name (e.g., `chrome` or `spotify`) or press *Cancel*.",
                ["msg_kill_success"] = "✅ Process `{0}` terminated successfully.",
                ["msg_kill_error"] = "❌ Failed to terminate process `{0}`. It may not be running or requires admin rights.",
                ["msg_monitor_off"] = "🖥️ Monitors turned off. Move mouse or press any key to wake them up.",
                ["msg_monitor_on"] = "🖥️ Monitors woke up.",
                ["msg_monitor_timed_prompt"] = "⏱️ For how many minutes to turn off monitors?\nEnter a number (e.g., `5` for 5 minutes).\n\n💡 If you move the mouse earlier — monitors will wake up themselves.",
                ["msg_monitor_timed_invalid"] = "❌ Enter a number from 1 to 60 minutes.",
                ["msg_monitor_timed_started"] = "🖥️ Monitors turned off for *{0} minutes*. Auto wake-up scheduled.",
                ["msg_monitor_timed_wakeup"] = "⏰ {0} minutes passed. Monitors woke up by timer.",
                ["msg_monitor_list_inline"] = "📺 *Connected monitors:*\n\n{0}\n\n💡 Use the button under each monitor for a screenshot. To turn off/on all monitors, use the main menu.",
                ["msg_monitor_list_empty"] = "❌ Failed to get monitor list.",
                ["msg_monitor_off_single"] = "✅ Monitor *{0}* turned off.",
                ["msg_monitor_on_single"] = "✅ Monitor *{0}* turned on.",
                ["msg_monitor_shot_taking"] = "📸 Taking screenshot of monitor *{0}*...",
                ["msg_monitor_shot_done"] = "✅ Screenshot of monitor *{0}* ready!",
                ["msg_monitor_shot_error"] = "❌ Failed to take monitor screenshot: {0}",
                ["msg_monitor_action_error"] = "❌ Monitor control error: {0}",
                ["msg_music_ask"] = "What's your favorite song?\n\nReply in format: **artist or band - song title**\n\nExample: `Linkin Park - Numb`",
                ["msg_music_response"] = "🎵 *{0}* by *{1}*, of course, is great, no doubt.\n\nBut I suggest you listen to this awesome New Year's song. What do you think?",
                ["msg_music_final"] = "🎄 *Happy New Year!* 🎅\n\nMay your year be as awesome as your code! 🥂"
            }
        };

        public static string Get(string key, string lang)
        {
            if (Texts.TryGetValue(lang, out var langDict) && langDict.TryGetValue(key, out var text))
                return text;
            if (Texts.TryGetValue("en", out var enDict) && enDict.TryGetValue(key, out var enText))
                return enText;
            return key;
        }
    }

    public static class ScreenshotManager
    {
        [DllImport("user32.dll")] private static extern int GetSystemMetrics(int nIndex);
        [DllImport("user32.dll")] private static extern bool EnumDisplayMonitors(IntPtr hdc, IntPtr lprcClip, MonitorEnumProc lpfnEnum, IntPtr dwData);
        private delegate bool MonitorEnumProc(IntPtr hMonitor, IntPtr hdcMonitor, IntPtr lprcMonitor, IntPtr dwData);
        private static int _monitorCount = 0;

        [DllImport("user32.dll")] private static extern IntPtr GetDC(IntPtr hWnd);
        [DllImport("gdi32.dll")] private static extern IntPtr CreateCompatibleDC(IntPtr hdc);
        [DllImport("gdi32.dll")] private static extern IntPtr CreateCompatibleBitmap(IntPtr hdc, int w, int h);
        [DllImport("gdi32.dll")] private static extern IntPtr SelectObject(IntPtr hdc, IntPtr obj);
        [DllImport("gdi32.dll")] private static extern bool BitBlt(IntPtr hdc, int x, int y, int w, int h, IntPtr hdcSrc, int xSrc, int ySrc, uint rop);
        [DllImport("gdi32.dll")] private static extern bool DeleteDC(IntPtr hdc);
        [DllImport("user32.dll")] private static extern int ReleaseDC(IntPtr hWnd, IntPtr hdc);
        [DllImport("gdi32.dll")] private static extern bool DeleteObject(IntPtr obj);
        [DllImport("gdi32.dll")] private static extern int GetDIBits(IntPtr hdc, IntPtr hbmp, uint start, uint cLines, IntPtr lpvBits, ref BITMAPINFO lpbmi, uint usage);

        private const uint SRCCOPY = 0x00CC0020;
        private const uint DIB_RGB_COLORS = 0;
        private const int SM_XVIRTUALSCREEN = 76;
        private const int SM_YVIRTUALSCREEN = 77;
        private const int SM_CXVIRTUALSCREEN = 78;
        private const int SM_CYVIRTUALSCREEN = 79;

        [StructLayout(LayoutKind.Sequential)]
        private struct BITMAPINFOHEADER
        {
            public uint biSize; public int biWidth; public int biHeight;
            public ushort biPlanes; public ushort biBitCount; public uint biCompression;
            public uint biSizeImage; public int biXPelsPerMeter; public int biYPelsPerMeter;
            public uint biClrUsed; public uint biClrImportant;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct BITMAPINFO { public BITMAPINFOHEADER bmiHeader; }

        public static int GetMonitorCount()
        {
            _monitorCount = 0;
            EnumDisplayMonitors(IntPtr.Zero, IntPtr.Zero, (h, hdc, r, d) => { _monitorCount++; return true; }, IntPtr.Zero);
            return _monitorCount;
        }

        public static async Task<string> CaptureAllScreensAsync()
        {
            string tempPath = Path.Combine(Path.GetTempPath(), $"reCon_screenshot_{DateTime.Now:yyyyMMdd_HHmmss}.png");
            IntPtr hBitmap = IntPtr.Zero;
            IntPtr pixels = IntPtr.Zero;

            try
            {
                int x = GetSystemMetrics(SM_XVIRTUALSCREEN);
                int y = GetSystemMetrics(SM_YVIRTUALSCREEN);
                int width = GetSystemMetrics(SM_CXVIRTUALSCREEN);
                int height = GetSystemMetrics(SM_CYVIRTUALSCREEN);

                if (width <= 0 || height <= 0) return null;

                IntPtr hdcSrc = GetDC(IntPtr.Zero);
                IntPtr hdcDest = CreateCompatibleDC(hdcSrc);
                hBitmap = CreateCompatibleBitmap(hdcSrc, width, height);
                IntPtr hOld = SelectObject(hdcDest, hBitmap);
                BitBlt(hdcDest, 0, 0, width, height, hdcSrc, x, y, SRCCOPY);
                SelectObject(hdcDest, hOld);
                DeleteDC(hdcDest);
                ReleaseDC(IntPtr.Zero, hdcSrc);

                var bmi = new BITMAPINFO();
                bmi.bmiHeader.biSize = (uint)Marshal.SizeOf<BITMAPINFOHEADER>();
                bmi.bmiHeader.biWidth = width;
                bmi.bmiHeader.biHeight = -height;
                bmi.bmiHeader.biPlanes = 1;
                bmi.bmiHeader.biBitCount = 32;
                bmi.bmiHeader.biCompression = 0;

                int totalSize = width * 4 * height;
                pixels = Marshal.AllocHGlobal(totalSize);

                IntPtr hdcTemp = GetDC(IntPtr.Zero);
                int result = GetDIBits(hdcTemp, hBitmap, 0, (uint)height, pixels, ref bmi, DIB_RGB_COLORS);
                ReleaseDC(IntPtr.Zero, hdcTemp);

                if (result == 0) return null;

                var info = new SkiaSharp.SKImageInfo(width, height, SkiaSharp.SKColorType.Bgra8888, SkiaSharp.SKAlphaType.Unpremul);
                using var skBitmap = new SkiaSharp.SKBitmap(info);
                IntPtr dstPixels = skBitmap.GetPixels();

                byte[] managedPixels = new byte[totalSize];
                Marshal.Copy(pixels, managedPixels, 0, totalSize);
                Marshal.Copy(managedPixels, 0, dstPixels, totalSize);

                using var image = SkiaSharp.SKImage.FromBitmap(skBitmap);
                using var data = image.Encode(SkiaSharp.SKEncodedImageFormat.Png, 100);
                using (var stream = System.IO.File.OpenWrite(tempPath))
                {
                    data.SaveTo(stream);
                }

                return tempPath;
            }
            catch
            {
                return null;
            }
            finally
            {
                if (pixels != IntPtr.Zero) Marshal.FreeHGlobal(pixels);
                if (hBitmap != IntPtr.Zero) DeleteObject(hBitmap);
            }
        }

        public static async Task<string> CaptureSpecificMonitorAsync(int monitorIndex)
        {
            string tempPath = Path.Combine(Path.GetTempPath(), $"reCon_monitor_{monitorIndex}_{DateTime.Now:yyyyMMdd_HHmmss}.png");
            IntPtr hBitmap = IntPtr.Zero;
            IntPtr pixels = IntPtr.Zero;

            try
            {
                var rects = MonitorManager.GetMonitorRects();
                if (monitorIndex < 1 || monitorIndex > rects.Count) return null;

                var rect = rects[monitorIndex - 1];
                int x = rect.X;
                int y = rect.Y;
                int width = rect.Width;
                int height = rect.Height;

                if (width <= 0 || height <= 0) return null;

                IntPtr hdcSrc = GetDC(IntPtr.Zero);
                IntPtr hdcDest = CreateCompatibleDC(hdcSrc);
                hBitmap = CreateCompatibleBitmap(hdcSrc, width, height);
                IntPtr hOld = SelectObject(hdcDest, hBitmap);
                BitBlt(hdcDest, 0, 0, width, height, hdcSrc, x, y, SRCCOPY);
                SelectObject(hdcDest, hOld);
                DeleteDC(hdcDest);
                ReleaseDC(IntPtr.Zero, hdcSrc);

                var bmi = new BITMAPINFO();
                bmi.bmiHeader.biSize = (uint)Marshal.SizeOf<BITMAPINFOHEADER>();
                bmi.bmiHeader.biWidth = width;
                bmi.bmiHeader.biHeight = -height;
                bmi.bmiHeader.biPlanes = 1;
                bmi.bmiHeader.biBitCount = 32;
                bmi.bmiHeader.biCompression = 0;

                int totalSize = width * 4 * height;
                pixels = Marshal.AllocHGlobal(totalSize);

                IntPtr hdcTemp = GetDC(IntPtr.Zero);
                int result = GetDIBits(hdcTemp, hBitmap, 0, (uint)height, pixels, ref bmi, DIB_RGB_COLORS);
                ReleaseDC(IntPtr.Zero, hdcTemp);

                if (result == 0) return null;

                var info = new SkiaSharp.SKImageInfo(width, height, SkiaSharp.SKColorType.Bgra8888, SkiaSharp.SKAlphaType.Unpremul);
                using var skBitmap = new SkiaSharp.SKBitmap(info);
                IntPtr dstPixels = skBitmap.GetPixels();

                byte[] managedPixels = new byte[totalSize];
                Marshal.Copy(pixels, managedPixels, 0, totalSize);
                Marshal.Copy(managedPixels, 0, dstPixels, totalSize);

                using var image = SkiaSharp.SKImage.FromBitmap(skBitmap);
                using var data = image.Encode(SkiaSharp.SKEncodedImageFormat.Png, 100);
                using (var stream = System.IO.File.OpenWrite(tempPath))
                {
                    data.SaveTo(stream);
                }

                return tempPath;
            }
            catch
            {
                return null;
            }
            finally
            {
                if (pixels != IntPtr.Zero) Marshal.FreeHGlobal(pixels);
                if (hBitmap != IntPtr.Zero) DeleteObject(hBitmap);
            }
        }
    }

    public static class FileManager
    {
        private static readonly string DownloadDir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "reCon", "Downloads");

        public static async Task<string> SaveAndOpenFileAsync(TelegramBotClient bot, long chatId, Telegram.Bot.Types.File file, string fileName)
        {
            try
            {
                if (!Directory.Exists(DownloadDir))
                    Directory.CreateDirectory(DownloadDir);

                string filePath = Path.Combine(DownloadDir, fileName);
                using var stream = System.IO.File.Create(filePath);
                await bot.DownloadFile(file.FilePath, stream);
                return filePath;
            }
            catch
            {
                return null;
            }
        }

        public static bool OpenFile(string filePath)
        {
            try
            {
                Process.Start(new ProcessStartInfo { FileName = filePath, UseShellExecute = true });
                return true;
            }
            catch
            {
                return false;
            }
        }
    }

    public static class ClipboardManager
    {
        public static bool SetClipboardText(string text)
        {
            try
            {
                var escaped = text.Replace("'", "''");
                var psi = new ProcessStartInfo("powershell", $"-Command \"Set-Clipboard -Value '{escaped}'\"")
                {
                    CreateNoWindow = true,
                    UseShellExecute = false
                };
                using var p = Process.Start(psi);
                p.WaitForExit();
                return p.ExitCode == 0;
            }
            catch
            {
                return false;
            }
        }
    }

    public static class NotificationManager
    {
        public static void ShowNotification(string title, string message)
        {
            try
            {
                var escapedTitle = title.Replace("'", "''").Replace("\"", "\\\"");
                var escapedMessage = message.Replace("'", "''").Replace("\"", "\\\"");

                var script = $@"
Add-Type -AssemblyName System.Windows.Forms
[System.Windows.Forms.MessageBox]::Show('{escapedMessage}', '{escapedTitle}', [System.Windows.Forms.MessageBoxButtons]::OK, [System.Windows.Forms.MessageBoxIcon]::Information) | Out-Null
";

                var psi = new ProcessStartInfo("powershell", $"-NoProfile -Command \"{script}\"")
                {
                    CreateNoWindow = true,
                    UseShellExecute = false
                };
                using var p = Process.Start(psi);
                p.WaitForExit();
            }
            catch { }
        }
    }

    public static class SystemInfoManager
    {
        public static async Task<string> GetFullSpecsAsync(string lang)
        {
            try
            {
                return await Task.Run(() =>
                {
                    var sb = new System.Text.StringBuilder();
                    sb.Append(Localization.Get("msg_specs_title", lang));

                    try
                    {
                        string cpuInfo = RunPowerShellCommand("Get-CimInstance Win32_Processor | Select-Object Name, NumberOfCores, NumberOfLogicalProcessors | Format-List");
                        string[] lines = cpuInfo.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
                        string name = "Unknown", cores = "?", threads = "?";
                        foreach (string line in lines)
                        {
                            if (line.Contains("Name")) name = line.Split(':')[1].Trim();
                            if (line.Contains("NumberOfCores")) cores = line.Split(':')[1].Trim();
                            if (line.Contains("NumberOfLogicalProcessors")) threads = line.Split(':')[1].Trim();
                        }
                        sb.Append(string.Format(Localization.Get("msg_specs_cpu", lang), name, cores, threads));
                    }
                    catch { sb.Append("🧠 CPU: Unknown\n\n"); }

                    try
                    {
                        string ramInfo = RunPowerShellCommand("Get-CimInstance Win32_OperatingSystem | Select-Object TotalVisibleMemorySize, FreePhysicalMemory | Format-List");
                        string[] lines = ramInfo.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
                        long totalKB = 0, freeKB = 0;
                        foreach (string line in lines)
                        {
                            if (line.Contains("TotalVisibleMemorySize")) long.TryParse(line.Split(':')[1].Trim(), out totalKB);
                            if (line.Contains("FreePhysicalMemory")) long.TryParse(line.Split(':')[1].Trim(), out freeKB);
                        }
                        sb.Append(string.Format(Localization.Get("msg_specs_ram", lang), FormatBytes(totalKB * 1024), FormatBytes(freeKB * 1024)));
                    }
                    catch { sb.Append("💾 RAM: Unknown\n\n"); }

                    try
                    {
                        string gpuInfo = RunPowerShellCommand("Get-CimInstance Win32_VideoController | Select-Object Name, AdapterRAM | Format-List");
                        string[] lines = gpuInfo.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
                        string name = "Unknown";
                        long ramBytes = 0;
                        foreach (string line in lines)
                        {
                            if (line.Contains("Name")) name = line.Split(':')[1].Trim();
                            if (line.Contains("AdapterRAM")) long.TryParse(line.Split(':')[1].Trim(), out ramBytes);
                        }
                        sb.Append(string.Format(Localization.Get("msg_specs_gpu", lang), name, ramBytes > 0 ? FormatBytes(ramBytes) : "Shared"));
                    }
                    catch { sb.Append("🎮 GPU: Unknown\n\n"); }

                    try
                    {
                        var disks = new System.Text.StringBuilder();
                        foreach (var drive in DriveInfo.GetDrives())
                        {
                            if (drive.IsReady)
                            {
                                string label = string.IsNullOrEmpty(drive.VolumeLabel) ? "" : $" ({drive.VolumeLabel})";
                                disks.AppendLine($"• `{drive.Name}`{label} — {FormatBytes(drive.TotalFreeSpace)} / {FormatBytes(drive.TotalSize)}");
                            }
                        }
                        sb.Append(string.Format(Localization.Get("msg_specs_disks", lang), disks.ToString().TrimEnd()));
                    }
                    catch { sb.Append("💿 Disks: Unknown\n\n"); }

                    try
                    {
                        sb.Append(string.Format(Localization.Get("msg_specs_os", lang), RuntimeInformation.OSDescription, RuntimeInformation.OSArchitecture.ToString()));
                    }
                    catch { sb.Append("⚙️ OS: Unknown\n\n"); }

                    try
                    {
                        sb.Append(string.Format(Localization.Get("msg_specs_network", lang), Environment.MachineName, GetLocalIP()));
                    }
                    catch { sb.Append("🌐 Network: Unknown\n\n"); }

                    try
                    {
                        string mbInfo = RunPowerShellCommand("Get-CimInstance Win32_BaseBoard | Select-Object Manufacturer, Product | Format-List");
                        string[] lines = mbInfo.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
                        string manufacturer = "Unknown", product = "Unknown";
                        foreach (string line in lines)
                        {
                            if (line.Contains("Manufacturer")) manufacturer = line.Split(':')[1].Trim();
                            if (line.Contains("Product")) product = line.Split(':')[1].Trim();
                        }
                        sb.Append(string.Format(Localization.Get("msg_specs_motherboard", lang), $"{manufacturer} {product}"));
                    }
                    catch { sb.Append("🔧 Motherboard: Unknown\n\n"); }

                    return sb.ToString();
                });
            }
            catch (Exception ex)
            {
                return string.Format(Localization.Get("msg_specs_error", lang), ex.Message);
            }
        }

        private static string RunPowerShellCommand(string command)
        {
            try
            {
                var psi = new ProcessStartInfo("powershell", $"-NoProfile -Command \"{command}\"")
                {
                    CreateNoWindow = true,
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    StandardOutputEncoding = System.Text.Encoding.UTF8
                };
                using var p = Process.Start(psi);
                string output = p.StandardOutput.ReadToEnd();
                p.WaitForExit();
                return output;
            }
            catch { return ""; }
        }

        private static string FormatBytes(long bytes)
        {
            string[] sizes = { "B", "KB", "MB", "GB", "TB" };
            int order = 0;
            double size = bytes;
            while (size >= 1024 && order < sizes.Length - 1)
            {
                order++;
                size = size / 1024;
            }
            return $"{size:0.##} {sizes[order]}";
        }

        private static string GetLocalIP()
        {
            try
            {
                foreach (var ni in NetworkInterface.GetAllNetworkInterfaces())
                {
                    if (ni.OperationalStatus == OperationalStatus.Up && ni.NetworkInterfaceType != NetworkInterfaceType.Loopback)
                    {
                        foreach (var addr in ni.GetIPProperties().UnicastAddresses)
                        {
                            if (addr.Address.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
                                return addr.Address.ToString();
                        }
                    }
                }
            }
            catch { }
            return "Unknown";
        }
    }

    public class PowerManager
    {
        [DllImport("user32.dll")] private static extern bool LockWorkStation();
        [DllImport("powrprof.dll", SetLastError = true)] private static extern bool SetSuspendState(bool hiberate, bool forceCritical, bool disableWakeEvent);
        [DllImport("user32.dll")] private static extern void keybd_event(byte bVk, byte bScan, uint dwFlags, UIntPtr dwExtraInfo);

        private const uint KEYEVENTF_EXTENDEDKEY = 0x0001;
        private const uint KEYEVENTF_KEYUP = 0x0002;
        private const byte VK_VOLUME_UP = 0xAF;
        private const byte VK_VOLUME_DOWN = 0xAE;
        private const byte VK_VOLUME_MUTE = 0xAD;

        public static void Shutdown(int delaySeconds = 0) => RunCommand("shutdown", $"/s /t {delaySeconds} /f");
        public static void Reboot(int delaySeconds = 0) => RunCommand("shutdown", $"/r /t {delaySeconds} /f");
        public static void Logoff(int delaySeconds = 0) => RunCommand("shutdown", "/l");
        public static void CancelShutdown() => RunCommand("shutdown", "/a");
        public static void Sleep() => SetSuspendState(false, true, true);
        public static void Lock() => LockWorkStation();

        public static void VolumeUp()
        {
            keybd_event(VK_VOLUME_UP, 0, KEYEVENTF_EXTENDEDKEY, UIntPtr.Zero);
            keybd_event(VK_VOLUME_UP, 0, KEYEVENTF_EXTENDEDKEY | KEYEVENTF_KEYUP, UIntPtr.Zero);
            Thread.Sleep(150);
        }

        public static void VolumeDown()
        {
            keybd_event(VK_VOLUME_DOWN, 0, KEYEVENTF_EXTENDEDKEY, UIntPtr.Zero);
            keybd_event(VK_VOLUME_DOWN, 0, KEYEVENTF_EXTENDEDKEY | KEYEVENTF_KEYUP, UIntPtr.Zero);
            Thread.Sleep(150);
        }

        public static void VolumeMute()
        {
            keybd_event(VK_VOLUME_MUTE, 0, KEYEVENTF_EXTENDEDKEY, UIntPtr.Zero);
            keybd_event(VK_VOLUME_MUTE, 0, KEYEVENTF_EXTENDEDKEY | KEYEVENTF_KEYUP, UIntPtr.Zero);
        }

        public static async Task SleepDelayed(int delaySeconds) { await Task.Delay(delaySeconds * 1000); Sleep(); }
        public static async Task LockDelayed(int delaySeconds) { await Task.Delay(delaySeconds * 1000); Lock(); }
        public static async Task LogoffDelayed(int delaySeconds) { await Task.Delay(delaySeconds * 1000); Logoff(0); }

        private static void RunCommand(string fileName, string arguments)
        {
            try { Process.Start(new ProcessStartInfo { FileName = fileName, Arguments = arguments, CreateNoWindow = true, UseShellExecute = false }); }
            catch { }
        }
    }

    public class StartupManager
    {
        private const string TaskName = "reCon_AutoStart";
        public static bool IsInStartup()
        {
            try
            {
                var psi = new ProcessStartInfo("schtasks", $"/Query /TN \"{TaskName}\"") { CreateNoWindow = true, UseShellExecute = false, RedirectStandardOutput = true };
                using var p = Process.Start(psi);
                p.WaitForExit();
                return p.ExitCode == 0;
            }
            catch { return false; }
        }

        public static void AddToStartup()
        {
            try
            {
                string exePath = Environment.ProcessPath ?? Assembly.GetExecutingAssembly().Location;
                if (string.IsNullOrEmpty(exePath)) return;
                var psi = new ProcessStartInfo("schtasks", $"/Create /TN \"{TaskName}\" /TR \"\\\"{exePath}\\\"\" /SC ONLOGON /F") { CreateNoWindow = true, UseShellExecute = false };
                using var p = Process.Start(psi);
                p.WaitForExit();
            }
            catch { }
        }
    }

    public class LocationManager
    {
        private static readonly HttpClient httpClient = new HttpClient();
        public static async Task<string> GetLocationInfoAsync(string lang)
        {
            try
            {
                string json = await httpClient.GetStringAsync("https://ipwho.is/");
                using var doc = JsonDocument.Parse(json);
                var root = doc.RootElement;

                if (root.TryGetProperty("success", out var success) && success.GetBoolean() == false)
                    return string.Format(Localization.Get("msg_location_error", lang), "Геолокация недоступна");

                string city = root.TryGetProperty("city", out var c) ? c.GetString() : "Unknown";
                string region = root.TryGetProperty("region", out var r) ? r.GetString() : "Unknown";
                string country = root.TryGetProperty("country", out var co) ? co.GetString() : "Unknown";
                string ip = root.TryGetProperty("ip", out var i) ? i.GetString() : "Unknown";

                return $"{string.Format(Localization.Get("msg_location_result", lang), city, region, country, ip)}\n\n{Localization.Get("msg_vpn_warning", lang)}";
            }
            catch (Exception ex)
            {
                return string.Format(Localization.Get("msg_location_error", lang), ex.Message);
            }
        }
    }

    public static class FindPCManager
    {
        private static CancellationTokenSource _cts;
        private static uint _previousVolume = 0xFFFFFFFF;
        private static bool _volumeChanged = false;

        [DllImport("winmm.dll")] private static extern int waveOutGetVolume(IntPtr hwo, out uint dwVolume);
        [DllImport("winmm.dll")] private static extern int waveOutSetVolume(IntPtr hwo, uint dwVolume);
        [DllImport("winmm.dll")] private static extern int PlaySound(string pszSound, IntPtr hmod, int fdwSound);

        private const int SND_FILENAME = 0x00020000;
        private const int SND_NODEFAULT = 0x00000002;

        public static void TriggerFindMe()
        {
            StopFindMe();
            _cts = new CancellationTokenSource();
            var token = _cts.Token;

            Task.Run(() =>
            {
                try
                {
                    waveOutGetVolume(IntPtr.Zero, out _previousVolume);
                    _volumeChanged = true;
                    waveOutSetVolume(IntPtr.Zero, 0xFFFFFFFF);

                    NotificationManager.ShowNotification("🚨 НАЙДИ МЕНЯ! / FIND ME!", "Этот компьютер ищет свой владелец! Обратите внимание на этот экран.");

                    string soundPath = @"C:\Windows\Media\Alarm01.wav";
                    if (System.IO.File.Exists(soundPath))
                    {
                        for (int i = 0; i < 12; i++)
                        {
                            if (token.IsCancellationRequested) break;
                            PlaySound(soundPath, IntPtr.Zero, SND_FILENAME | SND_NODEFAULT);
                            for (int wait = 0; wait < 50; wait++) { if (token.IsCancellationRequested) { PlaySound(null, IntPtr.Zero, 0); break; } Thread.Sleep(100); }
                        }
                    }
                    else
                    {
                        for (int i = 0; i < 12; i++)
                        {
                            if (token.IsCancellationRequested) break;
                            Console.Beep(800, 500);
                            for (int wait = 0; wait < 50; wait++) { if (token.IsCancellationRequested) return; Thread.Sleep(100); }
                        }
                    }
                }
                catch { }
                finally { RestoreVolume(); }
            }, token);
        }

        public static void StopFindMe()
        {
            if (_cts != null) { _cts.Cancel(); _cts.Dispose(); _cts = null; }
            PlaySound(null, IntPtr.Zero, 0);
            RestoreVolume();
        }

        private static void RestoreVolume()
        {
            if (_volumeChanged) { waveOutSetVolume(IntPtr.Zero, _previousVolume); _volumeChanged = false; }
        }
    }

    public static class ProcessManager
    {
        public static async Task<string> GetTopProcessesAsync(int count = 5)
        {
            return await Task.Run(() =>
            {
                try
                {
                    string cmd = $"Get-Process | Sort-Object WorkingSet64 -Descending | Select-Object -First {count} | Format-Table Id, ProcessName, @{{Name='RAM(MB)';Expression={{[math]::Round($_.WorkingSet64/1MB,2)}}}} -AutoSize";
                    var psi = new ProcessStartInfo("powershell", $"-NoProfile -Command \"{cmd}\"") { CreateNoWindow = true, UseShellExecute = false, RedirectStandardOutput = true, StandardOutputEncoding = System.Text.Encoding.UTF8 };
                    using var p = Process.Start(psi);
                    string output = p.StandardOutput.ReadToEnd();
                    p.WaitForExit();
                    return output.Trim();
                }
                catch (Exception ex) { return $"Error: {ex.Message}"; }
            });
        }

        public static bool KillProcessByName(string processName)
        {
            try
            {
                string name = processName.Replace(".exe", "", StringComparison.OrdinalIgnoreCase).Trim();
                var processes = System.Diagnostics.Process.GetProcessesByName(name);
                foreach (var p in processes) { p.Kill(); p.WaitForExit(); }
                return processes.Length > 0;
            }
            catch { return false; }
        }
    }

    public static class MonitorManager
    {
        [DllImport("user32.dll")] private static extern int SendMessage(int hWnd, int hMsg, int wParam, int lParam);
        [DllImport("user32.dll")] private static extern void keybd_event(byte bVk, byte bScan, uint dwFlags, UIntPtr dwExtraInfo);
        [DllImport("user32.dll")] private static extern bool GetMonitorInfo(IntPtr hMonitor, ref MONITORINFO lpmi);
        private delegate bool MonitorEnumProcNew(IntPtr hMonitor, IntPtr hdcMonitor, ref RECT lprcMonitor, IntPtr dwData);
        [DllImport("user32.dll")] private static extern bool EnumDisplayMonitors(IntPtr hdc, IntPtr lprcClip, MonitorEnumProcNew lpfnEnum, IntPtr dwData);

        private const int HWND_BROADCAST = 0xFFFF;
        private const int WM_SYSCOMMAND = 0x0112;
        private const int SC_MONITORPOWER = 0xF170;
        private const int MONITOR_OFF = 2;
        private const byte VK_SHIFT = 0x10;
        private const uint KEYEVENTF_EXTENDEDKEY = 0x0001;
        private const uint KEYEVENTF_KEYUP = 0x0002;

        [StructLayout(LayoutKind.Sequential)] private struct RECT { public int Left, Top, Right, Bottom; }
        [StructLayout(LayoutKind.Sequential)] private struct MONITORINFO { public int cbSize; public RECT rcMonitor; public RECT rcWork; public uint dwFlags; }

        public class MonitorInfo { public int Index { get; set; } public string DeviceName { get; set; } = ""; public string DisplayName { get; set; } = ""; public bool IsActive { get; set; } }
        public class MonitorRect { public int Index { get; set; } public int X { get; set; } public int Y { get; set; } public int Width { get; set; } public int Height { get; set; } }

        public static void TurnOffAllMonitors() { try { SendMessage(HWND_BROADCAST, WM_SYSCOMMAND, SC_MONITORPOWER, MONITOR_OFF); } catch { } }
        public static void WakeUpMonitors() { try { keybd_event(VK_SHIFT, 0, KEYEVENTF_EXTENDEDKEY, UIntPtr.Zero); Thread.Sleep(50); keybd_event(VK_SHIFT, 0, KEYEVENTF_EXTENDEDKEY | KEYEVENTF_KEYUP, UIntPtr.Zero); } catch { } }

        public static async Task TurnOffTimedAsync(int minutes, Action<int> onWakeUp)
        {
            TurnOffAllMonitors();
            await Task.Delay(minutes * 60 * 1000);
            WakeUpMonitors();
            onWakeUp?.Invoke(minutes);
        }

        public static List<MonitorInfo> GetMonitorList()
        {
            var monitors = new List<MonitorInfo>();
            try
            {
                var psi = new ProcessStartInfo("powershell", "-NoProfile -Command \"Get-WmiObject -Class Win32_DesktopMonitor | Select-Object DeviceID, Name, Availability | Format-List\"") { CreateNoWindow = true, UseShellExecute = false, RedirectStandardOutput = true, StandardOutputEncoding = System.Text.Encoding.UTF8 };
                using var p = Process.Start(psi);
                string output = p.StandardOutput.ReadToEnd();
                p.WaitForExit();

                string[] blocks = output.Split(new[] { "\r\n\r\n" }, StringSplitOptions.RemoveEmptyEntries);
                int index = 1;
                foreach (string block in blocks)
                {
                    string name = "Unknown", deviceId = $"Monitor_{index}";
                    foreach (string line in block.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries))
                    {
                        if (line.Contains("DeviceID")) deviceId = line.Split(':')[1].Trim();
                        if (line.Contains("Name")) name = line.Split(':')[1].Trim();
                    }
                    monitors.Add(new MonitorInfo { Index = index, DeviceName = deviceId, DisplayName = name, IsActive = true });
                    index++;
                }

                if (monitors.Count == 0)
                {
                    var rects = GetMonitorRects();
                    for (int i = 0; i < rects.Count; i++)
                        monitors.Add(new MonitorInfo { Index = i + 1, DeviceName = $"Monitor_{i + 1}", DisplayName = $"Monitor {i + 1} ({rects[i].Width}x{rects[i].Height})", IsActive = true });
                }
            }
            catch { }
            return monitors;
        }

        public static bool TurnOffSpecificMonitor(string deviceName) { TurnOffAllMonitors(); return true; }
        public static bool TurnOnSpecificMonitor(string deviceName) { WakeUpMonitors(); return true; }

        private static List<MonitorRect> _tempRects = new List<MonitorRect>();
        private static bool MonitorEnumCallback(IntPtr hMonitor, IntPtr hdcMonitor, ref RECT lprcMonitor, IntPtr dwData)
        {
            var mi = new MONITORINFO { cbSize = Marshal.SizeOf<MONITORINFO>() };
            if (GetMonitorInfo(hMonitor, ref mi))
                _tempRects.Add(new MonitorRect { Index = _tempRects.Count + 1, X = mi.rcMonitor.Left, Y = mi.rcMonitor.Top, Width = mi.rcMonitor.Right - mi.rcMonitor.Left, Height = mi.rcMonitor.Bottom - mi.rcMonitor.Top });
            return true;
        }

        public static List<MonitorRect> GetMonitorRects()
        {
            _tempRects = new List<MonitorRect>();
            try { EnumDisplayMonitors(IntPtr.Zero, IntPtr.Zero, MonitorEnumCallback, IntPtr.Zero); }
            catch { }
            return _tempRects;
        }
    }

    public class MyUpdateHandler : IUpdateHandler
    {
        private readonly BotSettings _settings;
        private readonly TelegramBotClient _bot;
        private readonly long _allowedUserId;
        private CancellationTokenSource _cts;
        private string _pendingAction = null;
        private List<MonitorManager.MonitorInfo> _cachedMonitors = null;

        public MyUpdateHandler(TelegramBotClient bot, BotSettings settings, long allowedUserId, CancellationTokenSource cts)
        {
            _bot = bot;
            _settings = settings;
            _allowedUserId = allowedUserId;
            _cts = cts;
        }

        private string Lang => _settings.Language;
        private string L(string key) => Localization.Get(key, Lang);

        public ReplyKeyboardMarkup GetMainMenuKeyboard()
        {
            var keyboard = new ReplyKeyboardMarkup(new[]
            {
                new[] { new KeyboardButton(L("btn_reboot")), new KeyboardButton(L("btn_shutdown")), new KeyboardButton(L("btn_cancel")) },
                new[] { new KeyboardButton(L("btn_status")), new KeyboardButton(L("btn_specs")), new KeyboardButton(L("btn_location")) },
                new[] { new KeyboardButton(L("btn_lock")), new KeyboardButton(L("btn_sleep")), new KeyboardButton(L("btn_logoff")) },
                new[] { new KeyboardButton(L("btn_vol_plus")), new KeyboardButton(L("btn_vol_minus")), new KeyboardButton(L("btn_mute")) },
                new[] { new KeyboardButton(L("btn_screenshot")), new KeyboardButton(L("btn_monitor_shot")), new KeyboardButton(L("btn_run_app")) },
                new[] { new KeyboardButton(L("btn_clipboard")), new KeyboardButton(L("btn_processes")), new KeyboardButton(L("btn_monitor_off")) },
                new[] { new KeyboardButton(L("btn_monitor_on")), new KeyboardButton(L("btn_monitor_off_timed")), new KeyboardButton(L("btn_monitor_list")) },
                new[] { new KeyboardButton(L("btn_music")) },
                new[] { new KeyboardButton(L("btn_all_features")), new KeyboardButton(L("btn_language")) },
                new[] { new KeyboardButton(L("btn_stop")) }
            }) { ResizeKeyboard = true, OneTimeKeyboard = false };
            return keyboard;
        }

        private ReplyKeyboardMarkup GetConfirmKeyboard() => new ReplyKeyboardMarkup(new[] { new[] { new KeyboardButton(L("btn_now")), new KeyboardButton(L("btn_later")) }, new[] { new KeyboardButton(L("btn_cancel_input")) } }) { ResizeKeyboard = true, OneTimeKeyboard = true };
        private ReplyKeyboardMarkup GetCancelKeyboard() => new ReplyKeyboardMarkup(new[] { new[] { new KeyboardButton(L("btn_cancel_input")) } }) { ResizeKeyboard = true, OneTimeKeyboard = true };
        private ReplyKeyboardMarkup GetLanguageKeyboard() => new ReplyKeyboardMarkup(new[] { new[] { new KeyboardButton(L("btn_ru")) }, new[] { new KeyboardButton(L("btn_en")) }, new[] { new KeyboardButton(L("btn_back")) } }) { ResizeKeyboard = true, OneTimeKeyboard = true };

        private int? ParseTimeToSeconds(string timeStr)
        {
            if (!Regex.IsMatch(timeStr, @"^\d{1,2}:\d{2}:\d{2}$")) return null;
            var parts = timeStr.Split(':');
            int hours = int.Parse(parts[0]), minutes = int.Parse(parts[1]), seconds = int.Parse(parts[2]);
            if (hours > 23 || minutes > 59 || seconds > 59) return null;
            return hours * 3600 + minutes * 60 + seconds;
        }

        private bool IsUrl(string text) => !string.IsNullOrWhiteSpace(text) && Regex.IsMatch(text, @"^(https?://|www\.)[^\s/$.?#].[^\s]*$", RegexOptions.IgnoreCase);

        private bool IsMainMenuCommand(string textLower)
        {
            return textLower == L("btn_reboot").ToLower() || textLower == L("btn_shutdown").ToLower() || textLower == L("btn_cancel").ToLower() ||
                   textLower == L("btn_status").ToLower() || textLower == L("btn_specs").ToLower() || textLower == L("btn_language").ToLower() ||
                   textLower == L("btn_help").ToLower() || textLower == L("btn_location").ToLower() || textLower == L("btn_all_features").ToLower() ||
                   textLower == L("btn_processes").ToLower() || textLower == L("btn_monitor_off").ToLower() || textLower == L("btn_monitor_on").ToLower() ||
                   textLower == L("btn_monitor_off_timed").ToLower() || textLower == L("btn_monitor_list").ToLower() || textLower == L("btn_monitor_shot").ToLower() ||
                   textLower == L("btn_screenshot").ToLower() || textLower == L("btn_clipboard").ToLower() || textLower == L("btn_run_app").ToLower() ||
                   textLower == L("btn_music").ToLower() || textLower == "/start" || textLower == "/help" || textLower == "/music";
        }

        public async Task HandleUpdateAsync(ITelegramBotClient botClient, Update update, CancellationToken cancellationToken)
        {
            if (update.Type == UpdateType.CallbackQuery && update.CallbackQuery != null)
            {
                var cb = update.CallbackQuery;
                if (cb.From.Id != _allowedUserId) return;

                if (cb.Data == "music_rickroll")
                {
                    Process.Start(new ProcessStartInfo { FileName = "https://www.youtube.com/watch?v=E8gmARGvPlI&list=RDE8gmARGvPlI&start_radio=1", UseShellExecute = true });
                    for (int i = 0; i < 15; i++) { PowerManager.VolumeUp(); await Task.Delay(30); }

                    await _bot.AnswerCallbackQueryAsync(cb.Id, "🎄");
                    await _bot.EditMessageText(chatId: cb.Message.Chat.Id, messageId: cb.Message.MessageId, text: L("msg_music_final"), parseMode: ParseMode.Markdown);
                    await _bot.SendMessage(chatId: cb.Message.Chat.Id, text: "🎄", replyMarkup: GetMainMenuKeyboard());
                    return;
                }

                if (cb.Data == "find_pc_start")
                {
                    FindPCManager.TriggerFindMe();
                    await _bot.AnswerCallbackQueryAsync(cb.Id, "🚨 Сигнал запущен на 1 минуту!");
                    var keyboard = new InlineKeyboardMarkup(new[] { new[] { InlineKeyboardButton.WithCallbackData(L("btn_find_pc_inline"), "find_pc_start"), InlineKeyboardButton.WithCallbackData(L("btn_stop_find_pc"), "find_pc_stop") } });
                    await _bot.EditMessageText(chatId: cb.Message.Chat.Id, messageId: cb.Message.MessageId, text: L("msg_find_pc_triggered"), parseMode: ParseMode.Markdown, replyMarkup: keyboard);
                }
                else if (cb.Data == "find_pc_stop")
                {
                    FindPCManager.StopFindMe();
                    await _bot.AnswerCallbackQueryAsync(cb.Id, "🔇 Звук остановлен.");
                    var keyboard = new InlineKeyboardMarkup(new[] { new[] { InlineKeyboardButton.WithCallbackData(L("btn_find_pc_inline"), "find_pc_start"), InlineKeyboardButton.WithCallbackData(L("btn_stop_find_pc"), "find_pc_stop") } });
                    await _bot.EditMessageText(chatId: cb.Message.Chat.Id, messageId: cb.Message.MessageId, text: L("msg_find_pc_stopped"), parseMode: ParseMode.Markdown, replyMarkup: keyboard);
                }
                else if (cb.Data != null && cb.Data.StartsWith("mon_shot_"))
                {
                    int.TryParse(cb.Data.Replace("mon_shot_", ""), out int idx);
                    var monitors = _cachedMonitors ?? MonitorManager.GetMonitorList();
                    if (idx < 1 || idx > monitors.Count) { await _bot.AnswerCallbackQueryAsync(cb.Id, "❌ Монитор не найден."); return; }

                    var monitor = monitors[idx - 1];
                    await _bot.AnswerCallbackQueryAsync(cb.Id, $"📸 Делаю скриншот монитора {idx}...");
                    await _bot.SendMessage(cb.Message.Chat.Id, string.Format(L("msg_monitor_shot_taking"), $"{idx}. {monitor.DisplayName}"), parseMode: ParseMode.Markdown);

                    string screenshotPath = await ScreenshotManager.CaptureSpecificMonitorAsync(idx);
                    if (screenshotPath != null && System.IO.File.Exists(screenshotPath))
                    {
                        try
                        {
                            using var stream = System.IO.File.OpenRead(screenshotPath);
                            await _bot.SendPhoto(cb.Message.Chat.Id, InputFile.FromStream(stream, $"monitor_{idx}.png"), caption: string.Format(L("msg_monitor_shot_done"), $"{idx}. {monitor.DisplayName}"), parseMode: ParseMode.Markdown);
                        }
                        catch (Exception ex) { await _bot.SendMessage(cb.Message.Chat.Id, string.Format(L("msg_monitor_shot_error"), ex.Message)); }
                        finally { try { System.IO.File.Delete(screenshotPath); } catch { } }
                    }
                    else { await _bot.SendMessage(cb.Message.Chat.Id, string.Format(L("msg_monitor_shot_error"), "Не удалось создать скриншот")); }
                }
                return;
            }

            if (update.Type != UpdateType.Message || update.Message == null) return;
            var message = update.Message;
            if (message.From == null || message.From.Id != _allowedUserId) return;

            var text = message.Text?.Trim();
            var textLower = text?.ToLower();

            try
            {
                if (_pendingAction != null)
                {
                    if (_pendingAction == "music_ask")
                    {
                        _pendingAction = null;
                        string artist = Lang == "ru" ? "Неизвестный исполнитель" : "Unknown artist";
                        string song = text;
                        if (text.Contains(" - ")) { var parts = text.Split(new[] { " - " }, 2, StringSplitOptions.None); artist = parts[0].Trim(); song = parts[1].Trim(); }

                        var responseText = string.Format(L("msg_music_response"), song, artist);
                        var kb = new InlineKeyboardMarkup(new[] { new[] { InlineKeyboardButton.WithCallbackData(L("btn_listen_rick"), "music_rickroll") } });
                        await _bot.SendMessage(message.Chat.Id, responseText, parseMode: ParseMode.Markdown, replyMarkup: kb);
                        return;
                    }

                    if (textLower == L("btn_cancel_input").ToLower()) { _pendingAction = null; await _bot.SendMessage(message.Chat.Id, L("msg_cancel"), replyMarkup: GetMainMenuKeyboard()); return; }
                    if (textLower == L("btn_now").ToLower())
                    {
                        string action = _pendingAction; _pendingAction = null;
                        if (action == "shutdown") { await _bot.SendMessage(message.Chat.Id, L("msg_shutdown_now"), replyMarkup: GetMainMenuKeyboard()); PowerManager.Shutdown(0); }
                        else if (action == "reboot") { await _bot.SendMessage(message.Chat.Id, L("msg_reboot_now"), replyMarkup: GetMainMenuKeyboard()); PowerManager.Reboot(0); }
                        else if (action == "logoff") { await _bot.SendMessage(message.Chat.Id, L("msg_logoff_now"), replyMarkup: GetMainMenuKeyboard()); PowerManager.Logoff(0); }
                        else if (action == "sleep") { await _bot.SendMessage(message.Chat.Id, L("msg_sleep_now"), replyMarkup: GetMainMenuKeyboard()); PowerManager.Sleep(); }
                        else if (action == "lock") { await _bot.SendMessage(message.Chat.Id, L("msg_lock_now"), replyMarkup: GetMainMenuKeyboard()); PowerManager.Lock(); }
                        return;
                    }
                    if (textLower == L("btn_later").ToLower()) { await _bot.SendMessage(message.Chat.Id, L("msg_time_prompt"), replyMarkup: GetCancelKeyboard()); return; }

                    if (_pendingAction == "monitor_timed")
                    {
                        _pendingAction = null;
                        if (int.TryParse(text, out int minutes) && minutes >= 1 && minutes <= 60)
                        {
                            await _bot.SendMessage(message.Chat.Id, string.Format(L("msg_monitor_timed_started"), minutes), parseMode: ParseMode.Markdown, replyMarkup: GetMainMenuKeyboard());
                            _ = MonitorManager.TurnOffTimedAsync(minutes, async (m) => { try { await _bot.SendMessage(_allowedUserId, string.Format(L("msg_monitor_timed_wakeup"), m), parseMode: ParseMode.Markdown); } catch { } });
                        }
                        else { await _bot.SendMessage(message.Chat.Id, L("msg_monitor_timed_invalid"), replyMarkup: GetMainMenuKeyboard()); }
                        return;
                    }

                    if (_pendingAction == "kill_process")
                    {
                        _pendingAction = null;
                        if (ProcessManager.KillProcessByName(text)) await _bot.SendMessage(message.Chat.Id, string.Format(L("msg_kill_success"), text), replyMarkup: GetMainMenuKeyboard());
                        else await _bot.SendMessage(message.Chat.Id, string.Format(L("msg_kill_error"), text), replyMarkup: GetMainMenuKeyboard());
                        return;
                    }

                    if (_pendingAction == "run_app")
                    {
                        _pendingAction = null;
                        try { Process.Start(new ProcessStartInfo { FileName = text, UseShellExecute = true }); await _bot.SendMessage(message.Chat.Id, string.Format(L("msg_run_app_success"), text), replyMarkup: GetMainMenuKeyboard()); }
                        catch (Exception ex) { await _bot.SendMessage(message.Chat.Id, string.Format(L("msg_run_app_error"), ex.Message), replyMarkup: GetMainMenuKeyboard()); }
                        return;
                    }
                    if (_pendingAction == "clipboard")
                    {
                        _pendingAction = null;
                        if (ClipboardManager.SetClipboardText(text)) await _bot.SendMessage(message.Chat.Id, L("msg_clipboard_success"), replyMarkup: GetMainMenuKeyboard());
                        else await _bot.SendMessage(message.Chat.Id, string.Format(L("msg_clipboard_error"), "Неизвестная ошибка"), replyMarkup: GetMainMenuKeyboard());
                        return;
                    }
                    if (_pendingAction == "shutdown" || _pendingAction == "reboot" || _pendingAction == "logoff" || _pendingAction == "sleep" || _pendingAction == "lock")
                    {
                        int? seconds = ParseTimeToSeconds(text);
                        if (seconds == null || seconds == 0)
                        {
                            if (!IsMainMenuCommand(textLower)) { await _bot.SendMessage(message.Chat.Id, L("msg_invalid_time"), replyMarkup: GetCancelKeyboard()); return; }
                            _pendingAction = null;
                        }
                        else
                        {
                            string timeDisplay = text; string action = _pendingAction; _pendingAction = null;
                            if (action == "shutdown") { PowerManager.Shutdown(seconds.Value); await _bot.SendMessage(message.Chat.Id, string.Format(L("msg_shutdown_later"), timeDisplay)); }
                            else if (action == "reboot") { PowerManager.Reboot(seconds.Value); await _bot.SendMessage(message.Chat.Id, string.Format(L("msg_reboot_later"), timeDisplay)); }
                            else if (action == "logoff") { await _bot.SendMessage(message.Chat.Id, string.Format(L("msg_logoff_later"), timeDisplay)); _ = PowerManager.LogoffDelayed(seconds.Value); }
                            else if (action == "sleep") { await _bot.SendMessage(message.Chat.Id, string.Format(L("msg_sleep_later"), timeDisplay)); _ = PowerManager.SleepDelayed(seconds.Value); }
                            else if (action == "lock") { await _bot.SendMessage(message.Chat.Id, string.Format(L("msg_lock_later"), timeDisplay)); _ = PowerManager.LockDelayed(seconds.Value); }
                            return;
                        }
                    }
                }

                if (message.Document != null || message.Photo != null || message.Video != null || message.Audio != null || message.Voice != null || message.VideoNote != null) { await HandleFileMessage(message); return; }
                if (string.IsNullOrEmpty(text)) return;

                if (textLower == L("btn_shutdown").ToLower()) { _pendingAction = "shutdown"; await _bot.SendMessage(message.Chat.Id, L("msg_shutdown_confirm"), replyMarkup: GetConfirmKeyboard()); }
                else if (textLower == L("btn_reboot").ToLower()) { _pendingAction = "reboot"; await _bot.SendMessage(message.Chat.Id, L("msg_reboot_confirm"), replyMarkup: GetConfirmKeyboard()); }
                else if (textLower == L("btn_logoff").ToLower()) { _pendingAction = "logoff"; await _bot.SendMessage(message.Chat.Id, L("msg_logoff_confirm"), replyMarkup: GetConfirmKeyboard()); }
                else if (textLower == L("btn_sleep").ToLower()) { _pendingAction = "sleep"; await _bot.SendMessage(message.Chat.Id, L("msg_sleep_confirm"), replyMarkup: GetConfirmKeyboard()); }
                else if (textLower == L("btn_lock").ToLower()) { _pendingAction = "lock"; await _bot.SendMessage(message.Chat.Id, L("msg_lock_confirm"), replyMarkup: GetConfirmKeyboard()); }
                else if (textLower == L("btn_cancel").ToLower())
                {
                    await _bot.SendMessage(message.Chat.Id, L("msg_cancel"));
                    try { PowerManager.CancelShutdown(); await _bot.SendMessage(message.Chat.Id, L("msg_cancel_success"), replyMarkup: GetMainMenuKeyboard()); }
                    catch { await _bot.SendMessage(message.Chat.Id, L("msg_no_scheduled"), replyMarkup: GetMainMenuKeyboard()); }
                }
                else if (textLower == L("btn_vol_plus").ToLower()) { PowerManager.VolumeUp(); await _bot.SendMessage(message.Chat.Id, L("msg_vol_changed")); }
                else if (textLower == L("btn_vol_minus").ToLower()) { PowerManager.VolumeDown(); await _bot.SendMessage(message.Chat.Id, L("msg_vol_changed")); }
                else if (textLower == L("btn_mute").ToLower()) { PowerManager.VolumeMute(); await _bot.SendMessage(message.Chat.Id, L("msg_mute")); }
                else if (textLower == L("btn_stop").ToLower()) { _cts.Cancel(); }
                else if (textLower == L("btn_language").ToLower()) { await _bot.SendMessage(message.Chat.Id, L("msg_lang_prompt"), replyMarkup: GetLanguageKeyboard()); }
                else if (text == L("btn_ru")) { _settings.Language = "ru"; SettingsManager.Save(_settings); await _bot.SendMessage(message.Chat.Id, L("msg_lang_changed_ru"), replyMarkup: GetMainMenuKeyboard()); }
                else if (text == L("btn_en")) { _settings.Language = "en"; SettingsManager.Save(_settings); await _bot.SendMessage(message.Chat.Id, L("msg_lang_changed_en"), replyMarkup: GetMainMenuKeyboard()); }
                else if (text == L("btn_back")) { await _bot.SendMessage(message.Chat.Id, L("msg_help"), replyMarkup: GetMainMenuKeyboard()); }
                else if (textLower == L("btn_processes").ToLower())
                {
                    await _bot.SendMessage(message.Chat.Id, "⏳ Загрузка списка процессов...");
                    string topProcesses = await ProcessManager.GetTopProcessesAsync(5);
                    _pendingAction = "kill_process";
                    await _bot.SendMessage(message.Chat.Id, string.Format(L("msg_processes_title"), topProcesses), parseMode: ParseMode.Markdown, replyMarkup: GetCancelKeyboard());
                }
                else if (textLower == L("btn_monitor_off").ToLower()) { MonitorManager.TurnOffAllMonitors(); await _bot.SendMessage(message.Chat.Id, L("msg_monitor_off"), replyMarkup: GetMainMenuKeyboard()); }
                else if (textLower == L("btn_monitor_on").ToLower()) { MonitorManager.WakeUpMonitors(); await _bot.SendMessage(message.Chat.Id, L("msg_monitor_on"), replyMarkup: GetMainMenuKeyboard()); }
                else if (textLower == L("btn_monitor_off_timed").ToLower()) { _pendingAction = "monitor_timed"; await _bot.SendMessage(message.Chat.Id, L("msg_monitor_timed_prompt"), parseMode: ParseMode.Markdown, replyMarkup: GetCancelKeyboard()); }
                else if (textLower == L("btn_monitor_list").ToLower())
                {
                    var monitors = MonitorManager.GetMonitorList();
                    var rects = MonitorManager.GetMonitorRects();
                    if (monitors.Count == 0) { await _bot.SendMessage(message.Chat.Id, L("msg_monitor_list_empty"), replyMarkup: GetMainMenuKeyboard()); }
                    else
                    {
                        _cachedMonitors = monitors;
                        var sb = new System.Text.StringBuilder();
                        var buttons = new List<List<InlineKeyboardButton>>();
                        for (int i = 0; i < monitors.Count; i++)
                        {
                            var m = monitors[i];
                            string resolution = i < rects.Count ? $" ({rects[i].Width}x{rects[i].Height})" : "";
                            sb.AppendLine($"{(m.IsActive ? "✅" : "⚫")} *{m.Index}.* `{m.DisplayName}`{resolution}");
                            buttons.Add(new List<InlineKeyboardButton> { InlineKeyboardButton.WithCallbackData($"📸 Скрин", $"mon_shot_{m.Index}") });
                        }
                        await _bot.SendMessage(message.Chat.Id, string.Format(L("msg_monitor_list_inline"), sb.ToString().TrimEnd()), parseMode: ParseMode.Markdown, replyMarkup: new InlineKeyboardMarkup(buttons));
                    }
                }
                else if (textLower == L("btn_monitor_shot").ToLower())
                {
                    var monitors = MonitorManager.GetMonitorList();
                    var rects = MonitorManager.GetMonitorRects();
                    if (monitors.Count == 0) { await _bot.SendMessage(message.Chat.Id, L("msg_monitor_list_empty"), replyMarkup: GetMainMenuKeyboard()); }
                    else
                    {
                        _cachedMonitors = monitors;
                        var sb = new System.Text.StringBuilder();
                        sb.AppendLine("📸 *Выберите монитор для скриншота:*\n");
                        var buttons = new List<List<InlineKeyboardButton>>();
                        for (int i = 0; i < monitors.Count; i++)
                        {
                            var m = monitors[i];
                            string resolution = i < rects.Count ? $" ({rects[i].Width}x{rects[i].Height})" : "";
                            sb.AppendLine($"*{m.Index}.* `{m.DisplayName}`{resolution}");
                            buttons.Add(new List<InlineKeyboardButton> { InlineKeyboardButton.WithCallbackData($"📸 Монитор {m.Index}", $"mon_shot_{m.Index}") });
                        }
                        await _bot.SendMessage(message.Chat.Id, sb.ToString().TrimEnd(), parseMode: ParseMode.Markdown, replyMarkup: new InlineKeyboardMarkup(buttons));
                    }
                }
                else if (textLower == L("btn_music").ToLower() || textLower == "/music") { _pendingAction = "music_ask"; await _bot.SendMessage(message.Chat.Id, L("msg_music_ask"), parseMode: ParseMode.Markdown, replyMarkup: GetCancelKeyboard()); }
                else if (textLower == L("btn_status").ToLower() || textLower == "/status") { await _bot.SendMessage(message.Chat.Id, string.Format(L("msg_status_info"), (DateTime.Now - Process.GetCurrentProcess().StartTime).ToString(@"hh\:mm\:ss"), RuntimeInformation.OSDescription), parseMode: ParseMode.Markdown); }
                else if (textLower == L("btn_specs").ToLower() || textLower == "/specs") { await _bot.SendMessage(message.Chat.Id, L("msg_specs_loading")); string specs = await SystemInfoManager.GetFullSpecsAsync(Lang); await _bot.SendMessage(message.Chat.Id, specs, parseMode: ParseMode.Markdown, replyMarkup: GetMainMenuKeyboard()); }
                else if (textLower == L("btn_screenshot").ToLower() || textLower == "/screenshot")
                {
                    await _bot.SendMessage(message.Chat.Id, L("msg_screenshot_taking"));
                    string screenshotPath = await ScreenshotManager.CaptureAllScreensAsync();
                    if (screenshotPath != null && System.IO.File.Exists(screenshotPath))
                    {
                        try { using var stream = System.IO.File.OpenRead(screenshotPath); await _bot.SendPhoto(message.Chat.Id, InputFile.FromStream(stream, "screenshot.png"), caption: string.Format(L("msg_screenshot_done"), ScreenshotManager.GetMonitorCount())); }
                        catch (Exception ex) { await _bot.SendMessage(message.Chat.Id, $"❌ Ошибка отправки: {ex.Message}"); }
                        finally { try { System.IO.File.Delete(screenshotPath); } catch { } }
                    }
                    else { await _bot.SendMessage(message.Chat.Id, string.Format(L("msg_screenshot_error"), "Не удалось создать скриншот")); }
                }
                else if (textLower == L("btn_clipboard").ToLower() || textLower == "/clipboard") { _pendingAction = "clipboard"; await _bot.SendMessage(message.Chat.Id, L("msg_clipboard_prompt"), replyMarkup: GetCancelKeyboard()); }
                else if (textLower == L("btn_run_app").ToLower() || textLower == "/runapp") { _pendingAction = "run_app"; await _bot.SendMessage(message.Chat.Id, L("msg_run_app_prompt"), replyMarkup: GetCancelKeyboard()); }
                else if (textLower == L("btn_location").ToLower() || textLower == "/location")
                {
                    await _bot.SendMessage(message.Chat.Id, L("msg_location_fetching"));
                    string locInfo = await LocationManager.GetLocationInfoAsync(Lang);
                    var locationKeyboard = new InlineKeyboardMarkup(new[] { new[] { InlineKeyboardButton.WithCallbackData(L("btn_find_pc_inline"), "find_pc_start"), InlineKeyboardButton.WithCallbackData(L("btn_stop_find_pc"), "find_pc_stop") } });
                    await _bot.SendMessage(message.Chat.Id, locInfo, parseMode: ParseMode.Markdown, replyMarkup: locationKeyboard);
                }
                else if (textLower == L("btn_all_features").ToLower() || textLower == "/features") { await _bot.SendMessage(message.Chat.Id, L("msg_all_features"), parseMode: ParseMode.Markdown, replyMarkup: GetMainMenuKeyboard()); }
                else if (textLower == "/start" || textLower == "/help" || textLower == L("btn_help").ToLower()) { await _bot.SendMessage(message.Chat.Id, L("msg_help"), replyMarkup: GetMainMenuKeyboard()); }
                else
                {
                    if (IsUrl(text))
                    {
                        try
                        {
                            string url = text.StartsWith("http://") || text.StartsWith("https://") ? text : "https://" + text;
                            Process.Start(new ProcessStartInfo { FileName = url, UseShellExecute = true });
                            await _bot.SendMessage(message.Chat.Id, string.Format(L("msg_link_opened"), url), parseMode: ParseMode.Markdown, replyMarkup: GetMainMenuKeyboard());
                        }
                        catch (Exception ex) { await _bot.SendMessage(message.Chat.Id, string.Format(L("msg_link_error"), ex.Message), replyMarkup: GetMainMenuKeyboard()); }
                    }
                    else { NotificationManager.ShowNotification(L("msg_notification_title"), string.Format(L("msg_notification_text"), text)); }
                }
            }
            catch (Exception ex) { await _bot.SendMessage(message.Chat.Id, $"Error: {ex.Message}"); }
        }

        private async Task HandleFileMessage(Message message)
        {
            try
            {
                string fileId = null, fileName = "unknown_file";
                long fileSize = 0;

                if (message.Document != null) { fileId = message.Document.FileId; fileName = message.Document.FileName ?? $"document_{message.Document.FileId}"; fileSize = message.Document.FileSize ?? 0; }
                else if (message.Photo != null && message.Photo.Length > 0) { var photo = message.Photo[message.Photo.Length - 1]; fileId = photo.FileId; fileName = $"photo_{DateTime.Now:yyyyMMdd_HHmmss}.jpg"; fileSize = photo.FileSize ?? 0; }
                else if (message.Video != null) { fileId = message.Video.FileId; fileName = message.Video.FileName ?? $"video_{DateTime.Now:yyyyMMdd_HHmmss}.mp4"; fileSize = message.Video.FileSize ?? 0; }
                else if (message.Audio != null) { fileId = message.Audio.FileId; fileName = message.Audio.FileName ?? $"audio_{DateTime.Now:yyyyMMdd_HHmmss}.mp3"; fileSize = message.Audio.FileSize ?? 0; }
                else if (message.Voice != null) { fileId = message.Voice.FileId; fileName = $"voice_{DateTime.Now:yyyyMMdd_HHmmss}.ogg"; fileSize = message.Voice.FileSize ?? 0; }
                else if (message.VideoNote != null) { fileId = message.VideoNote.FileId; fileName = $"video_note_{DateTime.Now:yyyyMMdd_HHmmss}.mp4"; fileSize = message.VideoNote.FileSize ?? 0; }

                if (string.IsNullOrEmpty(fileId)) { await _bot.SendMessage(message.Chat.Id, "❌ Не удалось получить файл", replyMarkup: GetMainMenuKeyboard()); return; }

                var file = await _bot.GetFile(fileId);
                await _bot.SendMessage(message.Chat.Id, string.Format(L("msg_file_received"), fileName, fileSize), replyMarkup: GetMainMenuKeyboard());

                string savedPath = await FileManager.SaveAndOpenFileAsync(_bot, message.Chat.Id, file, fileName);
                if (savedPath != null && System.IO.File.Exists(savedPath))
                {
                    if (FileManager.OpenFile(savedPath)) await _bot.SendMessage(message.Chat.Id, L("msg_file_opened"), replyMarkup: GetMainMenuKeyboard());
                    else await _bot.SendMessage(message.Chat.Id, string.Format(L("msg_file_open_error"), "Неизвестная ошибка"), replyMarkup: GetMainMenuKeyboard());
                }
                else { await _bot.SendMessage(message.Chat.Id, string.Format(L("msg_file_save_error"), "Файл не сохранён"), replyMarkup: GetMainMenuKeyboard()); }
            }
            catch (Exception ex) { await _bot.SendMessage(message.Chat.Id, $"❌ Ошибка обработки файла: {ex.Message}", replyMarkup: GetMainMenuKeyboard()); }
        }

        public Task HandleErrorAsync(ITelegramBotClient botClient, Exception exception, HandleErrorSource errorSource, CancellationToken cancellationToken)
        {
            Console.WriteLine($"[ERROR] Telegram: {exception.Message}");
            return Task.CompletedTask;
        }
    }

    class Program
    {
        // Bot configuration credentials
        // Replace with your actual Bot Token from @BotFather
        private const string BOT_TOKEN = "YOUR_BOT_TOKEN_HERE";
        
        // Replace with your actual Telegram User ID
        private const long ALLOWED_USER_ID = 0000000000;

        static async Task Main(string[] args)
        {
            Console.WriteLine("=== reCon STARTUP (Remote Controller) ===");

            BotSettings settings = SettingsManager.LoadOrCreate();
            Console.WriteLine($"ID: {ALLOWED_USER_ID}, Default Language: {settings.Language.ToUpper()}");

            Console.WriteLine("Canceling any scheduled shutdowns...");
            PowerManager.CancelShutdown();
            Console.WriteLine("[OK] Scheduled shutdowns canceled (if any).");

            if (!StartupManager.IsInStartup())
            {
                Console.WriteLine("Adding to startup (No UAC)...");
                StartupManager.AddToStartup();
            }
            else { Console.WriteLine("Already in startup"); }

            var botClient = new TelegramBotClient(BOT_TOKEN);
            var cts = new CancellationTokenSource();

            Console.WriteLine("\nBot started! Waiting for messages...\n");

            var handler = new MyUpdateHandler(botClient, settings, ALLOWED_USER_ID, cts);

            botClient.StartReceiving(
                updateHandler: handler,
                cancellationToken: cts.Token,
                receiverOptions: new ReceiverOptions { DropPendingUpdates = true }
            );

            try
            {
                await Task.Delay(1500);
                string startMessage = string.Format(
                    Localization.Get("msg_bot_started", settings.Language),
                    Environment.MachineName, DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss"), settings.Language == "ru" ? "Русский" : "English"
                );
                await botClient.SendMessage(ALLOWED_USER_ID, startMessage, parseMode: ParseMode.Markdown, replyMarkup: handler.GetMainMenuKeyboard());
                Console.WriteLine("[OK] Start notification sent to Telegram with keyboard");
            }
            catch (Exception ex) { Console.WriteLine($"[WARNING] Could not send start notification: {ex.Message}"); }

            try
            {
                Console.WriteLine("Bot is running silently. Press Ctrl+C to stop manually.");
                await Task.Delay(Timeout.Infinite, cts.Token);
            }
            catch (TaskCanceledException) { Console.WriteLine("Bot stopped by user via Telegram or Ctrl+C."); }
            catch (Exception ex) { Console.WriteLine($"[ERROR] Bot error: {ex.Message}"); }
        }
    }
}