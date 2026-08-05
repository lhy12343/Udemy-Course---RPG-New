using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections.Generic;

[Serializable]
public class UI_TreeConnectDetails
{
    public UI_TreeConnectHandler childNode;
    public NodeDirectionType direction;
    [Range(100f, 350f)] public float length;
    [Range(-50f, 50f)] public float rotation;
}

public class UI_TreeConnectHandler : MonoBehaviour
{
    private RectTransform _rect;
    private RectTransform rect
    {
        get
        {
            if (_rect == null)
                _rect = GetComponent<RectTransform>();
            return _rect;
        }
    }
    [SerializeField] private UI_TreeConnectDetails[] connectionDetails;
    [SerializeField] private UI_TreeConnection[] connections;

    private Image connectionImage;
    private Color originalColor;

#if UNITY_EDITOR


    private void ApplyPendingLengths()
    {
        if (this == null || connections == null || connectionDetails == null) return;

        for (int i = 0; i < connections.Length; i++)
            connections[i]?.ApplyPendingLength();

        // sizeDelta 已应用，childNodeConnectPoint 已到新位置，重新定位子节点。
        // 不在此 SetAsLastSibling：局部调整会把孙节点挤到前面，打乱整树渲染顺序，
        // 层级统一交由 UpdateAllConnections 递归处理。
        for (int i = 0; i < connectionDetails.Length; i++)
        {
            if (connectionDetails[i].childNode == null) continue;
            Vector2 pos = connections[i].GetConnectionPoint(rect);
            connectionDetails[i].childNode.SetPosition(pos);
        }
    }
#endif

    public UI_TreeNode[] GetChildNodes()
    {
        List<UI_TreeNode> childrenToReturn = new List<UI_TreeNode>();

        foreach (var node in connectionDetails)
        {
            if (node.childNode != null)
            {
                var treeNode = node.childNode.GetComponent<UI_TreeNode>();
                if (treeNode != null)
                    childrenToReturn.Add(treeNode);
            }
        }

        return childrenToReturn.ToArray();
    }

    public void UpdateConnections(bool setSizeDelta = true)
    {
        for (int i = 0; i < connectionDetails.Length; i++)
        {
            var detail = connectionDetails[i];
            var connection = connections[i];

            connection.DirectConnection(detail.direction, detail.length, detail.rotation, setSizeDelta);

            if (detail.childNode == null)
                continue;

            Vector2 targetPosition = connection.GetConnectionPoint(rect);
            Image connectionImage = connection.GetConnectionImage();

            detail.childNode.SetPosition(targetPosition);
            detail.childNode.SetConnectionImage(connectionImage);
            if (setSizeDelta)
                detail.childNode.transform.SetAsLastSibling();
        }
    }

    public void UpdateAllConnections()
    {
        UpdateConnections();

        foreach (var node in connectionDetails)
        {
            if (node.childNode == null) continue;
            node.childNode.UpdateAllConnections();
        }
    }


    public void UnlockConnectionImage(bool unlocked)
    {
        if (connectionImage == null)
            return;

        connectionImage.color = unlocked ? Color.white : originalColor;
    }

    public void SetConnectionImage(Image image)
    {
        connectionImage = image;
        originalColor = image.color;
    }

    public void SetPosition(Vector2 position) => rect.anchoredPosition = position;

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
#endif
}
