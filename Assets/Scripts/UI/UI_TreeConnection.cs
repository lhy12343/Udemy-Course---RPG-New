using UnityEngine;
using UnityEngine.UI;

public class UI_TreeConnection : MonoBehaviour
{
    [SerializeField] private RectTransform rotationPoint;
    [SerializeField] private RectTransform connectionLength;
    [SerializeField] private RectTransform childNodeConnectPoint;

    private float _pendingLength = -1f;

    private void Awake()
    {
        DisableConnectPointImage();
    }

    private void DisableConnectPointImage()
    {
        // ChildNodeConnectionPoint 仅用于编辑器中标记连接点位置，
        // 禁用其 Image，避免红色方块覆盖子节点
        if (childNodeConnectPoint != null)
        {
            var img = childNodeConnectPoint.GetComponent<Image>();
            if (img != null)
                img.enabled = false;
        }
    }

    public void DirectConnection(NodeDirectionType direction, float length,float offset, bool setSizeDelta = true)
    {
        bool shouldBeActive = direction != NodeDirectionType.None;
        rotationPoint.gameObject.SetActive(shouldBeActive);

        DisableConnectPointImage();

        float finalLength = shouldBeActive ? length : 0f;
        float angle = GetDirectionAngle(direction);

        rotationPoint.localRotation = Quaternion.Euler(0f, 0f, angle + offset);

        if (setSizeDelta)
            connectionLength.sizeDelta = new Vector2(finalLength, connectionLength.sizeDelta.y);
        else
            _pendingLength = finalLength;
    }

    /// <summary> 应用延迟设置的线长（在 delayCall 中调用，避免 OnValidate 期间触发 SendMessage） </summary>
    public void ApplyPendingLength()
    {
        if (_pendingLength >= 0f)
        {
            connectionLength.sizeDelta = new Vector2(_pendingLength, connectionLength.sizeDelta.y);
            _pendingLength = -1f;
        }
    }

    public Image GetConnectionImage() => connectionLength.GetComponent<Image>();

    public Vector2 GetConnectionPoint(RectTransform rect)
    {
        var parent = rect.parent as RectTransform;
        if (parent == null) return Vector2.zero;
        return parent.InverseTransformPoint(childNodeConnectPoint.position);
    }

    private float GetDirectionAngle(NodeDirectionType Type)
    {
        switch (Type)
        {
            case NodeDirectionType.UpLeft: return 135f;
            case NodeDirectionType.Up: return 90f;
            case NodeDirectionType.UpRight: return 45f;
            case NodeDirectionType.Left: return 180f;
            case NodeDirectionType.Right: return 0f;
            case NodeDirectionType.DownLeft: return -135f;
            case NodeDirectionType.Down: return -90f;
            case NodeDirectionType.DownRight: return -45f;
            default: return 0f;
        }
    }
}

public enum NodeDirectionType
{
    None,
    UpLeft,
    Up,
    UpRight,
    Left,
    Right,
    DownLeft,
    Down,
    DownRight
}