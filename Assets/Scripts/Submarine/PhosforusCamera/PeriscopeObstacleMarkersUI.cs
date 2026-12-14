using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PeriscopeObstacleMarkersUI : MonoBehaviour
{
    [Header("Data Source")]
    [SerializeField] private PeriscopeCameraAnchorSO periscopeAnchorSo;

    [Header("UI")]
    [Tooltip("RectTransform que cubre exactamente la zona donde se muestra la vista del periscopio.")]
    [SerializeField] private RectTransform markersContainer;
    [SerializeField] private PeriscopeObstacleMarker markerPrefab;

    [Header("Detection")]
    [Tooltip("Cada cuántos segundos se vuelve a escanear (las posiciones se actualizan cada frame).")]
    [SerializeField] private float scanInterval = 0.1f;
    [Tooltip("Si es false, no se marcan los elementos que ya fueron fotografiados.")]
    [SerializeField] private bool includePhotographed = false;

    [Header("Look")]
    [Tooltip("X: distancia normalizada (0 = pegado, 1 = photoDetectionRange). Y: opacidad.")]
    [SerializeField] private AnimationCurve opacityByDistance = new AnimationCurve(
        new Keyframe(0f, 1f), new Keyframe(1f, 0.1f));
    [SerializeField] private Vector2 padding = new Vector2(8f, 8f);
    [SerializeField] private Vector2 minMarkerSize = new Vector2(32f, 32f);

    private readonly List<Collider> _visible = new List<Collider>(64);
    private readonly List<PeriscopeObstacleMarker> _pool = new List<PeriscopeObstacleMarker>();
    private readonly Vector3[] _corners = new Vector3[8];
    private float _nextScanTime;
    private int _activeCount;

    private void LateUpdate()
    {
        var cam = periscopeAnchorSo != null ? periscopeAnchorSo.phosphorusCameraComponent : null;

        if (cam == null || !cam.IsPossessed || cam.IsBatteryEmpty || cam.ExteriorCamera == null)
        {
            HideAll();
            _nextScanTime = 0f;
            return;
        }

        if (Time.unscaledTime >= _nextScanTime)
        {
            _nextScanTime = Time.unscaledTime + scanInterval;
            cam.GetVisibleElements(_visible, includePhotographed);
        }

        UpdateMarkers(cam);
    }

    private void UpdateMarkers(PhosphorusCamera cam)
    {
        Camera exterior = cam.ExteriorCamera;
        Vector3 camPos = exterior.transform.position;
        float range = Mathf.Max(0.01f, cam.PhotoDetectionRange);
        Vector2 size = markersContainer.rect.size;

        int used = 0;
        for (int i = 0; i < _visible.Count; i++)
        {
            Collider col = _visible[i];
            if (col == null) continue; // destruido entre escaneos

            Bounds b = col.bounds;
            if (!TryGetViewportRect(exterior, b, out Vector2 vpMin, out Vector2 vpMax)) continue;

            float distance = Vector3.Distance(camPos, b.ClosestPoint(camPos));
            float alpha = Mathf.Clamp01(opacityByDistance.Evaluate(Mathf.Clamp01(distance / range)));

            PeriscopeObstacleMarker marker = GetMarker(used++);
            Vector2 center = (vpMin + vpMax) * 0.5f;
            Vector2 markerSize = Vector2.Max(
                new Vector2((vpMax.x - vpMin.x) * size.x, (vpMax.y - vpMin.y) * size.y) + padding,
                minMarkerSize);

            marker.Set(
                new Vector2((center.x - 0.5f) * size.x, (center.y - 0.5f) * size.y),
                markerSize,
                alpha);
        }

        for (int i = used; i < _activeCount; i++) _pool[i].gameObject.SetActive(false);
        _activeCount = used;
    }

    /// <summary>Proyecta las 8 esquinas del AABB a viewport y devuelve el rectángulo que las contiene.</summary>
    private bool TryGetViewportRect(Camera cam, Bounds b, out Vector2 min, out Vector2 max)
    {
        Vector3 c = b.center, e = b.extents;
        int n = 0;
        for (int x = -1; x <= 1; x += 2)
        for (int y = -1; y <= 1; y += 2)
        for (int z = -1; z <= 1; z += 2)
            _corners[n++] = c + new Vector3(e.x * x, e.y * y, e.z * z);

        min = new Vector2(float.MaxValue, float.MaxValue);
        max = new Vector2(float.MinValue, float.MinValue);
        bool any = false;

        for (int i = 0; i < 8; i++)
        {
            Vector3 vp = cam.WorldToViewportPoint(_corners[i]);
            if (vp.z <= 0f) continue; // detrás de la cámara
            min = Vector2.Min(min, vp);
            max = Vector2.Max(max, vp);
            any = true;
        }
        if (!any) return false;

        // Recortar a pantalla
        min = Vector2.Max(min, Vector2.zero);
        max = Vector2.Min(max, Vector2.one);
        return max.x > min.x && max.y > min.y;
    }

    private PeriscopeObstacleMarker GetMarker(int index)
    {
        while (_pool.Count <= index)
            _pool.Add(Instantiate(markerPrefab, markersContainer));

        PeriscopeObstacleMarker m = _pool[index];
        if (!m.gameObject.activeSelf) m.gameObject.SetActive(true);
        return m;
    }

    private void HideAll()
    {
        if (_activeCount == 0) return;
        for (int i = 0; i < _activeCount; i++) _pool[i].gameObject.SetActive(false);
        _activeCount = 0;
    }
}