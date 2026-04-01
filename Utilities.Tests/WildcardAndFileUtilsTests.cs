using System.IO;
using System.Text.RegularExpressions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Utilities;

namespace Utilities.Tests
{
    [TestClass]
    public class WildcardTests
    {
        // ---------- WildcardToRegex pattern conversion ----------

        [TestMethod]
        public void WildcardToRegex_AsteriskBecomesNonGreedyDotStar()
        {
            string regex = Wildcard.WildcardToRegex("*.txt");
            StringAssert.Contains(regex, ".*?");
        }

        [TestMethod]
        public void WildcardToRegex_QuestionMarkBecomesAnySingleChar()
        {
            string regex = Wildcard.WildcardToRegex("file?.txt");
            StringAssert.Contains(regex, ".");
        }

        // ---------- IsMatch (static) ----------

        [TestMethod]
        public void IsMatch_ExactFilename_ReturnsTrue()
        {
            Assert.IsTrue(Wildcard.IsMatch("report.pdf", "report.pdf"));
        }

        [TestMethod]
        public void IsMatch_AsteriskMatchesAnySequence()
        {
            Assert.IsTrue(Wildcard.IsMatch("report_2024.pdf", "*.pdf"));
        }

        [TestMethod]
        public void IsMatch_AsteriskDoesNotMatchExtension()
        {
            Assert.IsFalse(Wildcard.IsMatch("report.docx", "*.pdf"));
        }

        [TestMethod]
        public void IsMatch_QuestionMarkMatchesSingleChar()
        {
            Assert.IsTrue(Wildcard.IsMatch("file1.txt", "file?.txt"));
        }

        [TestMethod]
        public void IsMatch_QuestionMarkDoesNotMatchMultipleChars()
        {
            Assert.IsFalse(Wildcard.IsMatch("file12.txt", "file?.txt"));
        }

        [TestMethod]
        public void IsMatch_StaticMethod_IsCaseSensitiveByDefault()
        {
            // The static IsMatch uses RegexOptions.None, so it is case-sensitive
            Assert.IsFalse(Wildcard.IsMatch("REPORT.PDF", "*.pdf"));
        }

        [TestMethod]
        public void Instance_IsMatch_WithCaseSensitiveFalse_MatchesUpperCase()
        {
            // Pass caseSensitive: false explicitly to get the IgnoreCase overload
            var wildcard = new Wildcard("*.pdf", caseSensitive: false);
            Assert.IsTrue(wildcard.IsMatch("REPORT.PDF"));
        }

        [TestMethod]
        public void IsMatch_CaseSensitiveOption_FailsOnWrongCase()
        {
            Assert.IsFalse(Wildcard.IsMatch("REPORT.PDF", "*.pdf", RegexOptions.None | RegexOptions.None));
            // Use the constructor overload to enforce case sensitivity
            var wildcard = new Wildcard("*.pdf", caseSensitive: true);
            Assert.IsFalse(wildcard.IsMatch("REPORT.PDF"));
        }

        [TestMethod]
        public void IsMatch_EmptyPattern_MatchesAnyString()
        {
            // An empty regex matches at every position, so any input is a match
            Assert.IsTrue(Wildcard.IsMatch("", ""));
            Assert.IsTrue(Wildcard.IsMatch("anything", ""));
        }

        [TestMethod]
        public void IsMatch_AsteriskAloneMatchesEverything()
        {
            Assert.IsTrue(Wildcard.IsMatch("anything.exe", "*"));
            Assert.IsTrue(Wildcard.IsMatch("", "*"));
        }

        // ---------- Instance IsMatch ----------

        [TestMethod]
        public void Instance_IsMatch_AsteriskWildcard()
        {
            var wildcard = new Wildcard("log_*.txt");
            Assert.IsTrue(wildcard.IsMatch("log_2024.txt"));
            Assert.IsFalse(wildcard.IsMatch("log_2024.csv"));
        }

        [TestMethod]
        public void Instance_IsMatch_MultipleWildcards()
        {
            var wildcard = new Wildcard("*report*");
            Assert.IsTrue(wildcard.IsMatch("monthly_report_final"));
            Assert.IsFalse(wildcard.IsMatch("invoice_2024"));
        }
    }

    [TestClass]
    public class FileUtilsTests
    {
        // ---------- MatchesFile ----------

        [TestMethod]
        public void MatchesFile_WildcardPattern_MatchesCorrectly()
        {
            Assert.IsTrue(FileUtils.MatchesFile(@"C:\logs\app.log", "*.log"));
        }

        [TestMethod]
        public void MatchesFile_WildcardPattern_DoesNotMatchWrongExtension()
        {
            Assert.IsFalse(FileUtils.MatchesFile(@"C:\logs\app.txt", "*.log"));
        }

        [TestMethod]
        public void MatchesFile_QuestionMarkPattern_MatchesSingleChar()
        {
            Assert.IsTrue(FileUtils.MatchesFile(@"C:\app\log1.txt", "log?.txt"));
        }

        [TestMethod]
        public void MatchesFile_MultiplePatterns_MatchesAny()
        {
            string[] patterns = { "*.log", "*.txt" };
            Assert.IsTrue(FileUtils.MatchesFile(@"C:\logs\app.txt", patterns));
            Assert.IsTrue(FileUtils.MatchesFile(@"C:\logs\app.log", patterns));
            Assert.IsFalse(FileUtils.MatchesFile(@"C:\logs\app.exe", patterns));
        }

        [TestMethod]
        public void MatchesFile_CaseSensitive_FailsOnWrongCase()
        {
            Assert.IsFalse(FileUtils.MatchesFile(@"C:\logs\APP.LOG", "*.log", caseSensitive: true));
        }

        [TestMethod]
        public void MatchesFile_CaseInsensitive_MatchesAnyCase()
        {
            Assert.IsTrue(FileUtils.MatchesFile(@"C:\logs\APP.LOG", "*.log", caseSensitive: false));
        }

        // ---------- MatchesFolder ----------

        [TestMethod]
        public void MatchesFolder_WildcardPattern_MatchesSubfolder()
        {
            // MatchesFolder strips the filename via Path.GetDirectoryName
            Assert.IsTrue(FileUtils.MatchesFolder(@"C:\logs\debug\app.log", "*debug*"));
        }

        [TestMethod]
        public void MatchesFolder_WildcardPattern_DoesNotMatchMismatch()
        {
            Assert.IsFalse(FileUtils.MatchesFolder(@"C:\logs\release\app.log", "*debug*"));
        }

        [TestMethod]
        public void MatchesFolder_MultiplePatterns_MatchesAny()
        {
            string[] patterns = { "*debug*", "*release*" };
            Assert.IsTrue(FileUtils.MatchesFolder(@"C:\app\debug\file.dll", patterns));
            Assert.IsTrue(FileUtils.MatchesFolder(@"C:\app\release\file.dll", patterns));
            Assert.IsFalse(FileUtils.MatchesFolder(@"C:\app\staging\file.dll", patterns));
        }
    }
}
