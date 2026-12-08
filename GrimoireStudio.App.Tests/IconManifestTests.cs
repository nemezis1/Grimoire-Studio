using System.Security.Cryptography;
using System.Text.Json;

namespace GrimoireStudio.App.Tests;

/// <summary>The icon manifest the build writes next to the served data (wwwroot/data/icons.json), for apps such as Blood.</summary>
public class IconManifestTests
{
    private static readonly string Repository = Directory.GetParent(DataFolderHandler.DataPath)!.FullName;

    [Fact]
    public void Manifest_Should_ListEveryIconWithItsHash_When_Built()
    {
        var manifest = Path.Combine(Repository, "Grimoire Studio", "wwwroot", "data", "icons.json");
        using var json = JsonDocument.Parse(File.ReadAllText(manifest));

        foreach (var (section, folder) in new[] { ("icons", "icons"), ("editions", "editions") })
        {
            var hashes = json.RootElement.GetProperty(section).EnumerateObject().ToDictionary(p => p.Name, p => p.Value.GetString());
            var files = Directory.GetFiles(Path.Combine(DataFolderHandler.DataPath, folder), "*.png");

            Assert.Equal(files.Select(Path.GetFileNameWithoutExtension).Order(), hashes.Keys.Order());
            foreach (var file in files)
            {
                Assert.Equal(Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(file))), hashes[Path.GetFileNameWithoutExtension(file)]);
            }
        }
    }
}
