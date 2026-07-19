using System.Collections;
using UnityEngine;
using UnityEngine.Serialization;

/// <summary>
/// 实体视觉特效组件，处理受击闪烁等视觉效果
/// </summary>
public class Entity_VFX : MonoBehaviour
{

    private SpriteRenderer sr;
    private Entity entity;

    [Header("On Taking Damage VFX")]
    [SerializeField] private Material onDamageMaterial;
    [SerializeField] private float onDamageVfxDuration = 0.2f;
    private Material originalMaterial;
    private Coroutine onDamageVfxCoroutine;

    [Header("On Doing Damage VFX")]
    [SerializeField] private Color hitVfxColor = Color.white;
    [SerializeField] private GameObject hitVfx;
    [SerializeField, FormerlySerializedAs("critHitvfx")] private GameObject critHitVfx;


    private void Awake()
    {
        entity = GetComponent<Entity>();
        sr = GetComponentInChildren<SpriteRenderer>();
        originalMaterial = sr.material;
    }

    public void CreateOnHitVFX(Transform target, bool isCrit)
    {
        if (target == null)
            return;

        GameObject hitPrefab = isCrit ? critHitVfx : hitVfx;
        if (hitPrefab == null)
            hitPrefab = hitVfx;
        if (hitPrefab == null)
            return;

        GameObject vfx = Instantiate(hitPrefab, target.position, Quaternion.identity);

        SpriteRenderer vfxRenderer = vfx.GetComponentInChildren<SpriteRenderer>();
        if (vfxRenderer != null)
            vfxRenderer.color = hitVfxColor;

        if (isCrit && entity != null && entity.facingDir == -1)
            vfx.transform.Rotate(0, 180, 0);
    }

    public void PlayOnDamageVfx()
    {
        if (onDamageVfxCoroutine != null)
        {
            StopCoroutine(onDamageVfxCoroutine);
        }
        onDamageVfxCoroutine = StartCoroutine(OnDamageVfxCo());
    }

    private IEnumerator OnDamageVfxCo()
    {
        sr.material = onDamageMaterial;

        yield return new WaitForSeconds(onDamageVfxDuration);
        sr.material = originalMaterial;
    }

}
