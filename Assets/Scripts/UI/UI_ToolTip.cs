using UnityEngine;

public class UI_ToolTip : MonoBehaviour
{
    private RectTransform rect;
    private Canvas parentCanvas;
    [SerializeField] private Vector2 offset = new Vector2(300, 20);

    protected virtual void Awake()
    {
        rect = GetComponent<RectTransform>();
        parentCanvas = GetComponentInParent<Canvas>();
    }

    public virtual void ShowToolTip(bool show, RectTransform targetRect)
    {
        if (show == false)
        {
            rect.position = new Vector2(9999, 9999);
            return;
        }

        UpdatePosition(targetRect);
    }

    private void UpdatePosition(RectTransform targetRect)
    {
        float scale = parentCanvas.scaleFactor;
        float screenCenterX = Screen.width / 2f;
        float screenTop = Screen.height;
        float screenBottom = 0f;

        Vector2 targetPosition = targetRect.position;

        float offsetX = offset.x * scale;
        targetPosition.x = targetPosition.x > screenCenterX ? targetPosition.x - offsetX : targetPosition.x + offsetX;

        float veritcalHalf = rect.sizeDelta.y * scale / 2f;
        float topY = targetPosition.y + veritcalHalf;
        float bottomY = targetPosition.y - veritcalHalf;

        if (topY > screenTop)
            targetPosition.y = screenTop - veritcalHalf - offset.y * scale;
        else if (bottomY < screenBottom)
            targetPosition.y = screenBottom + veritcalHalf + offset.y * scale;

        rect.position = targetPosition;
    }
    
    protected string GetColoredText(string color, string text)
    {
        return $"<color={color}>{text}</color>";
    }

}
