using UnityEngine;

public class ParallaxBackground : MonoBehaviour
{
    private Camera mainCamera; // 创建一个Camera变量
    private float lastCameraPositionX; // 创建一个float变量
    private float cameraHalfWidth; // 创建一个float变量

    [SerializeField] private ParallaxLayer[] backgroundLayers; // 创建一个ParallaxLayer数组


    private void Awake()
    {
        mainCamera = Camera.main; // 获取场景中的主相机
        cameraHalfWidth = mainCamera.orthographicSize * mainCamera.aspect; // 计算相机的宽
        CalculateImageLength();
        lastCameraPositionX = mainCamera.transform.position.x; // 保存相机的初始位置
    }
    
    private void FixedUpdate() // 定义一个固定更新方法
    {
        float currentCameraPositionX = mainCamera.transform.position.x; // 获取相机的X轴位置
        float distanceToMove = currentCameraPositionX - lastCameraPositionX; // 计算相机移动的距离
        lastCameraPositionX = currentCameraPositionX; // 保存相机的当前位置

        float cameraLeftEdge = currentCameraPositionX - cameraHalfWidth; // 计算相机的左边界
        float cameraRightEdge = currentCameraPositionX + cameraHalfWidth; // 获取相机的右边界

        foreach(ParallaxLayer layer in backgroundLayers)
        {
            layer.Move(distanceToMove); // 调用ParallaxLayer的Move方法，传入相机移动的距离
            layer.LoopBackground(cameraLeftEdge, cameraRightEdge); // 调用ParallaxLayer的LoopBackground方法，传入相机的左右边界
        }
    } 

    private void CalculateImageLength()
    {
        foreach(ParallaxLayer layer in backgroundLayers)
        {
            layer.CalculateImageWidth(); // 调用ParallaxLayer的CalculateImageWidth方法，计算每一层的宽度
        }
    }

}