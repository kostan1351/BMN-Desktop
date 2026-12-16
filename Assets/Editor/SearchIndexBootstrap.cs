using System.IO;
using UnityEditor;
using UnityEngine;

internal static class SearchIndexBootstrap
{
    private const string DefaultIndexSettings = @"{
    ""name"": ""Assets"",
    ""roots"": [""Assets""],
    ""includes"": [],
    ""excludes"": [""Assets/Temp/"", ""Assets/External/""],
    ""options"": {
        ""types"": true,
        ""properties"": true,
        ""extended"": false,
        ""dependencies"": true
    },
    ""baseScore"": 999
}";

    [InitializeOnLoadMethod]
    private static void EnsureDefaultIndex()
    {
        if (AssetDatabase.IsAssetImportWorkerProcess())
        {
            return;
        }

        string settingsDirectory = Path.Combine(Application.dataPath, "..", "UserSettings");
        string indexPath = Path.Combine(settingsDirectory, "Search.index");
        if (File.Exists(indexPath))
        {
            return;
        }

        // Unity 6.4 skips creating the default index when Play Mode starts during Editor startup.
        Directory.CreateDirectory(settingsDirectory);
        using var indexStream = new FileStream(indexPath, FileMode.CreateNew, FileAccess.Write);
        using var indexWriter = new StreamWriter(indexStream);
        indexWriter.Write(DefaultIndexSettings);
    }
}
