using System;
using System.IO;
using Xunit;

namespace AutoRatMarker.Core.Tests
{
    public class ModManifestTests
    {
        private static string ModSourceFolder()
        {
            var directory = new DirectoryInfo(AppContext.BaseDirectory);
            while (directory != null && !File.Exists(Path.Combine(directory.FullName, "AutoRatMarker.sln")))
            {
                directory = directory.Parent;
            }
            if (directory == null)
            {
                throw new DirectoryNotFoundException("AutoRatMarker.sln not found above " + AppContext.BaseDirectory);
            }
            return Path.Combine(directory.FullName, "mod");
        }

        [Fact]
        public void Game_mod_loader_accepts_the_shipped_manifest()
        {
            var manifest = ModLoader.ParseManifestForTools(ModSourceFolder(), out var problem);

            Assert.Null(problem);
            Assert.NotNull(manifest);
            Assert.Equal("auto-rat-marker", manifest.ID);
            Assert.Equal(new[] { "AutoRatMarker.dll" }, manifest.Assemblies);
            Assert.Empty(manifest.Capabilities);
        }
    }
}
