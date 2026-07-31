using UnityEngine;
using System;

[Serializable]
public class UI_TreeConnectDetails
{
    public UI_TreeConnectHandler childNode;
    public NodeDirectionType direction;
    [Range(100f, 350f)] public float length;
}

public class UI_TreeConnectHandler : MonoBehaviour
{
    private RectTransform _rect;
    private RectTransform rect => _rect ??= GetComponent<RectTransform>();
    [SerializeField] private UI_TreeConnectDetails[] connectionDetails;
    [SerializeField] private UI_TreeConnection[] connections;

#if UNITY_EDITOR
    private void OnValidate()
    {
        if (connectionDetails == null || connections == null)
            return;

        if (connectionDetails.Length != connections.Length)
        {
            Debug.Log("细节的数量应与连接数量相同. -" + gameObject.name);
            return;
        }

        // OnValidate 期间不设 sizeDelta（会触发 SendMessage 警告），
        // 位置/旋转/激活状态立即更新，sizeDelta 延迟到下一帧。
        UpdateConnections(setSizeDelta: false);

        UnityEditor.EditorApplication.delayCall -= ApplyPendingLengths;
        UnityEditor.EditorApplication.delayCall += ApplyPendingLengths;
    }

    private void ApplyPendingLengths()
    {
        if (this == null || connections == null) return;
        foreach (var conn in connections)
            conn?.ApplyPendingLength();
    }
#endif

    private void UpdateConnections(bool setSizeDelta = true)
    {
        for (int i = 0; i < connectionDetails.Length; i++)
        {
            var detail = connectionDetails[i];
            var connection = connections[i];

            connection.DirectConnection(detail.direction, detail.length, setSizeDelta);

            if (detail.childNode == null)
                continue;

            Vector2 targetPosition = connection.GetConnectionPoint(rect);
            detail.childNode?.SetPosition(targetPosition);
        }
    }

    public void SetPosition(Vector2 position) => rect.anchoredPosition = position;
}
