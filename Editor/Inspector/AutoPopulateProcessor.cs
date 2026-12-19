using Evbishop.Runtime.Inspector;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEditor;
using Object = UnityEngine.Object;

namespace Evbishop.Editor.Inspector
{
    public class AutoPopulateProcessor : AssetPostprocessor
    {
        private static void OnPostprocessAllAssets(string[] imported, string[] deleted, string[] moved, string[] movedFrom)
        {
            var added = imported.Concat(moved).Where(IsAsset).ToArray();
            var removed = deleted.Concat(movedFrom).Where(IsAsset).ToArray();
            if (added.Length == 0 && removed.Length == 0)
                return;

            foreach (var field in TypeCache.GetFieldsWithAttribute<AutoPopulateAttribute>())
            {
                string folder = field.GetCustomAttribute<AutoPopulateAttribute>().Folder;
                bool isRemoving = removed.Any(path => IsInside(path, folder));
                if (isRemoving || added.Any(path => IsInside(path, folder)))
                    Populate(field, folder, isRemoving);
            }
        }

        private static bool IsAsset(string path) => path.EndsWith(".asset", StringComparison.OrdinalIgnoreCase);

        private static bool IsInside(string path, string folder)
            => path.StartsWith(folder + "/", StringComparison.OrdinalIgnoreCase);

        private static void Populate(FieldInfo field, string folder, bool isRemoving)
        {
            if (!AssetDatabase.IsValidFolder(folder))
                return;

            var assets = AssetDatabase.FindAssets($"t:{field.FieldType.GetGenericArguments()[0].Name}", new[] { folder })
                .Select(AssetDatabase.GUIDToAssetPath)
                .OrderBy(path => path, StringComparer.Ordinal)
                .Select(AssetDatabase.LoadMainAssetAtPath)
                .Where(asset => asset != null)
                .ToArray();
            foreach (string guid in AssetDatabase.FindAssets($"t:{field.DeclaringType.Name}"))
            {
                var owner = AssetDatabase.LoadAssetAtPath(AssetDatabase.GUIDToAssetPath(guid), field.DeclaringType);
                if (owner != null)
                    Populate(new SerializedObject(owner), field.Name, assets, isRemoving);
            }
        }

        private static void Populate(SerializedObject owner, string listPath, Object[] assets, bool isRemoving)
        {
            var list = owner.FindProperty(listPath);
            var listed = new HashSet<Object>();
            for (int i = list.arraySize - 1; i >= 0; i--)
            {
                var asset = list.GetArrayElementAtIndex(i).objectReferenceValue;
                if (asset != null)
                    listed.Add(asset);
                else if (isRemoving)
                    list.DeleteArrayElementAtIndex(i);
            }

            foreach (var asset in assets.Where(asset => !listed.Contains(asset)))
            {
                list.arraySize++;
                list.GetArrayElementAtIndex(list.arraySize - 1).objectReferenceValue = asset;
            }

            if (owner.ApplyModifiedPropertiesWithoutUndo())
                AssetDatabase.SaveAssetIfDirty(owner.targetObject);
        }
    }
}
