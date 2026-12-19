using System;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Evbishop.Runtime.Pooling
{
    [Serializable]
    public struct PreloadedAddressablePrefab
    {
        [field: SerializeField] public AssetReferenceGameObject Prefab { get; private set; }
        [field: SerializeField, Min(0)] public int Count { get; private set; }
        [field: SerializeField, Min(0)] public int MaxSize { get; private set; }

        private Color GetCountColor()
        {
            if (Count <= 0)
            {
                return Color.red;
            }
            else
            {
                return Color.white;
            }
        }

        private Color GetSizeColor()
        {
            if (Count <= 0)
            {
                return Color.red;
            }
            else
            {
                return Color.white;
            }
        }
    }
}