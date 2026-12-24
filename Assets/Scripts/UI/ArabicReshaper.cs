using System;
using System.Collections.Generic;
using System.Text;

namespace DesertTribes
{
    /// <summary>
    /// Shapes Arabic text for Unity's legacy Text, which neither connects
    /// Arabic letters nor lays them out right-to-left. Fix() converts logical
    /// Arabic into presentation forms (isolated/final/initial/medial, plus the
    /// lam-alef ligatures) and reorders each line into visual order, keeping
    /// digit and Latin runs in their own left-to-right order inside the line.
    /// Every HUD string must pass through here exactly once, at display time;
    /// game strings themselves stay in proper logical Arabic.
    /// </summary>
    public static class ArabicReshaper
    {
        // Presentation forms per letter: isolated, final, initial, medial.
        // A slot equal to the letter itself means that form does not exist.
        private static readonly Dictionary<char, string> Forms =
            new Dictionary<char, string>
        {
            { '\u0621', "\uFE80\u0621\u0621\u0621" }, // ء
            { '\u0622', "\uFE81\uFE82\u0622\u0622" }, // آ
            { '\u0623', "\uFE83\uFE84\u0623\u0623" }, // أ
            { '\u0624', "\uFE85\uFE86\u0624\u0624" }, // ؤ
            { '\u0625', "\uFE87\uFE88\u0625\u0625" }, // إ
            { '\u0626', "\uFE89\uFE8A\uFE8B\uFE8C" }, // ئ
            { '\u0627', "\uFE8D\uFE8E\u0627\u0627" }, // ا
            { '\u0628', "\uFE8F\uFE90\uFE91\uFE92" }, // ب
            { '\u0629', "\uFE93\uFE94\u0629\u0629" }, // ة
            { '\u062A', "\uFE95\uFE96\uFE97\uFE98" }, // ت
            { '\u062B', "\uFE99\uFE9A\uFE9B\uFE9C" }, // ث
            { '\u062C', "\uFE9D\uFE9E\uFE9F\uFEA0" }, // ج
            { '\u062D', "\uFEA1\uFEA2\uFEA3\uFEA4" }, // ح
            { '\u062E', "\uFEA5\uFEA6\uFEA7\uFEA8" }, // خ
            { '\u062F', "\uFEA9\uFEAA\u062F\u062F" }, // د
            { '\u0630', "\uFEAB\uFEAC\u0630\u0630" }, // ذ
            { '\u0631', "\uFEAD\uFEAE\u0631\u0631" }, // ر
            { '\u0632', "\uFEAF\uFEB0\u0632\u0632" }, // ز
            { '\u0633', "\uFEB1\uFEB2\uFEB3\uFEB4" }, // س
            { '\u0634', "\uFEB5\uFEB6\uFEB7\uFEB8" }, // ش
            { '\u0635', "\uFEB9\uFEBA\uFEBB\uFEBC" }, // ص
            { '\u0636', "\uFEBD\uFEBE\uFEBF\uFEC0" }, // ض
            { '\u0637', "\uFEC1\uFEC2\uFEC3\uFEC4" }, // ط
            { '\u0638', "\uFEC5\uFEC6\uFEC7\uFEC8" }, // ظ
            { '\u0639', "\uFEC9\uFECA\uFECB\uFECC" }, // ع
            { '\u063A', "\uFECD\uFECE\uFECF\uFED0" }, // غ
            { '\u0641', "\uFED1\uFED2\uFED3\uFED4" }, // ف
            { '\u0642', "\uFED5\uFED6\uFED7\uFED8" }, // ق
            { '\u0643', "\uFED9\uFEDA\uFEDB\uFEDC" }, // ك
            { '\u0644', "\uFEDD\uFEDE\uFEDF\uFEE0" }, // ل
            { '\u0645', "\uFEE1\uFEE2\uFEE3\uFEE4" }, // م
            { '\u0646', "\uFEE5\uFEE6\uFEE7\uFEE8" }, // ن
            { '\u0647', "\uFEE9\uFEEA\uFEEB\uFEEC" }, // ه
            { '\u0648', "\uFEED\uFEEE\u0648\u0648" }, // و
            { '\u0649', "\uFEEF\uFEF0\uFBE8\uFBE9" }, // ى
            { '\u064A', "\uFEF1\uFEF2\uFEF3\uFEF4" }, // ي
            { '\u0671', "\uFB50\uFB51\u0671\u0671" }, // ٱ
            { '\u0677', "\uFBDD\u0677\u0677\u0677" }, // ٷ
            { '\u0679', "\uFB66\uFB67\uFB68\uFB69" }, // ٹ
            { '\u067A', "\uFB5E\uFB5F\uFB60\uFB61" }, // ٺ
            { '\u067B', "\uFB52\uFB53\uFB54\uFB55" }, // ٻ
            { '\u067E', "\uFB56\uFB57\uFB58\uFB59" }, // پ
            { '\u067F', "\uFB62\uFB63\uFB64\uFB65" }, // ٿ
            { '\u0680', "\uFB5A\uFB5B\uFB5C\uFB5D" }, // ڀ
            { '\u0683', "\uFB76\uFB77\uFB78\uFB79" }, // ڃ
            { '\u0684', "\uFB72\uFB73\uFB74\uFB75" }, // ڄ
            { '\u0686', "\uFB7A\uFB7B\uFB7C\uFB7D" }, // چ
            { '\u0687', "\uFB7E\uFB7F\uFB80\uFB81" }, // ڇ
            { '\u0688', "\uFB88\uFB89\u0688\u0688" }, // ڈ
            { '\u068C', "\uFB84\uFB85\u068C\u068C" }, // ڌ
            { '\u068D', "\uFB82\uFB83\u068D\u068D" }, // ڍ
            { '\u068E', "\uFB86\uFB87\u068E\u068E" }, // ڎ
            { '\u0691', "\uFB8C\uFB8D\u0691\u0691" }, // ڑ
            { '\u0698', "\uFB8A\uFB8B\u0698\u0698" }, // ژ
            { '\u06A4', "\uFB6A\uFB6B\uFB6C\uFB6D" }, // ڤ
            { '\u06A6', "\uFB6E\uFB6F\uFB70\uFB71" }, // ڦ
            { '\u06A9', "\uFB8E\uFB8F\uFB90\uFB91" }, // ک
            { '\u06AD', "\uFBD3\uFBD4\uFBD5\uFBD6" }, // ڭ
            { '\u06AF', "\uFB92\uFB93\uFB94\uFB95" }, // گ
            { '\u06B1', "\uFB9A\uFB9B\uFB9C\uFB9D" }, // ڱ
            { '\u06B3', "\uFB96\uFB97\uFB98\uFB99" }, // ڳ
            { '\u06BA', "\uFB9E\uFB9F\u06BA\u06BA" }, // ں
            { '\u06BB', "\uFBA0\uFBA1\uFBA2\uFBA3" }, // ڻ
            { '\u06BE', "\uFBAA\uFBAB\uFBAC\uFBAD" }, // ھ
            { '\u06C0', "\uFBA4\uFBA5\u06C0\u06C0" }, // ۀ
            { '\u06C1', "\uFBA6\uFBA7\uFBA8\uFBA9" }, // ہ
            { '\u06C5', "\uFBE0\uFBE1\u06C5\u06C5" }, // ۅ
            { '\u06C6', "\uFBD9\uFBDA\u06C6\u06C6" }, // ۆ
            { '\u06C7', "\uFBD7\uFBD8\u06C7\u06C7" }, // ۇ
            { '\u06C8', "\uFBDB\uFBDC\u06C8\u06C8" }, // ۈ
            { '\u06C9', "\uFBE2\uFBE3\u06C9\u06C9" }, // ۉ
            { '\u06CB', "\uFBDE\uFBDF\u06CB\u06CB" }, // ۋ
            { '\u06CC', "\uFBFC\uFBFD\uFBFE\uFBFF" }, // ی
            { '\u06D0', "\uFBE4\uFBE5\uFBE6\uFBE7" }, // ې
            { '\u06D2', "\uFBAE\uFBAF\u06D2\u06D2" }, // ے
            { '\u06D3', "\uFBB0\uFBB1\u06D3\u06D3" }, // ۓ
        };

