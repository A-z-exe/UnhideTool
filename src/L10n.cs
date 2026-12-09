using System;
using System.Collections.Generic;

namespace UnhideTool
{
    public enum Lang
    {
        Fa = 0,
        En = 1,
        De = 2
    }

    /// <summary>Very small, dependency-free localization table (fa / en / de).</summary>
    public static class L10n
    {
        public const string AppName = "Unhide Tool";
        public const string AppNameFull = "Unhide Tool";
        public const string AppVersion = "2.0.0";
        public const string Developer = "AmirHossein Zarei (A-z-exe)";
        public const string GitHubUrl = "https://github.com/A-z-exe/UnhideTool";
        public const string ProfileUrl = "https://github.com/A-z-exe";
        public const string TelegramUrl = "https://t.me/A_z_exe";
        public const string WebsiteUrl = "https://a-z-exe.github.io/";
        public const string LinkedInUrl = "https://www.linkedin.com/in/amirhossein-zarei-7a401385";

        public static Lang Current = Lang.En;

        private static readonly Dictionary<string, string[]> Table = Build();

        public static bool IsRtl { get { return Current == Lang.Fa; } }

        public static string Code { get { return CodeOf(Current); } }

        public static string CodeOf(Lang lang)
        {
            if (lang == Lang.Fa) return "fa";
            if (lang == Lang.De) return "de";
            return "en";
        }

        public static Lang FromCode(string code)
        {
            if (code == null) return Lang.En;
            code = code.Trim().ToLowerInvariant();
            if (code.StartsWith("fa") || code.StartsWith("per")) return Lang.Fa;
            if (code.StartsWith("de")) return Lang.De;
            return Lang.En;
        }

        public static Lang DetectFromOs()
        {
            try { return FromCode(System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName); }
            catch { return Lang.En; }
        }

        /// <summary>Native language names, shown the same in every UI language.</summary>
        public static string NativeName(Lang lang)
        {
            switch (lang)
            {
                case Lang.Fa: return "فارسی";
                case Lang.De: return "Deutsch";
                default: return "English";
            }
        }

        public static string S(string key)
        {
            string[] v;
            if (Table.TryGetValue(key, out v)) return v[(int)Current];
            return key;
        }

        public static string F(string key, params object[] args)
        {
            return string.Format(S(key), args);
        }

