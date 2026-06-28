using UnityEngine;

[System.Serializable]
public class ParallaxLayer
{
    [SerializeField] private Transform background; //创建了一个背景
    [SerializeField] private float parallaxMultiplier; // 创建了一个视差倍数
    [SerializeField] private float imageWidthOffset = 10; // 创建了一个图片宽度偏移

    private float imageFullWidth; // 创建了一个图片完整宽度
    private float imageHalfWidth; // 创建了一个图片一半宽度

    public void CalculateImageWidth()
    {
        imageFullWidth = background.GetComponent<SpriteRenderer>().bounds.size.x; // 获取图片的完整宽度
        imageHalfWidth = imageFullWidth / 2; // 获取图片的宽度一半
    }
    public void Move(float distanceToMove)
    {
        background.position += Vector3.right * (distanceToMove * parallaxMultiplier); // 移动背景
    }

    public void LoopBackground(float cameraLefteEdge, float cameraRightEdge)
    {
        float imageRightEdge = (background.position.x + imageHalfWidth) - imageWidthOffset; // 获取图片的右边界
        float imageLeftEdge = (background.position.x - imageHalfWidth) + imageWidthOffset; // 获取图片的左边界
    
        if (imageRightEdge < cameraLefteEdge) // 如果图片的右边界小于相机的左边界
        {
            background.position += Vector3.right * imageFullWidth; // 移动图片
        }
        else if (imageLeftEdge > cameraRightEdge) // 如果图片的左边界大于相机的右边界
        {
            background.position += Vector3.right * -imageFullWidth; // 移动图片
        }
    }
}
