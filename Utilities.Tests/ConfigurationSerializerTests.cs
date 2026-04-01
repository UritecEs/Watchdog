using System;
using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Utilities;

namespace Utilities.Tests
{
    [TestClass]
    public class ConfigurationSerializerTests
    {
        private string _tempFile;

        [TestInitialize]
        public void SetUp()
        {
            _tempFile = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName() + ".json");
        }

        [TestCleanup]
        public void TearDown()
        {
            if (File.Exists(_tempFile))
                File.Delete(_tempFile);
        }

        // ---------- round-trip tests ----------

        [TestMethod]
        public void RoundTrip_StringProperty_ReturnsSameValue()
        {
            var original = new SampleConfig { Name = "TestApp", Value = 42 };
            var serializer = new ConfigurationSerializer<SampleConfig>(_tempFile, original);

            var restored = serializer.Deserialize();

            Assert.AreEqual(original.Name, restored.Name);
            Assert.AreEqual(original.Value, restored.Value);
        }

        [TestMethod]
        public void RoundTrip_DefaultValues_ReturnsSameValues()
        {
            var original = new SampleConfig();
            var serializer = new ConfigurationSerializer<SampleConfig>(_tempFile, original);

            var restored = serializer.Deserialize();

            Assert.AreEqual(original.Name, restored.Name);
            Assert.AreEqual(original.Value, restored.Value);
        }

        [TestMethod]
        public void RoundTrip_UpdatedConfig_ReflectsNewValues()
        {
            var initial = new SampleConfig { Name = "v1", Value = 1 };
            var serializer = new ConfigurationSerializer<SampleConfig>(_tempFile, initial);

            var updated = new SampleConfig { Name = "v2", Value = 2 };
            serializer.Serialize(updated);
            var restored = serializer.Deserialize();

            Assert.AreEqual("v2", restored.Name);
            Assert.AreEqual(2, restored.Value);
        }

        // ---------- file-creation tests ----------

        [TestMethod]
        public void Constructor_WithConfig_CreatesFileWhenMissing()
        {
            Assert.IsFalse(File.Exists(_tempFile), "Pre-condition: file must not exist yet.");

            var config = new SampleConfig { Name = "Init", Value = 99 };
            new ConfigurationSerializer<SampleConfig>(_tempFile, config);

            Assert.IsTrue(File.Exists(_tempFile));
        }

        [TestMethod]
        public void Constructor_WithConfig_DoesNotOverwriteExistingFile()
        {
            var existing = new SampleConfig { Name = "Existing", Value = 7 };
            var serializer = new ConfigurationSerializer<SampleConfig>(_tempFile, existing);

            // Second construction with different data should leave the file untouched
            var other = new SampleConfig { Name = "Other", Value = 100 };
            new ConfigurationSerializer<SampleConfig>(_tempFile, other);

            var restored = serializer.Deserialize();
            Assert.AreEqual("Existing", restored.Name);
        }

        // ---------- helper type ----------

        private class SampleConfig
        {
            public string Name { get; set; }
            public int Value { get; set; }
        }
    }
}
