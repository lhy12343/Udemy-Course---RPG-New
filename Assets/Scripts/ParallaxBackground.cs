using UnityEngine;

public class ParallaxBackground : MonoBehaviour
{
    private Camera mainCamera; // 创建一个Camera变量
    private float lastCameraPositionX; // 创建一个float变量

    [SerializeField] private ParallaxLayer[] backgroundLayers; // 创建一个ParallaxLayer数组


    private void Awake()
    {
        mainCamera = Camera.main; // 获取场景中的主相机
        lastCameraPositionX = mainCamera.transform.position.x; // 保存相机的初始位置
    }
    
    private void Update()
    {
        float currentCameraPositionX = mainCamera.transform.position.x; // 获取相机的X轴位置
        float distanceToMove = currentCameraPositionX - lastCameraPositionX; // 计算相机移动的距离
        lastCameraPositionX = currentCameraPositionX; // 保存相机的当前位置


        foreach(ParallaxLayer layer in backgroundLayers)
        {
            layer.Move(distanceToMove); // 调用ParallaxLayer的Move方法，传入相机移动的距离
        }
    } 

}