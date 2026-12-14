using UnityEngine;

[RequireComponent(typeof(RectTransform), typeof(CanvasGroup))]
public class PeriscopeObstacleMarker : MonoBehaviour
{
    private RectTransform _rect;
    private CanvasGroup _group;

    private void Awake()
    {
        _rect = (RectTransform)transform;
        _group = GetComponent<CanvasGroup>();
        _rect.anchorMin = _rect.anchorMax = _rect.pivot = new Vector2(0.5f, 0.5f);
        _group.blocksRaycasts = false;
        _group.interactable = false;
    }

    public void Set(Vector2 anchoredPos, Vector2 size, float alpha)
    {
        _rect.anchoredPosition = anchoredPos;
        _rect.sizeDelta = size;
        _group.alpha = alpha;
    }
}