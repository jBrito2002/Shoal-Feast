using System.Collections;
using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class PlayerController : MonoBehaviour
{
    [Header("Sprites y Estadísticas por Etapa (Índice 0 = Etapa 1)")]
    public bool spriteFacesRight = true;
    public Sprite[] stageSprites;       // asigna sprites distintos por evolución
    public float[] stageScales = { 1f, 1.15f, 1.3f, 1.45f, 1.6f };
    public float[] stageSpeeds = { 6f, 7f, 8f, 9f, 10f };
    public float[] stageCameraSizes = { 5f, 7f, 10f, 12f, 15f };

    [Header("Estado Actual")]
    public int currentStage = 1; // 1, 2, 3...
    public bool isAlive = true;

    [Header("Hitbox por Etapa (X = largo, Y = alto)")]
    public Vector2[] stageHitboxScales = {
        new Vector2(0.85f, 0.85f), // Etapa 1
        new Vector2(0.85f, 0.85f), // Etapa 2
        new Vector2(0.82f, 0.78f), // Etapa 3
        new Vector2(0.75f, 0.50f), // Etapa 4 (cuerpo alargado / aletas)
        new Vector2(0.75f, 0.55f)  // Etapa 5
    };
    public Vector2[] stageHitboxOffsets; // Opcional: mueve el centro hacia la cabeza (ej. X = 0.15)

    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private BoxCollider2D boxCol;
    private CapsuleCollider2D capsuleCol;
    private CircleCollider2D circleCol;
    private Vector2 baseColliderOffset;

    private Vector2 currentVel;
    private Vector2 halfSize = Vector2.one * 0.5f;
    private bool facingRight = true;
    private bool isEvolving = false;
    private float invulTimer = 0f;
    private float pulseScale = 1f;

    public bool IsVulnerable => isAlive && !isEvolving && invulTimer <= 0f;

    [Header("Animación")]
    public RuntimeAnimatorController[] stageControllers; // 0 = Player_Base, 1 = Fish2_Override...
    public float evolveDuration = 0.8f;   // = duración del clip Evo
    public float eatenHideDelay = 0.2f;   // tiempo que se ve al jugador antes de desaparecer al ser comido

    [Header("Audio")]
    public int bigEatFromStage = 4;   // desde esta etapa suena el sonido de comer grande

    private Animator anim;
    static readonly int SpeedHash  = Animator.StringToHash("Speed");
    static readonly int EatHash    = Animator.StringToHash("Eat");
    static readonly int EvolveHash = Animator.StringToHash("Evolve");

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();
        boxCol = GetComponent<BoxCollider2D>();
        capsuleCol = GetComponent<CapsuleCollider2D>();
        circleCol = GetComponent<CircleCollider2D>();
    }

    void Start()
    {
        ApplyStageVisuals(currentStage);
        invulTimer = 2f;
    }

    void Update()
    {
        if (!isAlive) return;

        float dt = Time.deltaTime;

        // Parpadeo de invulnerabilidad
        if (invulTimer > 0f)
        {
            invulTimer -= dt;
            sr.enabled = invulTimer <= 0f || ((int)(Time.time * 12f)) % 2 == 0;
        }
        else
        {
            sr.enabled = true;
        }

        // Escala suave + pulso al evolucionar
        int idx = Mathf.Clamp(currentStage - 1, 0, stageScales.Length - 1);
        float targetScale = stageScales[idx] * pulseScale;
        transform.localScale = Vector3.Lerp(transform.localScale, Vector3.one * targetScale, 1f - Mathf.Exp(-8f * dt));

        // Voltear e inclinar el pez según la dirección de nado
        UpdateOrientation(currentVel, dt);
        if (anim != null) anim.SetFloat(SpeedHash, currentVel.magnitude);
    }

    void FixedUpdate()
    {
        if (!isAlive || (LevelManager.instance != null && LevelManager.instance.IsGameEnded))
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        int idx = Mathf.Clamp(currentStage - 1, 0, stageSpeeds.Length - 1);
        float maxSpeed = stageSpeeds[idx];
        Vector2 desiredVel = ReadMoveInput() * maxSpeed;

        currentVel = Vector2.MoveTowards(currentVel, desiredVel, maxSpeed * 6f * Time.fixedDeltaTime);
        Vector2 nextPos = rb.position + currentVel * Time.fixedDeltaTime;

        // Limitar dentro del océano configurado en LevelManager
        if (LevelManager.instance != null)
        {
            nextPos = LevelManager.instance.ClampToWorld(nextPos, halfSize);
        }

        rb.MovePosition(nextPos);
    }

    Vector2 ReadMoveInput()
    {
        Vector2 move = Vector2.zero;

#if ENABLE_INPUT_SYSTEM
        var kb = Keyboard.current;
        if (kb != null)
        {
            if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) move.x -= 1f;
            if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) move.x += 1f;
            if (kb.sKey.isPressed || kb.downArrowKey.isPressed) move.y -= 1f;
            if (kb.wKey.isPressed || kb.upArrowKey.isPressed) move.y += 1f;
        }
        if (move.sqrMagnitude > 0.01f) return move.normalized;

        if (Mouse.current != null && Mouse.current.leftButton.isPressed && Camera.main != null)
        {
            Vector2 sp = Mouse.current.position.ReadValue();
            Vector3 world = Camera.main.ScreenToWorldPoint(new Vector3(sp.x, sp.y, Mathf.Abs(Camera.main.transform.position.z)));
            Vector2 diff = (Vector2)world - (Vector2)transform.position;
            if (diff.magnitude > 0.3f) return diff.normalized * Mathf.Clamp01(diff.magnitude / 2f);
        }
