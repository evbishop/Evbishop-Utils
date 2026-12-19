using Evbishop.Runtime.Inspector;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace Evbishop.Editor.Inspector
{
    public abstract class FallbackEditor : UnityEditor.Editor
    {
        public override VisualElement CreateInspectorGUI()
        {
            if (target == null)
                return null;

            var root = new VisualElement();
            InspectorElement.FillDefaultInspector(root, serializedObject, this);
            MoveIntoFoldouts(root);

            var footer = new InspectorFooter(serializedObject);
            if (!footer.IsEmpty)
                root.Add(new IMGUIContainer(footer.Draw));
            return root;
        }

        private void MoveIntoFoldouts(VisualElement root)
        {
            var type = target.GetType();
            var foldouts = new Dictionary<string, Foldout>();
            foreach (var field in root.Children().OfType<PropertyField>().ToArray())
            {
                string name = InspectorMembers.FindField(type, field.bindingPath)
                    ?.GetCustomAttribute<FoldoutGroupAttribute>()?.Name;
                if (name == null)
                    continue;

                if (!foldouts.TryGetValue(name, out var foldout))
                {
                    foldout = new Foldout { text = name, value = false, viewDataKey = $"{type.FullName}.{name}" };
                    foldouts[name] = foldout;
                    root.Insert(root.IndexOf(field), foldout);
                }
                foldout.Add(field);
            }
        }
    }
}
