using UnityEngine;

public class UI_MiniHealthBar : MonoBehaviour
{

    private Entity entity;


    private void Awake()
    {
        entity = GetComponentInParent<Entity>();
    }

    private void OnEnable()
    {
        entity ??= GetComponentInParent<Entity>();

        if (entity != null)
            entity.OnFlipped += HandelFlip;
    }

    private void OnDisable()
    {
        if (entity != null)
            entity.OnFlipped -= HandelFlip;
    }

    private void HandelFlip() => transform.rotation = Quaternion.identity;
}
