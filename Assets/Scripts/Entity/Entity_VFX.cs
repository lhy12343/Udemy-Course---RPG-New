using System.Collections;
using UnityEngine;
using UnityEngine.Serialization;

/// <summary>
/// 实体视觉特效组件，处理受击闪烁等视觉效果
/// </summary>
public class Entity_VFX : MonoBehaviour
{

    protected SpriteRenderer sr;
    private Entity entity;

    [Header("On Taking Damage VFX")]
    [SerializeField] private Material onDamageMaterial;
    [SerializeField] private float onDamageVfxDuration = 0.2f;
    private Material originalMaterial;
    private Coroutine onDamageVfxCoroutine;

    [Header("On Doing Damage VFX")]
    [SerializeField] private GameObject hitVfx;
    [SerializeField] private GameObject critHitVfx;

    [Header("Ellement Colors")]
    [SerializeField] private Color chillVfx = Color.cyan;
    [SerializeField] private Color burnVfx = Color.red;
    [SerializeField] private Color shockVfx = Color.yellow;

    private void Awake()
    {
        entity = GetComponent<Entity>();
        sr = GetComponentInChildren<SpriteRenderer>();
        originalMaterial = sr.material;
    }

    public void PlayOnStatusVfx(float duration, ElementType element)
    {
        if (element == ElementType.Ice)
            StartCoroutine(PlayStatusVfxCo(duration, chillVfx));

        else if (element == ElementType.Fire)
            StartCoroutine(PlayStatusVfxCo(duration, burnVfx));
        else if (element == ElementType.Lightning)
            StartCoroutine(PlayStatusVfxCo(duration, shockVfx));
    }

    public void StopAllVfx()
    {
        StopAllCoroutines();
        sr.color = Color.white;
        sr.material = originalMaterial;
    }

    private IEnumerator PlayStatusVfxCo(float duration, Color effectColor)
    {
        float tickInterval = 0.25f; // 每隔0.25秒切换一次颜色
        float timeHasPassed = 0; // 记录已经过去的时间

        Color lightColor = effectColor * 1.2f; // 灯光更明亮的颜色
        Color darkColor = effectColor * 0.9f; // 灯光较暗的颜色

        bool toggle = false;

        while (timeHasPassed < duration) // 持续一段时间
        {
            sr.color = toggle ? lightColor : darkColor; // 切换颜色
            toggle = !toggle; // 切换状态

            yield return new WaitForSeconds(tickInterval);
            timeHasPassed += tickInterval;
        }

        sr.color = Color.white; // 恢复原始颜色
    }

    public void CreateOnHitVFX(Transform target, bool isCrit,ElementType element)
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
            vfxRenderer.color = GetElementColor(element);

        if (isCrit && entity != null && entity.facingDir == -1)
            vfx.transform.Rotate(0, 180, 0);
    }

    public Color GetElementColor(ElementType element)
    {
        switch (element)
        {
            case ElementType.Ice:
                return chillVfx;
            case ElementType.Fire:
                return burnVfx;
            case ElementType.Lightning:
                return shockVfx;

            default:
                return Color.white;
        }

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
