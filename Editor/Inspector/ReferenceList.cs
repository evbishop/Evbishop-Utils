using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditorInternal;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Evbishop.Editor.Inspector
{
    public class ReferenceList
    {
        private readonly Dictionary<string, ReorderableList> _lists = new();
        private readonly Action<Object, object> _onCreated;

        public ReferenceList(Action<Object, object> onCreated = null)
        {
            _onCreated = onCreated;
        }

        public float GetHeight(SerializedProperty references, GUIContent label, Type baseType)
            => references.serializedObject.isEditingMultipleObjects
                ? EditorGUIUtility.singleLineHeight
                : GetList(references, label, baseType).GetHeight();

        public void Draw(Rect position, SerializedProperty references, GUIContent label, Type baseType)
        {
            if (references.serializedObject.isEditingMultipleObjects)
            {
                EditorGUI.LabelField(position, label, new GUIContent("Select a single object to edit this list"));
                return;
            }

            GetList(references, label, baseType).DoList(EditorGUI.IndentedRect(position));
        }

        public static void Add(Object target, string referencesPath, Type type, Action<Object, object> onCreated = null)
        {
            var reference = Activator.CreateInstance(type);
            onCreated?.Invoke(target, reference);

            var serializedObject = new SerializedObject(target);
            var references = serializedObject.FindProperty(referencesPath);
            int index = references.arraySize;
            references.arraySize++;
            var element = references.GetArrayElementAtIndex(index);
            element.managedReferenceValue = reference;
            element.isExpanded = true;
            serializedObject.ApplyModifiedProperties();
        }

        private ReorderableList GetList(SerializedProperty property, GUIContent label, Type baseType)
        {
            if (_lists.TryGetValue(property.propertyPath, out var list)
                && list.serializedProperty.serializedObject == property.serializedObject)
                return list;

            var references = property.Copy();
            var header = new GUIContent(label);
            list = new ReorderableList(references.serializedObject, references, true, true, true, true)
            {
                drawHeaderCallback = rect => EditorGUI.LabelField(rect, header),
                elementHeightCallback = index => ReferenceGUI.GetHeight(references.GetArrayElementAtIndex(index)),
                drawElementCallback = (rect, index, _, _) => ReferenceGUI.Draw(rect, references.GetArrayElementAtIndex(index)),
                onAddDropdownCallback = (rect, _) => ShowAddMenu(rect, references, baseType),
            };
            _lists[property.propertyPath] = list;
            return list;
        }

        private void ShowAddMenu(Rect rect, SerializedProperty references, Type baseType)
        {
            var target = references.serializedObject.targetObject;
            string path = references.propertyPath;
            var menu = new GenericMenu();
            foreach (var type in ReferenceTypes.GetCreatableTypes(baseType))
                menu.AddItem(new GUIContent(ReferenceTypes.GetLabel(type)), false, () => Add(target, path, type, _onCreated));
            menu.DropDown(rect);
        }
    }
}
