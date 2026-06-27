using UnityEngine;

[System.Serializable]
public class ParallaxLayer
{
    [SerializeField] private Transform background; //创建了一个背景
    [SerializeField] private float parallaxMultiplier; // 创建了一个视差倍数

    public void Move(float distanceToMove)
    {
        background.position += Vector3.right * (distanceToMove * parallaxMultiplier); // 移动背景
    }
}