        // Lam-alef ligatures: isolated, final.
        private static readonly Dictionary<char, string> LamAlef =
            new Dictionary<char, string>
        {
            { '\u0622', "\uFEF5\uFEF6" }, // lam + madda alef
            { '\u0623', "\uFEF7\uFEF8" }, // lam + hamza-above alef
            { '\u0625', "\uFEF9\uFEFA" }, // lam + hamza-below alef
            { '\u0627', "\uFEFB\uFEFC" }, // lam + alef
        };

        private const char Tatweel = '\u0640';
        private const char Zwj = '\u200D';
        private const char Zwnj = '\u200C';

        private sealed class Cluster
        {
            public char Base;          // logical base character
            public string Marks = "";  // combining marks that follow the glyph
            public string Glyph;       // shaped glyph (or the char itself)
            public int Level;          // bidi level used for visual ordering
            public bool Ligature;      // lam-alef: never joins to the next letter
        }

        public static string Fix(string input)
        {
            if (string.IsNullOrEmpty(input)) return input ?? "";
            string[] lines = input.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n');
            for (int i = 0; i < lines.Length; i++)
                lines[i] = FixLine(lines[i]);
            return string.Join("\n", lines);
        }

        private static string FixLine(string line)
        {
            List<Cluster> clusters = BuildClusters(line);
            Shape(clusters);
            Reorder(clusters);
            var sb = new StringBuilder(line.Length + 4);
            foreach (Cluster c in clusters)
            {
                if (c.Base == Zwj || c.Base == Zwnj) continue;
                sb.Append(c.Glyph);
                sb.Append(c.Marks);
            }
            return sb.ToString();
        }

