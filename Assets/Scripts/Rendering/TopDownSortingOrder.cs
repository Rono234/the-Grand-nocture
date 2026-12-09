using UnityEngine;

namespace GrandNocturne.Rendering
{
    /// <summary>
    /// Keeps characters and overlap-capable props ordered by their world Y position.
    /// Artwork can be replaced or resized without changing collision or gameplay logic.
    /// </summary>
    public sealed class TopDownSortingOrder : MonoBehaviour
    {
        [SerializeField] private string sortingLayerName = "Characters";
        [SerializeField] private int orderOffset;
        [SerializeField, Min(1)] private int unitsPerOrder = 100;

        private SpriteRenderer[] spriteRenderers;

        private void Awake()
        {
            CacheRenderers();
            ApplySorting();
        }

        private void LateUpdate()
        {
            ApplySorting();
        }

        private void OnTransformChildrenChanged()
        {
            CacheRenderers();
        }

        private void CacheRenderers()
        {
            spriteRenderers = GetComponentsInChildren<SpriteRenderer>(true);
        }

        private void ApplySorting()
        {
            if (spriteRenderers == null || spriteRenderers.Length == 0)
            {
                CacheRenderers();
            }

            int order = orderOffset - Mathf.RoundToInt(transform.position.y * unitsPerOrder);
            foreach (SpriteRenderer spriteRenderer in spriteRenderers)
            {
                if (spriteRenderer == null) continue;
                spriteRenderer.sortingLayerName = sortingLayerName;
                spriteRenderer.sortingOrder = order;
            }
        }
    }
}
