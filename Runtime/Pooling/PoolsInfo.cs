using System.Collections.Generic;
using System.Linq;
using Evbishop.Runtime.Inspector;
using UnityEngine;

namespace Evbishop.Runtime.Pooling
{
    [CreateAssetMenu(fileName = "Pools Info", menuName = "Scriptable Objects/PoolsInfo")]
    public class PoolsInfo : ScriptableObject
    {
        [field: SerializeField] public PreloadedAddressablePrefab[] PreloadedAddressablePrefabs { get; private set; } = null;
        [field: SerializeField] public PooledNetworkObject[] PooledNetworkObjects { get; private set; } = null;

        [ShowInInspector]
        private string PreloadedAddressableTotals => PreloadedAddressablePrefabs == null || PreloadedAddressablePrefabs.Length == 0
            ? "Total Count: 0, Total Max Size: 0"
            : $"Total Count: {PreloadedAddressablePrefabs.Sum(p => p.Count)}, Total Max Size: {PreloadedAddressablePrefabs.Sum(p => p.MaxSize)}";

        [ShowInInspector]
        private string PooledNetworkObjectsTotals => PooledNetworkObjects == null || PooledNetworkObjects.Length == 0
            ? "Total Count: 0"
            : $"Total Count: {PooledNetworkObjects.Sum(p => p.Count)}";

        [ShowInInspector]
        private string CombinedTotals
        {
            get
            {
                int preloadedCount = PreloadedAddressablePrefabs?.Sum(p => p.Count) ?? 0;
                int preloadedMaxSize = PreloadedAddressablePrefabs?.Sum(p => p.MaxSize) ?? 0;
                int pooledCount = PooledNetworkObjects?.Sum(p => p.Count) ?? 0;
                return $"Combined Count: {preloadedCount + pooledCount}, Combined Max Size + Count: {preloadedMaxSize + pooledCount}";
            }
        }

#if UNITY_EDITOR
        [ShowInInspector]
        private string DuplicatePreloadedPrefabs => DescribeDuplicates(PreloadedAddressablePrefabs?
            .Select(prefab => (Object)prefab.Prefab?.editorAsset));

        [ShowInInspector]
        private string DuplicatePooledObjects => DescribeDuplicates(PooledNetworkObjects?
            .Select(pooled => (Object)pooled.Prefab));

        private static string DescribeDuplicates(IEnumerable<Object> prefabs)
        {
            if (prefabs == null)
                return "None";

            var duplicates = prefabs
                .Select((prefab, index) => (prefab, index))
                .Where(entry => entry.prefab != null)
                .GroupBy(entry => entry.prefab, entry => entry.index)
                .Where(group => group.Count() > 1)
                .Select(group => $"{group.Key.name} (indices {string.Join(", ", group)})")
                .ToArray();
            return duplicates.Length == 0 ? "None" : string.Join("; ", duplicates);
        }
#endif
    }
}
