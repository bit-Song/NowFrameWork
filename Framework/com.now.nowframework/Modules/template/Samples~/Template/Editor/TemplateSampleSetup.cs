using System.IO;
using UnityEditor;
using UnityEditor.AddressableAssets;
using UnityEditor.AddressableAssets.Settings;
using UnityEngine;

namespace NowFrameWork.Template.Sample.Editor
{
    /// <summary>把示例资源登记为 Addressables，并把模板场景加入构建列表。</summary>
    public static class TemplateSampleSetup
    {
        [MenuItem("NowFrameWork/Template/配置示例工程")]
        public static void Setup()
        {
            string root = FindRoot();
            if (root == null) { Debug.LogError("[Template] 找不到示例目录"); return; }

            AddressableAssetSettings settings = AddressableAssetSettingsDefaultObject.Settings;
            if (settings == null) { Debug.LogError("[Template] 请先初始化 Addressables"); return; }

            Add(settings, root + "/Game/FrameworkTemplate/Content/Home.prefab", "FrameworkTemplate/UI/Home");
            Add(settings, root + "/Game/FrameworkTemplate/Content/Modules.prefab", "FrameworkTemplate/UI/Modules");
            Add(settings, root + "/Game/FrameworkTemplate/Content/Settings.prefab", "FrameworkTemplate/UI/Settings");
            Add(settings, root + "/Game/FrameworkTemplate/Content/Toast.prefab", "FrameworkTemplate/UI/Toast");
            Add(settings, root + "/Game/FrameworkTemplate/Content/Cube.prefab", "FrameworkTemplate/Prefab");
            Add(settings, root + "/Game/FrameworkTemplate/Content/ExampleConfig.txt", "FrameworkTemplate/Config");
            Add(settings, root + "/Game/FrameworkTemplate/Content/FrameworkTemplateFixture.scene", "FrameworkTemplate/Scene");
            Add(settings, root + "/Game/FrameworkTemplate/Content/bgm.wav", "audio/bgm");
            Add(settings, root + "/Game/FrameworkTemplate/Content/sfx.wav", "audio/sfx");

            AssetDatabase.SaveAssets();
            AddScene(root + "/Scenes/Template.scene");

            Debug.Log("[Template] 示例配置完成，打开 Scenes/Template.scene 后 Play。");
        }

        static void Add(AddressableAssetSettings settings, string path, string address)
        {
            string guid = AssetDatabase.AssetPathToGUID(path);
            if (string.IsNullOrEmpty(guid)) { Debug.LogWarning("[Template] 缺少资源: " + path); return; }

            AddressableAssetEntry entry = settings.FindAssetEntry(guid) ?? settings.CreateOrMoveEntry(guid, settings.DefaultGroup);
            entry.address = address;
        }

        static void AddScene(string path)
        {
            string guid = AssetDatabase.AssetPathToGUID(path);
            if (string.IsNullOrEmpty(guid)) return;

            var scenes = new System.Collections.Generic.List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            scenes.RemoveAll(scene => scene.path == path);
            scenes.Insert(0, new EditorBuildSettingsScene(path, true));
            EditorBuildSettings.scenes = scenes.ToArray();
            AssetDatabase.SaveAssets();
        }

        static string FindRoot()
        {
            string[] guids = AssetDatabase.FindAssets("TemplateSampleSetup t:MonoScript");
            if (guids.Length == 0) return null;
            string script = AssetDatabase.GUIDToAssetPath(guids[0]);
            string editor = Path.GetDirectoryName(script);
            return Path.GetDirectoryName(editor).Replace('\\', '/');
        }
    }
}
