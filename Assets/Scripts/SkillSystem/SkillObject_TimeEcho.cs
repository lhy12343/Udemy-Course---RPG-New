using UnityEngine;

public class SkillObject_TimeEcho : SkillObject_Base
{
    [SerializeField] private float wispMoveSpeed = 15f;
    [SerializeField] private GameObject onDeathVfx;
    [SerializeField] private LayerMask whatIsGround;
    private bool shouldMoveToPlayer;

    private Transform playerTransform;
    private Skill_TimeEcho echoManager;
    private TrailRenderer wispTrail;
    private Entity_Health playerhealth;
    private SkillObject_Health echoHealth;
    private Player_SkillManager skillManager;
    private Entity_StatusHandler statusHandler;

    public int maxAttacks { get; private set; }

    public void SetupEcho(Skill_TimeEcho echoManager, bool snapBesidePlayer = true)
    {
        this.echoManager = echoManager;
        playerStats = echoManager.player.stats;
        damageScaleData = echoManager.damageScaleData;
        owner = echoManager.player;
        maxAttacks = echoManager.GetMaxAttacks();
        playerTransform = echoManager.transform.root;
        playerhealth = echoManager.player.health;
        skillManager = echoManager.skillManager;
        statusHandler = echoManager.player.statusHandler;

        Invoke(nameof(HandleExpire), echoManager.GetEchoDuration());
        FlipToTarget();

        echoHealth = GetComponent<SkillObject_Health>();
        wispTrail = GetComponentInChildren<TrailRenderer>();
        wispTrail.gameObject.SetActive(false);

        // 分身（概率倍增）有指定的生成位置（敌人旁边），不再贴到玩家旁边
        if (snapBesidePlayer)
            SnapBesidePlayer();

        anim.SetBool("canAttack", maxAttacks > 0);
    }

    private void Update()
    {
        if (shouldMoveToPlayer)
            HandleWispMovement();

        else
        {
            anim.SetFloat("yVelocity", rb.linearVelocity.y);
            StopHorizontalMovement();
        }
    }

    private void HandlePlayerTouch()
    {
        float healAmount = echoHealth.lastDamageTaken * echoManager.GetPercentOfDamageHealed();
        playerhealth.IncreaseHealth(healAmount);

        float amountInSeconds = echoManager.GetCooldownReduceInSeconds();
        skillManager.ReduceAllSkillCooldownBy(amountInSeconds);

        if (echoManager.CanRemoveNegativeEffects())
            statusHandler.RemoveAllNegativeEffects();
    }


    private void HandleWispMovement()
    {
        transform.position = Vector2.MoveTowards(transform.position, playerTransform.position, wispMoveSpeed * Time.deltaTime);

        if (Vector2.Distance(transform.position, playerTransform.position) < .5f)
        {
            HandlePlayerTouch();
            Destroy(gameObject);
        }
    }

    private void SnapBesidePlayer()
    {
        Transform target = FindClosestTarget();

        // 生成在玩家角色旁边（不再贴到敌人身边）；有敌人时站到靠近敌人的那一侧，朝向由 FlipToTarget 负责
        float side = target != null && target.position.x < playerTransform.position.x ? -1 : 1;

        transform.position = playerTransform.position + new Vector3(side, 0);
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
            // 分身生成在敌人旁边，且与父回响（当前回响）相反的一侧 → 左右交替：
            // 父回响在敌人左边则分身生成在右边，父回响在右边则分身生成在左边。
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

        // 被敌人击杀时才释放光灵；化为光灵后取消自然到期销毁
        if (echoManager.ShouldBeWisp())
        {
            CancelInvoke(nameof(HandleExpire));
            TurnIntoWisp();
        }
        else
            Destroy(gameObject);
    }

    // 自然到期：直接销毁，不产生光灵（光灵只在回响被击杀时释放）
    private void HandleExpire()
    {
        Instantiate(onDeathVfx, transform.position, Quaternion.identity);
        Destroy(gameObject);
    }

    private void TurnIntoWisp()
    {
        shouldMoveToPlayer = true;
        anim.gameObject.SetActive(false);
        wispTrail.gameObject.SetActive(true);
        rb.simulated = false;
    }

    private void StopHorizontalMovement()
    {
        RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.down, 1.5f, whatIsGround);

        if (hit.collider != null)
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
    }
}