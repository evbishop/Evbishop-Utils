#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace Evbishop.Editor.Texture_Batch_Editor
{
    public partial class TextureBatchEditor
    {
        private const string GROUP_FOLDERS = "Search from folders";

        [SerializeField] private string[] searchFolders;

        private void CrawlTexturesInFolders(TextureAction action, bool isOn = false, int value = 0)
        {
            string[] guids = AssetDatabase.FindAssets("t:texture", searchFolders);
            int count = 0;
            try
            {
                AssetDatabase.StartAssetEditing();
                for (int i = 0; i < guids.Length; i++)
                {
                    string path = AssetDatabase.GUIDToAssetPath(guids[i]);
                    TextureImporter textureImporter = AssetImporter.GetAtPath(path) as TextureImporter;
                    if (textureImporter)
                    {
                        if (!textureImporterTypes.Contains(textureImporter.textureType))
                            continue;

                        action(isOn, value, textureImporter, path, ref count);
                    }
                }
            }
            finally
            {
                AssetDatabase.StopAssetEditing();
                Debug.Log($"{count} textures processed");
            }
        }

        private void CountTexturesFolders()
        {
            CrawlTexturesInFolders((bool _, int _, TextureImporter _, string _, ref int count) =>
            {
                count++;
            });
        }

        private void SetCrunchCompressionFolders(bool isOn, int quality)
        {
            CrawlTexturesInFolders(SetCrunchCompression, isOn, quality);
        }

        private void SetMipStreamingFolder(bool isOn, int priority)
        {
            CrawlTexturesInFolders(SetMipStreaming, isOn, priority);
        }
    }
}
#endif
