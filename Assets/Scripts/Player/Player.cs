using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

/// 玩家控制器，继承 Entity，初始化所有玩家状态和输入
public class Player : Entity
{
    /// 玩家死亡通知。其他对象可订阅该事件，在玩家死亡时停止与玩家相关的行为。
    public static event Action OnPlayerDeath;

    private UI ui;
    public PlayerInputSet input { get; private set; }
    public Player_SkillManager skillManager { get; private set; }
    public Player_VFX vfx { get; private set; }
    public Entity_Health health { get; private set; }
    public Entity_StatusHandler statusHandler { get; private set; }
    public Player_Combat combat { get; private set; }


    #region State Variables
    public Player_IdleState idleState { get; private set; }
    public Player_MoveState moveState { get; private set; }
    public Player_JumpState jumpState { get; private set; }
    public Player_FallState fallState { get; private set; }
    public Player_WallSlideState wallSlideState { get; private set; }
    public Player_WallJumpState wallJumpState { get; private set; }
    public Player_DashState dashState { get; private set; }
    public Player_BasicAttackState basicAttackState { get; private set; }
    public Player_JumpAttackState jumpAttackState { get; private set; }
    public Player_DeadState deadState { get; private set; }
    public Player_CounterAttackState counterAttackState { get; private set; }
    public Player_SwordThrowState swordThrowState { get; private set; }
    public Player_DomainExpansionState domainExpansionState { get; private set; }

    #endregion

    [Header("Attack detatils")]
    public Vector2[] attackVelocity;
    public Vector2 jumpAttackVelocity;
    public float attackVelocityDuration = 0.1f;
    public float comboResetTime = 1;
    private Coroutine queuedAttackCo;

    [Header("Ultimate ability details")]
    public float riseSpeed = 25;
    public float riseMaxDistance = 3;


    [Header("Movement details")]
    public float moveSpeed;
    public float jumpForce = 5;
    public Vector2 wallJumpForce;
    [Range(0, 1)]
    public float inAirMoveMultiplier = 0.7f;
    [Range(0, 1)]
    public float wallSlideSlowMultiplier = 0.5f;
    [Space]
    public float dashDuration = 0.25f;
    public float dashSpeed = 20f;

    public Vector2 moveInput { get; private set; }
    public Vector2 mousePosition { get; private set; }

    protected override void Awake()
    {
        base.Awake();

        ui = FindAnyObjectByType<UI>();
        vfx = GetComponent<Player_VFX>();
        health = GetComponent<Entity_Health>();
        skillManager = GetComponent<Player_SkillManager>();
        statusHandler = GetComponent<Entity_StatusHandler>();
        combat = GetComponent<Player_Combat>();

        input = new PlayerInputSet();

        idleState = new Player_IdleState(this, stateMachine, "idle");
        moveState = new Player_MoveState(this, stateMachine, "move");
        jumpState = new Player_JumpState(this, stateMachine, "jumpFall");
        fallState = new Player_FallState(this, stateMachine, "jumpFall");
        wallSlideState = new Player_WallSlideState(this, stateMachine, "wallSlide");
        wallJumpState = new Player_WallJumpState(this, stateMachine, "jumpFall");
        dashState = new Player_DashState(this, stateMachine, "dash");
        basicAttackState = new Player_BasicAttackState(this, stateMachine, "basicAttack");
        jumpAttackState = new Player_JumpAttackState(this, stateMachine, "jumpAttack");
        deadState = new Player_DeadState(this, stateMachine, "dead");
        counterAttackState = new Player_CounterAttackState(this, stateMachine, "counterAttack");
        swordThrowState = new Player_SwordThrowState(this, stateMachine, "swordThrow");
        domainExpansionState = new Player_DomainExpansionState(this, stateMachine, "jumpFall");

    }
    protected override void Start()
    {
        base.Start();
        stateMachine.Initialize(idleState);
    }

    public void TeleportPlayer(Vector3 position) => transform.position = position;

    // 减速期间的原始值快照，供协程自然结束或净化强制解除（RestoreAfterSlowDown）时恢复
    private float originalMoveSpeed;
    private float originalJumpForce;
    private float originalAnimSpeed;
    private Vector2 originalWallJump;
    private Vector2 originalJumpAttack;
    private Vector2[] originalAttackVelocity;

