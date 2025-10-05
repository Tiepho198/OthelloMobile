using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class SmoothScrollSnap : MonoBehaviour, IEndDragHandler
{
    [Header("Cấu hình")]
    [SerializeField] private ScrollRect scrollRect;
    [SerializeField] private RectTransform content;
    [SerializeField] private float snapSpeed = 15f;
    [SerializeField] private float snapThreshold = 0.1f;
    [SerializeField] private float[] snapPositions = { 0f, -1250f, -2500f };

    private float targetX;
    private bool isSnapping = false;
    private Vector3 velocity = Vector3.zero;

    void Start()
    {
        if (scrollRect == null) scrollRect = GetComponent<ScrollRect>();
        if (content == null && scrollRect != null) content = scrollRect.content;

        SnapToPosition(snapPositions[0], immediate: true);
    }

    void Update()
    {
        if (!isSnapping) return;

        Vector3 currentPos = content.localPosition;
        float newX = Mathf.SmoothDamp(currentPos.x, targetX, ref velocity.x, 1f / snapSpeed);
        content.localPosition = new Vector3(newX, currentPos.y, currentPos.z);

        if (Mathf.Abs(newX - targetX) < snapThreshold)
        {
            SnapToPosition(targetX, immediate: true);
            isSnapping = false;
            EnableScroll(true);
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        StartSnapToNearest();
    }

    private void StartSnapToNearest()
    {
        targetX = GetNearestSnapPosition(content.localPosition.x);
        isSnapping = true;
        EnableScroll(false);
    }

    private float GetNearestSnapPosition(float currentX)
    {
        float closest = snapPositions[0];
        float minDistance = Mathf.Abs(currentX - closest);

        foreach (float pos in snapPositions)
        {
            float distance = Mathf.Abs(currentX - pos);
            if (distance < minDistance)
            {
                minDistance = distance;
                closest = pos;
            }
        }
        return closest;
    }

    private void SnapToPosition(float posX, bool immediate = false)
    {
        if (immediate)
        {
            content.localPosition = new Vector3(posX, content.localPosition.y, content.localPosition.z);
            scrollRect.velocity = Vector2.zero;
        }
        else
        {
            targetX = posX;
            isSnapping = true;
            EnableScroll(false);
        }
    }

    private void EnableScroll(bool enable)
    {
        if (scrollRect != null)
        {
            scrollRect.horizontal = enable;
        }
    }
}
