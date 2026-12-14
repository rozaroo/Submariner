using UnityEngine;

[CreateAssetMenu(menuName = "WorldMap/Elements/CollisionElement")]
public class WorldMapCollisionElementSO : WorldMapElementSO
{
    [Header("Scale Variation")]
    [SerializeField] private Vector3 baseScale = Vector3.one;
    [SerializeField] private Vector2 scaleRange = new Vector2(0.5f, 2f);

    [Header("Map UI")]
    [SerializeField] private MapAssetSO mapAsset;

    protected override void ConfigureElement(GameObject go)
    {
        float scaleFactor = Random.Range(scaleRange.x, scaleRange.y);
        go.transform.localScale = baseScale * scaleFactor;

        if (!go.TryGetComponent(out WorldMapCollisionElement element))
            element = go.AddComponent<WorldMapCollisionElement>();

        if (mapAsset == null)
            Log.Warning($"[WorldMapCollisionElementSO] '{name}' has no MapAssetSO assigned.");

        go.layer = LayerMask.NameToLayer("ExternalCollision");
        element.Setup(DetectionMode, mapAsset, WorldUIUpdateMode.Static, WorldUISyncMode.Linear);

        float effectiveRadius = RequiredSize * scaleFactor;
        if (go.TryGetComponent(out Collider col))
        {
            float boundsRadius = col.bounds.extents.magnitude; // Worst Case Scenario Cover
            effectiveRadius = Mathf.Max(effectiveRadius, boundsRadius);
        }
        SetLastRequiredSize(effectiveRadius);
    }
}