        private static Dictionary<string, string[]> Build()
        {
            Dictionary<string, string[]> t = new Dictionary<string, string[]>(StringComparer.Ordinal);

            // ---------------- header / steps ----------------
            t["app.subtitle"] = new[]
            {
                "نمایش و بازگردانی فایل‌های مخفی — بدون حذف هیچ چیز",
                "Reveal hidden files and folders — nothing is deleted",
                "Versteckte Dateien und Ordner einblenden — nichts wird gelöscht"
            };
            t["step.1"] = new[] { "۱ · انتخاب درایو", "1 · Select drive", "1 · Laufwerk wählen" };
            t["step.2"] = new[] { "۲ · جستجو", "2 · Scan", "2 · Suchen" };
            t["step.3"] = new[] { "۳ · خارج کردن از حالت مخفی", "3 · Unhide", "3 · Einblenden" };

            t["hint.pickDrive"] = new[]
            {
                "برای شروع، ابتدا از فهرست بالا یک درایو انتخاب کنید.",
                "To begin, select a drive from the list above.",
                "Wählen Sie zunächst oben ein Laufwerk aus."
            };
            t["hint.scan"] = new[]
            {
                "درایو انتخاب شد. حالا دکمه‌ی «جستجو» را بزنید.",
                "Drive selected. Now press “Scan”.",
                "Laufwerk gewählt. Drücken Sie jetzt „Suchen“."
            };
            t["hint.apply"] = new[]
            {
                "{0} مورد مخفی پیدا شد. برای نمایان‌سازی، «خارج کردن از حالت مخفی» را بزنید.",
                "{0} hidden items found. Press “Unhide” to reveal them.",
                "{0} versteckte Elemente gefunden. Drücken Sie „Einblenden“."
            };
            t["hint.applied"] = new[]
            {
                "تمام شد. برای بررسی دوباره، «جستجو» را بزنید.",
                "Done. Press “Scan” to check again.",
                "Fertig. Drücken Sie „Suchen“, um erneut zu prüfen."
            };

            // ---------------- controls ----------------
            t["drive.label"] = new[] { "درایو:", "Drive:", "Laufwerk:" };
            t["drive.unlabeled"] = new[] { "بدون برچسب", "No label", "Keine Bezeichnung" };
            t["btn.scan"] = new[] { "جستجو", "Scan", "Suchen" };
            t["btn.apply"] = new[] { "خارج کردن از حالت مخفی", "Unhide", "Einblenden" };
            t["btn.cancel"] = new[] { "لغو", "Cancel", "Abbrechen" };
            t["opt.all"] = new[]
            {
                "پوشه‌های سیستمی هم بررسی شوند",
                "Include system folders",
                "Systemordner einbeziehen"
            };
            t["opt.dry"] = new[]
            {
                "فقط نمایش (بدون تغییر)",
                "Preview only (no changes)",
                "Nur Vorschau (keine Änderungen)"
            };
            t["col.path"] = new[] { "مسیر", "Path", "Pfad" };
            t["col.attr"] = new[] { "صفت", "Attr", "Attr" };
            t["log.title"] = new[] { "گزارش:", "Log:", "Protokoll:" };

            // ---------------- status ----------------
            t["status.ready"] = new[] { "آماده.", "Ready.", "Bereit." };
            t["status.scanning"] = new[]
            {
                "در حال جستجو…  موارد مخفی: {0}  |  بررسی‌شده: {1}",
                "Scanning…  hidden: {0}  |  checked: {1}",
                "Suche läuft…  versteckt: {0}  |  geprüft: {1}"
            };
            t["status.scanDone"] = new[]
            {
                "جستجو تمام شد.  موارد مخفی: {0}  |  بررسی‌شده: {1}",
                "Scan finished.  hidden: {0}  |  checked: {1}",
                "Suche beendet.  versteckt: {0}  |  geprüft: {1}"
            };
            t["status.cancelled"] = new[]
            {
                "جستجو لغو شد.",
                "Scan cancelled.",
                "Suche abgebrochen."
            };
            t["status.applied"] = new[]
            {
                "تمام شد.  موفق: {0}  |  ناموفق: {1}",
                "Finished.  success: {0}  |  failed: {1}",
                "Fertig.  erfolgreich: {0}  |  fehlgeschlagen: {1}"
            };

            // ---------------- messages ----------------
            t["msg.needDrive.title"] = new[] { "توجه", "Notice", "Hinweis" };
            t["msg.needDrive.body"] = new[]
            {
                "ابتدا یک درایو انتخاب کنید.",
                "Please select a drive first.",
                "Bitte wählen Sie zuerst ein Laufwerk."
            };
            t["msg.nothing.title"] = new[] { "نتیجه", "Result", "Ergebnis" };
            t["msg.nothing.body"] = new[]
            {
                "هیچ فایل یا پوشه‌ی مخفی‌ای پیدا نشد.",
                "No hidden files or folders were found.",
                "Es wurden keine versteckten Dateien oder Ordner gefunden."
            };
            t["msg.confirm.title"] = new[] { "تأیید", "Confirm", "Bestätigen" };
            t["msg.confirm.body"] = new[]
            {
                "صفت مخفی/سیستمی از {0} مورد برداشته شود؟\nهیچ فایلی حذف یا جابجا نمی‌شود.",
                "Remove the hidden/system attribute from {0} items?\nNo files will be deleted or moved.",
                "Sollen die Attribute „Versteckt/System“ bei {0} Elementen entfernt werden?\nEs werden keine Dateien gelöscht oder verschoben."
            };
            t["msg.dry.title"] = new[] { "آزمایشی", "Preview", "Vorschau" };
            t["msg.dry.body"] = new[]
            {
                "حالت «فقط نمایش» فعال است؛ هیچ صفتی تغییر نکرد.",
                "Preview-only mode is on; no attributes were changed.",
                "Der Vorschaumodus ist aktiv; es wurden keine Attribute geändert."
            };
            t["msg.done.title"] = new[] { "پایان", "Finished", "Fertig" };
            t["msg.done.ok"] = new[]
            {
                "{0} مورد از حالت مخفی خارج شد.",
                "{0} items are no longer hidden.",
                "{0} Elemente sind nicht mehr versteckt."
            };
            t["msg.done.warn"] = new[]
            {
                "عملیات پایان یافت.\nموفق: {0}\nناموفق: {1}\n(جزئیات در گزارش پایین پنجره)",
                "Operation finished.\nSuccess: {0}\nFailed: {1}\n(see the log at the bottom)",
                "Vorgang beendet.\nErfolgreich: {0}\nFehlgeschlagen: {1}\n(Details im Protokoll unten)"
            };

            // ---------------- log ----------------
            t["log.ready"] = new[]
            {
                "آماده. ابتدا یک درایو انتخاب کنید.",
                "Ready. Select a drive first.",
                "Bereit. Wählen Sie zuerst ein Laufwerk."
            };
            t["log.drive"] = new[]
            {
                "درایو: {0}  ({1})",
                "Drive: {0}  ({1})",
                "Laufwerk: {0}  ({1})"
            };
            t["log.started"] = new[]
            {
                "شروع جستجو در {0} …",
                "Scanning {0} …",
                "Suche in {0} läuft …"
            };
            t["log.scanDone"] = new[]
            {
                "جستجو تمام شد: {0} مورد مخفی (از {1} مورد بررسی‌شده).",
                "Scan finished: {0} hidden items (of {1} checked).",
                "Suche beendet: {0} versteckte Elemente (von {1} geprüft)."
            };
            t["log.accessErrors"] = new[]
            {
                "خطاهای دسترسی (رد شد): {0}",
                "Access errors (skipped): {0}",
                "Zugriffsfehler (übersprungen): {0}"
            };
            t["log.limit"] = new[]
            {
                "فقط {0} مورد اول در فهرست نمایش داده شد.",
                "Only the first {0} items are listed.",
                "Nur die ersten {0} Elemente werden angezeigt."
            };
            t["log.nothing"] = new[]
            {
                "چیزی برای خارج کردن از حالت مخفی نیست.",
                "Nothing to unhide.",
                "Nichts zum Einblenden."
            };
            t["log.hintApply"] = new[]
            {
                "برای نمایان‌سازی، دکمه‌ی «خارج کردن از حالت مخفی» را بزنید.",
                "Press “Unhide” to reveal them.",
                "Drücken Sie „Einblenden“, um sie sichtbar zu machen."
            };
            t["log.cancelled"] = new[]
            {
                "جستجو توسط کاربر لغو شد.",
                "Scan cancelled by the user.",
                "Suche vom Benutzer abgebrochen."
            };
            t["log.confirmCancelled"] = new[]
            {
                "عملیات لغو شد. هیچ تغییری اعمال نشد.",
                "Cancelled. Nothing was changed.",
                "Abgebrochen. Es wurde nichts geändert."
            };
            t["log.dryRun"] = new[]
            {
                "حالت «فقط نمایش» فعال است؛ هیچ صفتی تغییر نکرد.",
                "Preview-only mode is on; no attributes were changed.",
                "Der Vorschaumodus ist aktiv; es wurden keine Attribute geändert."
            };
            t["log.backup"] = new[]
            {
                "نسخه‌ی پشتیبان: {0}",
                "Backup: {0}",
                "Sicherung: {0}"
            };
            t["log.backupFail"] = new[]
            {
                "هشدار: ساخت فایل پشتیبان ممکن نشد (ادامه داده شد).",
                "Warning: could not write the backup file (continued anyway).",
                "Warnung: Sicherungsdatei konnte nicht erstellt werden (trotzdem fortgesetzt)."
            };
            t["log.applied"] = new[]
            {
                "تمام شد: موفق {0} ، ناموفق {1}. هیچ فایلی حذف یا جابجا نشد.",
                "Done: {0} succeeded, {1} failed. No files were deleted or moved.",
                "Fertig: {0} erfolgreich, {1} fehlgeschlagen. Keine Dateien gelöscht oder verschoben."
            };
            t["log.refresh"] = new[]
            {
                "اگر پنجره‌ی Explorer باز است، F5 بزنید.",
                "Press F5 in Explorer to refresh.",
                "Drücken Sie im Explorer F5 zum Aktualisieren."
            };
            t["log.error"] = new[]
            {
                "خطا: {0}  ({1})",
                "Error: {0}  ({1})",
                "Fehler: {0}  ({1})"
            };

            // ---------------- menu ----------------
            t["menu.app"] = new[] { "برنامه", "App", "App" };
            t["menu.reload"] = new[]
            {
                "بازخوانی فهرست درایوها",
                "Refresh drive list",
                "Laufwerksliste aktualisieren"
            };
            t["menu.lang"] = new[] { "زبان", "Language", "Sprache" };
            t["menu.theme"] = new[] { "پوسته", "Theme", "Design" };
            t["menu.themeLight"] = new[] { "روشن", "Light", "Hell" };
            t["menu.themeDark"] = new[] { "تاریک", "Dark", "Dunkel" };
            t["menu.about"] = new[] { "درباره‌ی برنامه", "About", "Über" };
            t["menu.exit"] = new[] { "خروج", "Exit", "Beenden" };

            // ---------------- about ----------------
            t["about.title"] = new[] { "درباره‌ی برنامه", "About", "Über" };
            t["about.tagline"] = new[]
            {
                "نمایان‌سازی امن فایل‌های مخفی",
                "Reveal hidden files, safely",
                "Versteckte Dateien sicher einblenden"
            };
            t["about.version"] = new[] { "نسخه", "Version", "Version" };
            t["about.developer"] = new[] { "توسعه‌دهنده", "Developer", "Entwickler" };
            t["about.lang"] = new[] { "زبان برنامه‌نویسی", "Built with", "Programmiersprache" };
            t["about.framework"] = new[] { "چارچوب", "Framework", "Framework" };
            t["about.license"] = new[] { "مجوز", "License", "Lizenz" };
            t["about.uiLangs"] = new[] { "زبان‌های رابط", "UI languages", "Oberflächensprachen" };
            t["about.platform"] = new[] { "سیستم‌عامل", "Platform", "Plattform" };
            t["about.links"] = new[] { "پیوندها", "Links", "Links" };
            t["about.desc"] = new[]
            {
                "ابزاری سبک و امن برای ویندوز که فایل‌ها و پوشه‌های مخفی یا سیستمی را بدون حذف، جابجایی یا بازنویسی نمایان می‌کند. فقط صفت‌های Hidden و System برداشته می‌شوند و پیش از هر تغییر، نسخه‌ای پشتیبان از وضعیت قبلی صفت‌ها ذخیره می‌شود.",
                "A lightweight, safe Windows utility that reveals hidden or system files without deleting, moving or overwriting anything. Only the Hidden and System attributes are cleared, and a backup of the previous attributes is written before any change.",
                "Ein schlankes, sicheres Windows-Werkzeug, das versteckte oder Systemdateien sichtbar macht – ohne Löschen, Verschieben oder Überschreiben. Es werden nur die Attribute „Versteckt“ und „System“ entfernt; vor jeder Änderung wird eine Sicherung der bisherigen Attribute angelegt."
            };
            t["about.close"] = new[] { "بستن", "Close", "Schließen" };
            t["about.copyright"] = new[]
            {
                "© 2026 AmirHossein Zarei (A-z-exe) — مجوز MIT",
                "© 2026 AmirHossein Zarei (A-z-exe) — MIT License",
                "© 2026 AmirHossein Zarei (A-z-exe) — MIT-Lizenz"
            };
            t["about.made"] = new[]
            {
                "ساخته‌شده با C# و WinForms — بدون هیچ وابستگی خارجی",
                "Made with C# and WinForms — no external dependencies",
                "Erstellt mit C# und WinForms — ohne externe Abhängigkeiten"
            };

            return t;
        }
    }
}
