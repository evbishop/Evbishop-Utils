#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Evbishop.Editor.Texture_Batch_Editor
{
    public partial class TextureBatchEditor : EditorWindow
    {
        private const string WINDOW = "Tools/Texture Batch Editor";
        private const string COUNT_TEXTURES = "Count textures";
        private const string SET_CRUNCH_COMPRESSION = "Set crunch compression";
        private const string SET_MIP_STREAMING = "Set mip streaming";

        private static readonly string[] s_tabs = { GROUP_BUILD, GROUP_FOLDERS };

        [SerializeField] private List<TextureImporterType> textureImporterTypes = new() { TextureImporterType.Default };
        [SerializeField] private int tab;
        [SerializeField] private bool isCrunchCompressionOn;
        [SerializeField, Range(0, 100)] private int crunchQuality = 75;
        [SerializeField] private bool isMipStreamingOn;
        [SerializeField] private int mipStreamingPriority;

        private SerializedObject _serializedObject;
        private Vector2 _scroll;

        private delegate void TextureAction(bool isOn, int value, TextureImporter texture, string path, ref int count);

        [MenuItem(WINDOW)]
        private static void OpenWindow()
        {
            GetWindow<TextureBatchEditor>().Show();
        }

        private void OnEnable()
        {
            _serializedObject = new SerializedObject(this);
        }

        private void OnGUI()
        {
            _serializedObject.Update();
            EditorGUIUtility.labelWidth = 230f;
            using var scroll = new EditorGUILayout.ScrollViewScope(_scroll);
            _scroll = scroll.scrollPosition;

            DrawField(nameof(textureImporterTypes));
            tab = GUILayout.Toolbar(tab, s_tabs);
            bool isBuildTab = tab == 0;
            if (isBuildTab)
            {
                DrawField(nameof(useManuallyCopiedBuildReport));
                DrawField(nameof(filterFolders));
            }
            else
            {
                DrawField(nameof(searchFolders));
            }

            DrawButton(COUNT_TEXTURES, isBuildTab ? CountTexturesInBuild : CountTexturesFolders);

            EditorGUILayout.Space();
            DrawField(nameof(isCrunchCompressionOn));
            DrawField(nameof(crunchQuality));
            DrawButton(SET_CRUNCH_COMPRESSION, () =>
            {
                if (isBuildTab)
                    SetCrunchCompressionBuild(isCrunchCompressionOn, crunchQuality);
                else
                    SetCrunchCompressionFolders(isCrunchCompressionOn, crunchQuality);
            });

            EditorGUILayout.Space();
            DrawField(nameof(isMipStreamingOn));
            DrawField(nameof(mipStreamingPriority));
            DrawButton(SET_MIP_STREAMING, () =>
            {
                if (isBuildTab)
                    SetMipStreamingBuild(isMipStreamingOn, mipStreamingPriority);
                else
                    SetMipStreamingFolder(isMipStreamingOn, mipStreamingPriority);
            });
            _serializedObject.ApplyModifiedProperties();
        }

        private void DrawField(string name)
            => EditorGUILayout.PropertyField(_serializedObject.FindProperty(name), true);

        private void DrawButton(string label, Action action)
        {
            if (!GUILayout.Button(label))
                return;

            _serializedObject.ApplyModifiedProperties();
            EditorApplication.delayCall += () => action();
        }

        private void SetCrunchCompression(bool isOn, int quality, TextureImporter textureImporter,
            string path, ref int count)
        {
            if (isOn == textureImporter.crunchedCompression &&
                (!isOn || (isOn && quality == textureImporter.compressionQuality)))
                return;

            textureImporter.crunchedCompression = isOn;
            textureImporter.compressionQuality = quality;
            AssetDatabase.ImportAsset(path);
            count++;
        }

        private void SetMipStreaming(bool isOn, int priority, TextureImporter textureImporter,
            string path, ref int count)
        {
            if (isOn == textureImporter.streamingMipmaps &&
                (!isOn || (isOn && priority == textureImporter.streamingMipmapsPriority)))
                return;

            textureImporter.streamingMipmaps = isOn;
            textureImporter.streamingMipmapsPriority = priority;
            AssetDatabase.ImportAsset(path);
            count++;
        }
    }
}
#endif
