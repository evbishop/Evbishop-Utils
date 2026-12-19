using UnityEditor;
using UnityEngine;

namespace Evbishop.Editor.Inspector
{
    [CanEditMultipleObjects]
    [CustomEditor(typeof(ScriptableObject), true, isFallback = true)]
    public class ScriptableObjectEditor : FallbackEditor
    {
    }
}
