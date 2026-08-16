using UnityEngine;

public class SkillObject_TimeEcho : SkillObject_Base
{
    [SerializeField] private GameObject onDeathVfx;
    [SerializeField] private LayerMask whatIsGround;
    private Skill_TimeEcho echoManager;

    public int maxAttacks { get; private set; }

    public void SetupEcho(Skill_TimeEcho echoManager)
    {
        this.echoManager = echoManager;
        playerStats = echoManager.player.stats;
        damageScaleData = echoManager.damageScaleData;
        owner = echoManager.player;
        maxAttacks = echoManager.GetMaxAttacks();

        SnapBesideTarget();
        FlipToTarget();
        anim.SetBool("canAttack", maxAttacks > 0);
        Invoke(nameof(HandleDeath), echoManager.GetEchoDuration());
    }

    private void Update()
    {
        anim.SetFloat("yVelocity", rb.linearVelocity.y);
        StopHorizontalMovement();
    }

    private void SnapBesideTarget()
    {
        Transform target = FindClosestTarget();

        if (target == null)
            return;

        // 贴到目标身边，保持当前所在侧（左/右），让概率倍增能左右交替出现
        float side = transform.position.x >= target.position.x ? 1 : -1;
        transform.position = target.position + new Vector3(side, 0);
    }

    private void FlipToTarget()
    {
        Transform target = FindClosestTarget();

        if (target == null)
            return;

        if (target.position.x < transform.position.x)
            transform.Rotate(0, 180, 0);
    }

    public void PerformAttack()
    {
        DamageEnemiesInRadius(targetCheck, 1f);

        if (targetGotHit == false)
            return;

        if (Random.value < echoManager.GetDuplicateChance())
        {
            // 分身出现在离玩家（角色）最近的敌人身边
            Transform target = owner != null ? FindClosestTargetTo(owner.transform, 10f) : FindClosestTarget();
            if (target == null)
                return;

            float xOffset = transform.position.x < target.position.x ? 1 : -1;
            echoManager.CreateTimeEcho(target.position + new Vector3(xOffset, 0));
        }
    }

    public void HandleDeath()
    {
        Instantiate(onDeathVfx, transform.position, Quaternion.identity);
        Destroy(gameObject);
    }

    private void StopHorizontalMovement()
    {
        RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.down, 1.5f, whatIsGround);

        if (hit.collider != null)
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
    }
}