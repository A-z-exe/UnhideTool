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

            // ---------------- recovery ----------------
            t["rec.title"] = new[] { "ریکاوری", "Recovery", "Wiederherstellung" };
            t["rec.subtitle"] = new[]
            {
                "بازیابی عکس و ویدیو از کارت حافظه یا فایل ایمیج — فقط خواندنی، بدون هیچ نوشتنی روی منبع",
                "Recover photos and videos from a memory card or image file — read-only, nothing is written to the source",
                "Fotos und Videos von Speicherkarte oder Image-Datei retten — schreibgeschützt, nichts wird auf die Quelle geschrieben"
            };
            t["rec.source.drive"] = new[]
            {
                "خواندن مستقیم از درایو (نیاز به دسترسی مدیر)",
                "Read directly from a drive (administrator required)",
                "Direkt vom Laufwerk lesen (Administratorrechte nötig)"
            };
            t["rec.source.file"] = new[]
            {
                "خواندن از فایل ایمیج:",
                "Read from an image file:",
                "Aus Image-Datei lesen:"
            };
            t["rec.refresh"] = new[] { "بازخوانی", "Refresh", "Aktualisieren" };
            t["rec.browse"] = new[] { "انتخاب…", "Browse…", "Durchsuchen…" };
            t["rec.output.label"] = new[] { "پوشه خروجی:", "Output folder:", "Ausgabeordner:" };
            t["rec.opt.images"] = new[]
            {
                "عکس‌ها (JPG, PNG, GIF, BMP, WebP, HEIC)",
                "Photos (JPG, PNG, GIF, BMP, WebP, HEIC)",
                "Fotos (JPG, PNG, GIF, BMP, WebP, HEIC)"
            };
            t["rec.opt.videos"] = new[]
            {
                "ویدیوها (MP4, MOV, 3GP, AVI)",
                "Videos (MP4, MOV, 3GP, AVI)",
                "Videos (MP4, MOV, 3GP, AVI)"
            };
            t["rec.opt.organize"] = new[]
            {
                "مرتب‌سازی در پوشه‌های تاریخ‌دار",
                "Sort into date folders",
                "In Datumsordner sortieren"
            };
            t["rec.opt.dedupe"] = new[]
            {
                "حذف فایل‌های تکراری",
                "Skip duplicate files",
                "Doppelte Dateien überspringen"
            };
            t["rec.btn.start"] = new[] { "شروع بازیابی", "Start recovery", "Wiederherstellung starten" };
            t["rec.btn.cancel"] = new[] { "لغو", "Cancel", "Abbrechen" };
            t["rec.btn.open"] = new[] { "باز کردن پوشه خروجی", "Open output folder", "Ausgabeordner öffnen" };
            t["rec.log.title"] = new[] { "گزارش:", "Log:", "Protokoll:" };
            t["rec.log.start"] = new[]
            {
                "شروع بازیابی از {0} به {1} …",
                "Recovery started from {0} to {1} …",
                "Wiederherstellung von {0} nach {1} gestartet …"
            };
            t["rec.log.done"] = new[]
            {
                "پایان: {0} فایل بازیابی شد (از {1} مورد یافته‌شده؛ تکراری {2}، ناموفق {3}، تودرتو {4}) در {5}",
                "Done: {0} files recovered (of {1} found; duplicates {2}, failed {3}, nested {4}) in {5}",
                "Fertig: {0} Dateien wiederhergestellt (von {1} gefunden; Duplikate {2}, fehlgeschlagen {3}, verschachtelt {4}) in {5}"
            };
            t["rec.log.report"] = new[]
            {
                "گزارش کامل: {0}",
                "Full report: {0}",
                "Vollständiger Bericht: {0}"
            };
            t["rec.log.nothing"] = new[]
            {
                "هیچ فایل قابل بازیابی پیدا نشد.",
                "No recoverable files were found.",
                "Es wurden keine wiederherstellbaren Dateien gefunden."
            };
            t["rec.col.file"] = new[] { "فایل", "File", "Datei" };
            t["rec.col.type"] = new[] { "نوع", "Type", "Typ" };
            t["rec.col.size"] = new[] { "حجم", "Size", "Größe" };
            t["rec.col.date"] = new[] { "تاریخ", "Date", "Datum" };
            t["rec.col.status"] = new[] { "وضعیت", "Status", "Status" };
            t["rec.status.ready"] = new[]
            {
                "آماده. منبع و پوشه خروجی را انتخاب کنید.",
                "Ready. Choose a source and an output folder.",
                "Bereit. Quelle und Ausgabeordner wählen."
            };
            t["rec.status.starting"] = new[]
            {
                "در حال آماده‌سازی…",
                "Preparing…",
                "Wird vorbereitet…"
            };
            t["rec.status.scanning"] = new[]
            {
                "در حال اسکن… {0} از {1} ({2}٪) — یافته‌ها: {3}",
                "Scanning… {0} of {1} ({2}%) — found: {3}",
                "Suche läuft… {0} von {1} ({2} %) — gefunden: {3}"
            };
            t["rec.status.recovering"] = new[]
            {
                "در حال ذخیره… {0} از {1} فایل — یافته‌ها: {2} — بازیابی‌شده: {3}",
                "Saving… file {0} of {1} — found: {2} — recovered: {3}",
                "Speichern… Datei {0} von {1} — gefunden: {2} — wiederhergestellt: {3}"
            };
            t["rec.status.writing"] = new[]
            {
                "در حال نوشتن گزارش…",
                "Writing report…",
                "Bericht wird geschrieben…"
            };
            t["rec.status.cancelling"] = new[]
            {
                "در حال لغو…",
                "Cancelling…",
                "Wird abgebrochen…"
            };
            t["rec.status.done"] = new[]
            {
                "پایان: {0} فایل بازیابی شد ({1})",
                "Done: {0} files recovered ({1})",
                "Fertig: {0} Dateien wiederhergestellt ({1})"
            };
            t["rec.status.cancelled"] = new[]
            {
                "بازیابی لغو شد.",
                "Recovery cancelled.",
                "Wiederherstellung abgebrochen."
            };
            t["rec.status.failed"] = new[]
            {
                "خطا: {0}",
                "Error: {0}",
                "Fehler: {0}"
            };
            t["rec.drive.removable"] = new[] { "جداشدنی", "Removable", "Wechsel" };
            t["rec.drive.fixed"] = new[] { "ثابت", "Fixed", "Fest" };
            t["rec.dlg.image"] = new[]
            {
                "انتخاب فایل ایمیج",
                "Choose image file",
                "Image-Datei wählen"
            };
            t["rec.dlg.imageFilter"] = new[]
            {
                "فایل‌های ایمیج (*.img;*.bin;*.iso;*.dd;*.raw)|*.img;*.bin;*.iso;*.dd;*.raw|همه فایل‌ها (*.*)|*.*",
                "Image files (*.img;*.bin;*.iso;*.dd;*.raw)|*.img;*.bin;*.iso;*.dd;*.raw|All files (*.*)|*.*",
                "Image-Dateien (*.img;*.bin;*.iso;*.dd;*.raw)|*.img;*.bin;*.iso;*.dd;*.raw|Alle Dateien (*.*)|*.*"
            };
            t["rec.dlg.output"] = new[]
            {
                "انتخاب پوشه خروجی",
                "Choose output folder",
                "Ausgabeordner wählen"
            };
            t["rec.msg.needSource.title"] = new[] { "توجه", "Notice", "Hinweis" };
            t["rec.msg.needSource.body"] = new[]
            {
                "یک درایو یا فایل ایمیج به‌عنوان منبع انتخاب کنید.",
                "Choose a drive or an image file as the source.",
                "Wählen Sie ein Laufwerk oder eine Image-Datei als Quelle."
            };
            t["rec.msg.needOutput.title"] = new[] { "توجه", "Notice", "Hinweis" };
            t["rec.msg.needOutput.body"] = new[]
            {
                "پوشه خروجی را مشخص کنید.",
                "Choose an output folder.",
                "Wählen Sie einen Ausgabeordner."
            };
            t["rec.msg.needType.title"] = new[] { "توجه", "Notice", "Hinweis" };
            t["rec.msg.needType.body"] = new[]
            {
                "حداقل یکی از گزینه‌های عکس یا ویدیو را فعال کنید.",
                "Enable at least one of photos or videos.",
                "Aktivieren Sie mindestens Fotos oder Videos."
            };
            t["rec.msg.conflict.title"] = new[]
            {
                "پوشه خروجی نامعتبر",
                "Invalid output folder",
                "Ungültiger Ausgabeordner"
            };
            t["rec.msg.conflict.body"] = new[]
            {
                "پوشه خروجی نمی‌تواند روی همان درایوی باشد که به‌صورت خام خوانده می‌شود. درایو دیگری انتخاب کنید.",
                "The output folder cannot be on the same drive that is being read raw. Choose another drive.",
                "Der Ausgabeordner darf nicht auf dem Laufwerk liegen, das roh gelesen wird. Wählen Sie ein anderes Laufwerk."
            };
            t["rec.msg.confirm.title"] = new[]
            {
                "تأیید بازیابی",
                "Confirm recovery",
                "Wiederherstellung bestätigen"
            };
            t["rec.msg.confirm.body"] = new[]
            {
                "منبع: {0}\nخروجی: {1}\n\n{2}\nفقط خواندن از منبع انجام می‌شود و هیچ چیزی روی آن نوشته نمی‌شود. ادامه می‌دهید؟",
                "Source: {0}\nOutput: {1}\n\n{2}\nThe source is only read from; nothing is written to it. Continue?",
                "Quelle: {0}\nAusgabe: {1}\n\n{2}\nDie Quelle wird nur gelesen; nichts wird darauf geschrieben. Fortfahren?"
            };
            t["rec.msg.confirm.readOnly"] = new[]
            {
                "برای درایو خام، برنامه باید با دسترسی مدیر اجرا شود.",
                "For a raw drive, the app must be running as administrator.",
                "Für ein Roh-Laufwerk muss die App als Administrator laufen."
            };
            t["rec.msg.access.title"] = new[]
            {
                "دسترسی امکان‌پذیر نیست",
                "Access not possible",
                "Zugriff nicht möglich"
            };
            t["rec.msg.access.body"] = new[]
            {
                "خواندن خام از درایو به دسترسی مدیر نیاز دارد.\n\nبرنامه را با کلیک راست → «Run as administrator» اجرا کنید،\nیا از یک فایل ایمیج (مثل card.img) به‌عنوان منبع استفاده کنید.",
                "Reading a drive raw requires administrator rights.\n\nRight-click the app and choose “Run as administrator”, or use an image file (for example card.img) as the source.",
                "Das rohe Lesen eines Laufwerks erfordert Administratorrechte.\n\nStarten Sie die App per Rechtsklick → „Als Administrator ausführen“ oder verwenden Sie eine Image-Datei (z. B. card.img) als Quelle."
            };
            t["rec.msg.done.title"] = new[]
            {
                "بازیابی تمام شد",
                "Recovery finished",
                "Wiederherstellung beendet"
            };
            t["rec.msg.done.body"] = new[]
            {
                "بازیابی‌شده: {0} فایل ({1})\nتکراری (رد شد): {2}\nناموفق: {3}\nتودرتو (نادیده گرفته شد): {4}\n\nگزارش: {5}",
                "Recovered: {0} files ({1})\nDuplicates skipped: {2}\nFailed: {3}\nNested (ignored): {4}\n\nReport: {5}",
                "Wiederhergestellt: {0} Dateien ({1})\nDuplikate übersprungen: {2}\nFehlgeschlagen: {3}\nVerschachtelt (ignoriert): {4}\n\nBericht: {5}"
            };
            t["rec.state.recovered"] = new[] { "بازیابی‌شده", "Recovered", "Wiederhergestellt" };
            t["rec.state.duplicate"] = new[] { "تکراری", "Duplicate", "Duplikat" };
            t["rec.state.failed"] = new[] { "ناموفق", "Failed", "Fehlgeschlagen" };
            t["rec.state.nested"] = new[] { "تودرتو", "Nested", "Verschachtelt" };
            t["menu.recovery"] = new[] { "ریکاوری", "Recovery", "Wiederherstellung" };
            t["rec.msg.busy"] = new[]
            {
                "ابتدا عملیات جاری را لغو یا تمام کنید.",
                "Finish or cancel the current operation first.",
                "Beenden oder brechen Sie zuerst den laufenden Vorgang ab."
            };

            return t;
        }
    }
}
