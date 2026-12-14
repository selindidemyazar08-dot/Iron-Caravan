using NUnit.Framework;
using System.IO;
using System.Text.RegularExpressions;
using UnityEngine;

public class BannedApiTests
{
    [Test]
    public void GameplayCode_DoesNotUseBannedApis()
    {
        string scriptsPath = Path.Combine(
            Application.dataPath, "_Project/Scripts");

        Assert.IsTrue(Directory.Exists(scriptsPath));

        string[] bannedPatterns =
        {
            @"\bStack\s*<",
            @"\bQueue\s*<",
            @"\bLinkedList\s*<",
            @"\bPriorityQueue\s*<",
            @"\.\s*Sort\s*\(",
            @"\bOrderBy\s*(?:<|\()",
            @"\bOrderByDescending\s*(?:<|\()"
        };

        string[] folders =
        {
            "Collections",
            "Simulation",
            "Runtime"
        };

        foreach (string folder in folders)
        {
            string path = Path.Combine(scriptsPath, folder);

            string[] files = Directory.GetFiles(
                path, "*.cs", SearchOption.AllDirectories);

            foreach (string file in files)
            {
                string code = File.ReadAllText(file);

                foreach (string pattern in bannedPatterns)
                {
                    Assert.IsFalse(
                        Regex.IsMatch(code, pattern),
                        "Banned API detected in: " + file
                        + "\nPattern: " + pattern);
                }
            }
        }
    }
}