        // Split into base+marks clusters, dropping bidi control characters
        // and merging lam-alef pairs into a single ligature cluster.
        private static List<Cluster> BuildClusters(string line)
        {
            var raw = new List<Cluster>();
            foreach (char ch in line)
            {
                if (IsBidiControl(ch)) continue;
                if (IsCombiningMark(ch) && raw.Count > 0 &&
                    raw[raw.Count - 1].Base != Zwj && raw[raw.Count - 1].Base != Zwnj)
                {
                    raw[raw.Count - 1].Marks += ch;
                }
                else
                {
                    raw.Add(new Cluster { Base = ch, Glyph = ch.ToString() });
                }
            }

            var clusters = new List<Cluster>(raw.Count);
            for (int i = 0; i < raw.Count; i++)
            {
                Cluster c = raw[i];
                if (c.Base == '\u0644' && i + 1 < raw.Count &&
                    LamAlef.ContainsKey(raw[i + 1].Base))
                {
                    c.Ligature = true;
                    c.Marks += raw[i + 1].Marks;
                    c.Glyph = LamAlef[raw[i + 1].Base]; // resolved in Shape()
                    clusters.Add(c);
                    i++; // consume the alef
                }
                else
                {
                    clusters.Add(c);
                }
            }
            return clusters;
        }

        private static void Shape(List<Cluster> clusters)
        {
            for (int i = 0; i < clusters.Count; i++)
            {
                Cluster c = clusters[i];
                bool joinsPrev = JoinsToPrevious(clusters, i);
                if (c.Ligature)
                {
                    c.Glyph = c.Glyph[joinsPrev ? 1 : 0].ToString();
                    continue;
                }
                string forms;
                if (!Forms.TryGetValue(c.Base, out forms)) continue;
                bool joinsNext = JoinsToNext(clusters, i);
                int slot = joinsPrev && joinsNext ? 3
                         : joinsPrev ? 1
                         : joinsNext ? 2
                         : 0;
                char glyph = forms[slot];
                if (glyph == c.Base && slot != 0) glyph = forms[joinsPrev ? 1 : 0];
                c.Glyph = glyph.ToString();
            }
        }

        // Does cluster i connect to the letter before it (logical order)?
        private static bool JoinsToPrevious(List<Cluster> clusters, int i)
        {
            Cluster c = clusters[i];
            if (!CanJoinToPrevious(c)) return false;
            for (int j = i - 1; j >= 0; j--)
            {
                if (clusters[j].Base == Zwj) return true;
                if (clusters[j].Base == Zwnj) return false;
                if (IsArabicLetter(clusters[j].Base))
                    return CanJoinToNext(clusters[j]);
                return false;
            }
            return false;
        }

        // Does cluster i connect to the letter after it (logical order)?
        private static bool JoinsToNext(List<Cluster> clusters, int i)
        {
            Cluster c = clusters[i];
            if (!CanJoinToNext(c)) return false;
            for (int j = i + 1; j < clusters.Count; j++)
            {
                if (clusters[j].Base == Zwj) return true;
                if (clusters[j].Base == Zwnj) return false;
                if (IsArabicLetter(clusters[j].Base))
                    return CanJoinToPrevious(clusters[j]);
                return false;
            }
            return false;
        }

        // Dual-joining letters connect on both sides; right-joining letters
        // (alef, dal, reh, waw, teh marbuta, ...) never connect forward.
        private static bool CanJoinToNext(Cluster c)
        {
            if (c.Ligature) return false;
            if (c.Base == Tatweel) return true;
            if (c.Base == '\u0649') return false; // alef maksura is right-joining
            string forms;
            return Forms.TryGetValue(c.Base, out forms) && forms[2] != c.Base;
        }