    protected override IEnumerator SlowDownEntityCo(float duration, float slowMultiplier)
    {
        SaveMovementSnapshot();

        float speedMultiplier = 1 - slowMultiplier;

        moveSpeed *= speedMultiplier;
        jumpForce *= speedMultiplier;
        anim.speed *= speedMultiplier;
        wallJumpForce *= speedMultiplier;
        jumpAttackVelocity *= speedMultiplier;

        for (int i = 0; i < attackVelocity.Length; i++)
        {
            attackVelocity[i] *= speedMultiplier;
        }

        yield return new WaitForSeconds(duration);

        RestoreMovementSnapshot();
    }

    // 净化等效果强制解除减速时调用：立即恢复被减速修改的属性
    protected override void RestoreAfterSlowDown()
    {
        RestoreMovementSnapshot();
    }

    private void SaveMovementSnapshot()
    {
        originalMoveSpeed = moveSpeed;
        originalJumpForce = jumpForce;
        originalAnimSpeed = anim.speed;
        originalWallJump = wallJumpForce;
        originalJumpAttack = jumpAttackVelocity;
        originalAttackVelocity = (Vector2[])attackVelocity.Clone();
    }

    private void RestoreMovementSnapshot()
    {
        moveSpeed = originalMoveSpeed;
        jumpForce = originalJumpForce;
        anim.speed = originalAnimSpeed;
        wallJumpForce = originalWallJump;
        jumpAttackVelocity = originalJumpAttack;

        for (int i = 0; i < attackVelocity.Length; i++)
        {
            attackVelocity[i] = originalAttackVelocity[i];
        }
    }


    public override void EntityDeath()
    {
        base.EntityDeath();

        // 先通知敌人等监听者停止战斗，再让玩家进入不可操作的死亡状态。
        OnPlayerDeath?.Invoke();
        stateMachine.ChangeState(deadState);
    }


    public void EnterAttackStateWithDelay()
    {
        if (queuedAttackCo != null)
        {
            StopCoroutine(queuedAttackCo);
        }
        queuedAttackCo = StartCoroutine(EnterAttackStateWithDelayCo());
    }

    private IEnumerator EnterAttackStateWithDelayCo()
    {
        yield return new WaitForEndOfFrame();
        stateMachine.ChangeState(basicAttackState);
    }

    private void OnEnable()
    {
        input.Enable();

        input.Player.Mouse.performed += OnMousePosition;

        input.Player.Movement.performed += OnMovementPerformed;
        input.Player.Movement.canceled += OnMovementCanceled;

        input.Player.ToggleSkillTreeUI.performed += OnToggleSkillTreeUI;
        input.Player.TogglelnventoryUl.performed += OnToggleInventoryUI;
        input.Player.Spell.performed += OnSpellPerformed;
        input.Player.Spell.performed += OnTimeEchoPerformed;
    }

    private void OnDisable()
    {
        input.Disable();
        input.Player.Mouse.performed -= OnMousePosition;
        input.Player.Movement.performed -= OnMovementPerformed;
        input.Player.Movement.canceled -= OnMovementCanceled;
        input.Player.ToggleSkillTreeUI.performed -= OnToggleSkillTreeUI;
        input.Player.TogglelnventoryUl.performed -= OnToggleInventoryUI;
        input.Player.Spell.performed -= OnSpellPerformed;
        input.Player.Spell.performed -= OnTimeEchoPerformed;
    }

    private void OnMousePosition(InputAction.CallbackContext ctx) => mousePosition = ctx.ReadValue<Vector2>();
    private void OnMovementPerformed(InputAction.CallbackContext ctx) => moveInput = ctx.ReadValue<Vector2>();
    private void OnMovementCanceled(InputAction.CallbackContext ctx) => moveInput = Vector2.zero;

    private void OnSpellPerformed(InputAction.CallbackContext ctx) => skillManager.shard.TryUseSkill();
    private void OnTimeEchoPerformed(InputAction.CallbackContext ctx) => skillManager.timeEcho.TryUseSkill();

    private void OnToggleSkillTreeUI(InputAction.CallbackContext ctx) => ui.ToggleSkillTreeUI();
    private void OnToggleInventoryUI(InputAction.CallbackContext ctx) => ui.ToggleInventoryUI();
    


}