#else
        move = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        if (move.sqrMagnitude > 0.01f) return move.normalized;

        if (Input.GetMouseButton(0) && Camera.main != null)
        {
            Vector3 world = Camera.main.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, Mathf.Abs(Camera.main.transform.position.z)));
            Vector2 diff = (Vector2)world - (Vector2)transform.position;
            if (diff.magnitude > 0.3f) return diff.normalized * Mathf.Clamp01(diff.magnitude / 2f);
        }
#endif
        return Vector2.zero;
    }

    void UpdateOrientation(Vector2 v, float dt)
    {
        if (Mathf.Abs(v.x) > 0.15f)
            facingRight = v.x > 0f;

        bool newFlipX = facingRight ? !spriteFacesRight : spriteFacesRight;
        if (sr.flipX != newFlipX)
        {
            sr.flipX = newFlipX;
            ApplyColliderOffset();
        }

        float targetAngle = 0f;
        if (v.sqrMagnitude > 0.2f)
        {
            float rawAngle = Mathf.Atan2(v.y, Mathf.Abs(v.x)) * Mathf.Rad2Deg * 0.45f;
            targetAngle = Mathf.Clamp(facingRight ? rawAngle : -rawAngle, -25f, 25f);
        }
        transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.Euler(0f, 0f, targetAngle), 1f - Mathf.Exp(-8f * dt));
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!isAlive) return;

        EdibleFish otherFish = other.GetComponent<EdibleFish>();
        if (otherFish == null) return;

        if (otherFish.requiredStage <= currentStage)
        {
            AudioManager.PlayEat(currentStage >= bigEatFromStage ? EatSound.Big : EatSound.Small);
            
            if (LevelManager.instance != null)
                LevelManager.instance.AddScore(otherFish.pointsValue);

            if (anim != null && !isEvolving) anim.SetTrigger(EatHash);

            Destroy(other.gameObject);
        }
        else if (IsVulnerable)
        {
            
            isAlive = false;
            currentVel = Vector2.zero;
            otherFish.PlayEat();                  // el enemigo anima su mordida
            StartCoroutine(EatenRoutine());
        }
    }

    IEnumerator EatenRoutine()
    {
        yield return new WaitForSeconds(eatenHideDelay);
        sr.enabled = false;
        if (LevelManager.instance != null)
            LevelManager.instance.OnPlayerEaten();
    }

    public void EvolveTo(int newStage)
    {
        if (newStage <= currentStage) return;
        StartCoroutine(EvolveRoutine(newStage));
    }

    IEnumerator EvolveRoutine(int newStage)
    {
        isEvolving = true;
        AudioManager.PlayEvolve();
        if (anim != null) anim.SetTrigger(EvolveHash);
        float t = 0f;
        while (t < evolveDuration)
        {
            t += Time.deltaTime;
            pulseScale = 1f + 0.15f * Mathf.Sin(t * 25f);
            yield return null;
        }
        pulseScale = 1f;
        currentStage = newStage;
        ApplyStageVisuals(currentStage);
        invulTimer = Mathf.Max(invulTimer, 1.2f);
        isEvolving = false;
    }

    void ApplyStageVisuals(int stage)
    {
        int idx = Mathf.Clamp(stage - 1, 0, stageScales.Length - 1);

        if (anim != null && stageControllers != null && idx < stageControllers.Length && stageControllers[idx] != null)
        {
            anim.runtimeAnimatorController = stageControllers[idx];
            anim.Rebind();
            anim.Update(0f);
        }

        if (stageSprites != null && idx < stageSprites.Length && stageSprites[idx] != null)
        {
            sr.sprite = stageSprites[idx];
        }

        if (sr != null && sr.sprite != null)
        {
            halfSize = sr.sprite.bounds.size * stageScales[idx] * 0.45f;
            UpdateHitbox();
        }
    }

    void UpdateHitbox()
    {
        if (sr == null || sr.sprite == null) return;

        Vector2 hbScale = new Vector2(0.85f, 0.85f);
        if (stageHitboxScales != null && stageHitboxScales.Length > 0)
        {
            int scaleIdx = Mathf.Clamp(currentStage - 1, 0, stageHitboxScales.Length - 1);
            hbScale = stageHitboxScales[scaleIdx];
        }

        Vector2 spriteSize = new Vector2(
            sr.sprite.bounds.size.x * hbScale.x,
            sr.sprite.bounds.size.y * hbScale.y
        );

        Vector2 extraOffset = Vector2.zero;
        if (stageHitboxOffsets != null && stageHitboxOffsets.Length > 0)
        {
            int offIdx = Mathf.Clamp(currentStage - 1, 0, stageHitboxOffsets.Length - 1);
            extraOffset = stageHitboxOffsets[offIdx];
        }

        baseColliderOffset = (Vector2)sr.sprite.bounds.center + extraOffset;

        if (boxCol != null)
        {
            boxCol.size = spriteSize;
        }
        if (capsuleCol != null)
        {
            capsuleCol.direction = spriteSize.x >= spriteSize.y ? CapsuleDirection2D.Horizontal : CapsuleDirection2D.Vertical;
            capsuleCol.size = spriteSize;
        }
        if (circleCol != null)
        {
            circleCol.radius = Mathf.Max(spriteSize.x, spriteSize.y) * 0.5f;
        }

        ApplyColliderOffset();
    }

    void ApplyColliderOffset()
    {
        Vector2 adjustedOffset = new Vector2(sr.flipX ? -baseColliderOffset.x : baseColliderOffset.x, baseColliderOffset.y);
        if (boxCol != null) boxCol.offset = adjustedOffset;
        if (capsuleCol != null) capsuleCol.offset = adjustedOffset;
        if (circleCol != null) circleCol.offset = adjustedOffset;
    }

    public void Respawn(Vector2 safePos)
    {
        transform.position = new Vector3(safePos.x, safePos.y, 0f);
        transform.rotation = Quaternion.identity;
        currentVel = Vector2.zero;
        invulTimer = 2.5f;
        isAlive = true;
        sr.enabled = true;
    }

    public float GetTargetCameraSize()
    {
        int idx = Mathf.Clamp(currentStage - 1, 0, stageCameraSizes.Length - 1);
        return stageCameraSizes[idx];
    }
}