        private static bool CanJoinToPrevious(Cluster c)
        {
            if (c.Base == Tatweel) return true;
            string forms;
            return Forms.TryGetValue(c.Base, out forms) && forms[1] != c.Base;
        }

        private static bool IsArabicLetter(char ch)
        {
            return Forms.ContainsKey(ch) || ch == Tatweel;
        }

        // Simplified bidi reordering for HUD lines: Arabic is the base
        // direction when present; digit/Latin runs keep their inner order.
        private static void Reorder(List<Cluster> clusters)
        {
            bool hasArabic = false;
            foreach (Cluster c in clusters)
                if (ClassOf(c.Base) == 'R') { hasArabic = true; break; }
            if (!hasArabic) return;

            for (int i = 0; i < clusters.Count; i++)
            {
                char cls = ClassOf(clusters[i].Base);
                if (cls == 'R') clusters[i].Level = 1;
                else if (cls == 'L' || cls == 'E') clusters[i].Level = 2;
                else clusters[i].Level = ResolveNeutral(clusters, i);
            }

            // Mirror brackets so pairs still face each other after reversal.
            foreach (Cluster c in clusters)
            {
                char mirrored = Mirror(c.Base);
                if (mirrored != c.Base) c.Glyph = mirrored.ToString();
            }

            for (int level = 2; level >= 1; level--)
            {
                int i = 0;
                while (i < clusters.Count)
                {
                    if (clusters[i].Level < level) { i++; continue; }
                    int j = i;
                    while (j < clusters.Count && clusters[j].Level >= level) j++;
                    clusters.Reverse(i, j - i);
                    i = j;
                }
            }
        }

        private static int ResolveNeutral(List<Cluster> clusters, int i)
        {
            char prev = StrongBefore(clusters, i);
            char next = StrongAfter(clusters, i);
            // Digits beside Arabic behave as Arabic for neutral resolution;
            // digits beside Latin (or alone) stay left-to-right.
            if (prev == 'E') prev = next == 'R' ? 'R' : 'L';
            if (next == 'E') next = prev == 'R' ? 'R' : 'L';
            if (prev == 'L' && next == 'L') return 2;
            return 1; // base direction of an Arabic line
        }

        private static char StrongBefore(List<Cluster> clusters, int i)
        {
            for (int j = i - 1; j >= 0; j--)
            {
                char cls = ClassOf(clusters[j].Base);
                if (cls != 'N') return cls;
            }
            return 'R';
        }

        private static char StrongAfter(List<Cluster> clusters, int i)
        {
            for (int j = i + 1; j < clusters.Count; j++)
            {
                char cls = ClassOf(clusters[j].Base);
                if (cls != 'N') return cls;
            }
            return 'R';
        }

        // R = Arabic, L = Latin, E = European/Arabic-Indic digits, N = neutral.
        private static char ClassOf(char ch)
        {
            if ((ch >= '0' && ch <= '9') ||
                (ch >= '\u0660' && ch <= '\u0669') ||
                (ch >= '\u06F0' && ch <= '\u06F9')) return 'E';
            if ((ch >= 'A' && ch <= 'Z') || (ch >= 'a' && ch <= 'z') ||
                (ch >= '\u00C0' && ch <= '\u024F')) return 'L';
            if ((ch >= '\u0600' && ch <= '\u06FF' &&
                 ch != '\u060C' && ch != '\u061B' && ch != '\u061F') ||
                (ch >= '\uFB50' && ch <= '\uFDFF') ||
                (ch >= '\uFE70' && ch <= '\uFEFF')) return 'R';
            return 'N';
        }

        private static char Mirror(char ch)
        {
            switch (ch)
            {
                case '(': return ')';
                case ')': return '(';
                case '[': return ']';
                case ']': return '[';
                case '{': return '}';
                case '}': return '{';
                case '<': return '>';
                case '>': return '<';
                default: return ch;
            }
        }

        private static bool IsCombiningMark(char ch)
        {
            return (ch >= '\u064B' && ch <= '\u065F') ||
                   ch == '\u0670' ||
                   (ch >= '\u06D6' && ch <= '\u06DC') ||
                   (ch >= '\u06DF' && ch <= '\u06E4') ||
                   (ch >= '\u06E7' && ch <= '\u06E8') ||
                   (ch >= '\u06EA' && ch <= '\u06ED');
        }

        private static bool IsBidiControl(char ch)
        {
            return ch == '\u200E' || ch == '\u200F' ||
                   (ch >= '\u202A' && ch <= '\u202E') ||
                   (ch >= '\u2066' && ch <= '\u2069') ||
                   ch == '\uFEFF';
        }
    }
}
