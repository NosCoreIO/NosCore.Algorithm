//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace NosCore.Algorithm.Tests
{
    [TestClass]
    public partial class ReadmeTests
    {
        [TestMethod]
        public void TheReadmeListsEveryGeneratedTable()
        {
            var root = RepositoryRoot();
            var tables = Directory.GetFiles(Path.Combine(root, "documentation"), "*.verified.md")
                .Select(Path.GetFileName).Order().ToArray();
            var listed = TableLink().Matches(File.ReadAllText(Path.Combine(root, "README.md")))
                .Select(link => link.Groups[1].Value).Order().ToArray();

            CollectionAssert.AreEqual(tables, listed,
                $"not in the readme: {string.Join(", ", tables.Except(listed))}; gone from documentation/: {string.Join(", ", listed.Except(tables))}");
        }

        [GeneratedRegex(@"\]\(documentation/([^)]+\.verified\.md)\)")]
        private static partial Regex TableLink();

        private static string RepositoryRoot([CallerFilePath] string file = "") =>
            Path.GetFullPath(Path.Combine(Path.GetDirectoryName(file) ?? "", "..", ".."));
    }
}
