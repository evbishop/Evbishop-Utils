using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Evbishop.Runtime.UI.Tooltips
{
    [CreateAssetMenu(fileName = "Tooltip Info - ", menuName = "Scriptable Objects/Tooltip Info")]
    public class UITooltipInfo : ScriptableObject
    {
        [field: SerializeField] public AssetReferenceGameObject PrefabReference { get; private set; }
        [field: SerializeField] public string[] Texts { get; private set; }
        [field: SerializeField] public Sprite[] Sprites { get; private set; }
    }
}
