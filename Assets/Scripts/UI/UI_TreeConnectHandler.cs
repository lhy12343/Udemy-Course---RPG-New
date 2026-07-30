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
    private RectTransform rect;
    [SerializeField] private UI_TreeConnectDetails[] connectionDetails;
    [SerializeField] private UI_TreeConnection[] connections;


    private void Awake()
    {
        rect = GetComponent<RectTransform>();
    }

    private void OnValidate()
    {
        if (rect == null)
            rect = GetComponent<RectTransform>();

        if (connectionDetails == null || connections == null)
            return;

        if (connectionDetails.Length != connections.Length)
        {
            Debug.Log("细节的数量应与连接数量相同. -" + gameObject.name);
            return;
        }

        UpdateConnections();
    }

    private void UpdateConnections()
    {
        for (int i = 0; i < connectionDetails.Length; i++)
        {
            var detail = connectionDetails[i];
            var connection = connections[i];

            connection.DirectConnection(detail.direction, detail.length);

            if (detail.childNode == null)
                continue;

            Vector2 targetPosition = connection.GetConnectionPoint(rect);
            detail.childNode.SetPosition(targetPosition);
        }
    }

    public void SetPosition(Vector2 position) => rect.anchoredPosition = position;
}
