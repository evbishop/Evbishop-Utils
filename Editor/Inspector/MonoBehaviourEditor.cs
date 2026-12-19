using UnityEditor;
using UnityEngine;

namespace Evbishop.Editor.Inspector
{
    [CanEditMultipleObjects]
    [CustomEditor(typeof(MonoBehaviour), true, isFallback = true)]
    public class MonoBehaviourEditor : FallbackEditor
    {
    }
}
