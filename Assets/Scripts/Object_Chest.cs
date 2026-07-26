using UnityEngine;

public class Object_Chest : MonoBehaviour, IDamgable
{
    private Rigidbody2D rb;
    private Animator anim;
    private Entity_VFX fx;

    [Header("Open Details")]
    [SerializeField] private Vector2 knockback;

    private void Awake()
    {
        rb = GetComponentInChildren<Rigidbody2D>();
        anim = GetComponentInChildren<Animator>();
        fx = GetComponent<Entity_VFX>();
    }

    public bool TakeDamage(float damage,float elementalDamage,ElementType element, Transform damageDealer)
    {
        fx.PlayOnDamageVfx();
        anim.SetBool("chestOpen", true);
        rb.linearVelocity = knockback;
        rb.angularVelocity = Random.Range(-200f, 200f);

        return true;

    }
}
