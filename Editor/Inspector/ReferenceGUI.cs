using Evbishop.Runtime.Inspector;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace Evbishop.Editor.Inspector
{
    public static class ReferenceGUI
    {
        private const float ColumnGap = 8f;
        private const float ColumnLabelShare = 0.4f;
        private const float FoldoutIndent = 12f;

        private static GUIStyle s_foldoutStyle;

        private static GUIStyle FoldoutStyle => s_foldoutStyle ??= new(EditorStyles.foldout) { fontStyle = FontStyle.Bold };
        private static float Line => EditorGUIUtility.singleLineHeight;
        private static float Spacing => EditorGUIUtility.standardVerticalSpacing;

        public static float GetHeight(SerializedProperty element)
        {
            float height = Line + Spacing;
            if (element.managedReferenceValue is not object reference || !element.isExpanded)
                return height;

            foreach (var row in GetRows(element, reference.GetType()))
                height += GetRowHeight(row);
            return GetButtons(reference).Any() ? height + Line + Spacing : height;
        }

        public static void Draw(Rect rect, SerializedProperty element)
        {
            var line = new Rect(rect.x, rect.y, rect.width, Line);
            if (element.managedReferenceValue is not object reference)
            {
                EditorGUI.LabelField(line, "Missing type", EditorStyles.boldLabel);
                return;
            }

            var rows = GetRows(element, reference.GetType());
            bool hasButtons = GetButtons(reference).Any();
            string title = ReferenceTypes.GetLabel(reference.GetType());
            if (rows.Count == 0 && !hasButtons)
            {
                EditorGUI.LabelField(line, title, EditorStyles.boldLabel);
                return;
            }

            line.xMin += FoldoutIndent;
            element.isExpanded = EditorGUI.Foldout(line, element.isExpanded, title, true, FoldoutStyle);
            if (!element.isExpanded)
                return;

            float y = rect.y + Line + Spacing;
            foreach (var row in rows)
            {
                DrawRow(new Rect(rect.x, y, rect.width, 0f), row);
                y += GetRowHeight(row);
            }
            if (hasButtons)
                DrawButtons(new Rect(rect.x, y, rect.width, Line), reference);
        }

        private static List<List<List<ReferenceField>>> GetRows(SerializedProperty element, Type type)
        {
            var rows = new List<List<List<ReferenceField>>>();
            List<List<ReferenceField>> columns = null;
            foreach (var field in GetFields(element, type))
            {
                if (field.Column < 0)
                {
                    rows.Add(new() { new() { field } });
                    continue;
                }

                if (columns == null)
                {
                    columns = new();
                    rows.Add(columns);
                }
                while (columns.Count <= field.Column)
                    columns.Add(new());
                columns[field.Column].Add(field);
            }
            return rows;
        }

        private static IEnumerable<ReferenceField> GetFields(SerializedProperty element, Type type)
        {
            var property = element.Copy();
            var end = element.GetEndProperty();
            bool isFirst = true;
            while (property.NextVisible(isFirst) && !SerializedProperty.EqualContents(property, end))
            {
                isFirst = false;
                var field = new ReferenceField(property.Copy(), InspectorMembers.FindField(type, property.name));
                if (field.IsShown)
                    yield return field;
            }
        }

        private static float GetRowHeight(List<List<ReferenceField>> row)
            => row.Max(column => column.Sum(field => field.Height + Spacing));

        private static void DrawRow(Rect rect, List<List<ReferenceField>> row)
        {
            float labelWidth = EditorGUIUtility.labelWidth;
            float width = (rect.width - ColumnGap * (row.Count - 1)) / row.Count;
            if (row.Count > 1)
                EditorGUIUtility.labelWidth = width * ColumnLabelShare;
            for (int i = 0; i < row.Count; i++)
            {
                float y = rect.y;
                foreach (var field in row[i])
                {
                    field.Draw(new Rect(rect.x + i * (width + ColumnGap), y, width, field.Height));
                    y += field.Height + Spacing;
                }
            }
            EditorGUIUtility.labelWidth = labelWidth;
        }

        private static IEnumerable<MethodInfo> GetButtons(object reference)
            => InspectorMembers.GetMethods<ButtonAttribute>(reference.GetType())
                .Where(method => MethodButton.IsAvailable(method)
                    && method.GetParameters().All(parameter => parameter.HasDefaultValue));

        private static void DrawButtons(Rect rect, object reference)
        {
            var buttons = GetButtons(reference).ToArray();
            float width = rect.width / buttons.Length;
            for (int i = 0; i < buttons.Length; i++)
            {
                var button = new Rect(rect.x + i * width, rect.y, width, rect.height);
                if (GUI.Button(button, ObjectNames.NicifyVariableName(buttons[i].Name)))
                    buttons[i].Invoke(reference, buttons[i].GetParameters().Select(parameter => parameter.DefaultValue).ToArray());
            }
        }
    }
}
