using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EdibleFish : MonoBehaviour
{
    public static readonly List<EdibleFish> ActiveFish = new List<EdibleFish>();

    [Header("Configuración de Especie")]
    public int requiredStage = 1;       // Etapa mínima del jugador para poder comerlo
    public int pointsValue = 25;        // Puntos al ser comido
    public float swimSpeed = 2.5f;      // 0 si es plancton/alga estática
    public bool spriteFacesRight = true;

    [Header("Movimiento Aleatorio y Despawn")]
    public float directionChangeInterval = 2.5f;     // Cada cuánto cambia de ángulo
    [Range(0f, 75f)] public float maxSwimAngle = 35f; // Inclinación diagonal máxima (grados)
    [Range(0f, 0.5f)] public float turnAroundChance = 0.15f; // Probabilidad de girar hacia el otro lado
    public float despawnMargin = 3.5f;  // Distancia fuera del mapa antes de desaparecer
    public float staticLifetime = 25f;  // Tiempo de vida para plancton estático (0 = infinito)

    [Header("Animación")]
    public float eatDuration = 0.4f;    // un poco más que la duración del clip Eat

    [Header("Persecución Condicional (Nivel 2+)")]
    public bool canChase = false;
    public float chaseRange = 6f;
    public float chaseSpeedMultiplier = 1.35f;

    [Header("Huida Condicional (Presas Esquivas)")]
    public bool canFlee = false;
    public float fleeRange = 4.5f;
    public float fleeSpeedMultiplier = 1.4f;

    [Header("Audio")]
    public EatSound eatSound = EatSound.Small;   // Small: pez pequeno y mediano | Big: calamar y depredador

    private Animator anim;
    private bool isEating;
    static readonly int IsMovingHash = Animator.StringToHash("IsMoving");
    static readonly int EatHash      = Animator.StringToHash("Eat");

    [HideInInspector] public int direction = 1; // 1 = derecha, -1 = izquierda

    private SpriteRenderer sr;
    private Vector2 moveDir;
    private float bobOffset;
    private float changeDirTimer;
    private float lifeTimer;
    private bool initializedBySpawner;

    void OnEnable()
    {
        if (!ActiveFish.Contains(this)) ActiveFish.Add(this);
    }

    void OnDisable()
    {
        ActiveFish.Remove(this);
    }

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();
        bobOffset = Random.Range(0f, 10f);

        if (!initializedBySpawner)
        {
            direction = Random.value < 0.5f ? 1 : -1;
            PickRandomAngle(direction);
        }

        UpdateFlip();
    }

    public void InitializeMovement(int horizontalDir)
    {
        direction = horizontalDir >= 0 ? 1 : -1;
        initializedBySpawner = true;
        PickRandomAngle(direction);
        UpdateFlip();
    }

    void PickRandomAngle(int horizontalSign)
    {
        float angleRad = Random.Range(-maxSwimAngle, maxSwimAngle) * Mathf.Deg2Rad;
        moveDir = new Vector2(Mathf.Cos(angleRad) * horizontalSign, Mathf.Sin(angleRad)).normalized;
        changeDirTimer = directionChangeInterval * Random.Range(0.7f, 1.3f);
    }

    void Update()
    {
        // Plancton o alga estática: desaparece tras su tiempo de vida para renovar el mapa
        if (swimSpeed <= 0f)
        {
            if (staticLifetime > 0f)
            {
                lifeTimer += Time.deltaTime;
                if (lifeTimer >= staticLifetime)
                    Destroy(gameObject);
            }
            return;
        }

        if (isEating) return;

        bool isChasing = false;
        bool isFleeing = false;

        PlayerController player = LevelManager.instance != null ? LevelManager.instance.player : null;
        if ((canChase || canFlee) && player != null && player.isAlive)
        {
            Vector2 toPlayer = (Vector2)player.transform.position - (Vector2)transform.position;
            float dist = toPlayer.magnitude;

            // Persigue solo si entra en rango, el jugador es vulnerable y su etapa es menor
            if (canChase && player.IsVulnerable && player.currentStage < requiredStage && dist <= chaseRange)
            {
                isChasing = true;
                Vector2 dir = dist > 0.001f ? toPlayer / dist : moveDir;
                MoveDirected(dir, swimSpeed * chaseSpeedMultiplier, clampInsideWorld: true);
            }
            // Huye si el jugador ya puede comerlo y se acerca demasiado
            else if (canFlee && player.currentStage >= requiredStage && dist <= fleeRange)
            {
                isFleeing = true;
                Vector2 dir = dist > 0.001f ? -toPlayer / dist : moveDir;
                MoveDirected(dir, swimSpeed * fleeSpeedMultiplier, clampInsideWorld: false);
            }
        }

        // Nado libre con cambios aleatorios de trayectoria
        if (!isChasing && !isFleeing)
        {
            changeDirTimer -= Time.deltaTime;
            if (changeDirTimer <= 0f)
            {
                if (Random.value < turnAroundChance)
                    direction = -direction;

                PickRandomAngle(direction);
                UpdateFlip();
            }

            float bobY = Mathf.Sin((Time.time + bobOffset) * 2.5f) * 0.25f;
            Vector2 organicDir = (moveDir + new Vector2(0f, bobY)).normalized;
            MoveDirected(organicDir, swimSpeed, clampInsideWorld: false);
        }

        if (anim != null) anim.SetBool(IsMovingHash, true);

        CheckOutOfBounds();
    }

    void MoveDirected(Vector2 dir, float speed, bool clampInsideWorld)
    {
        Vector3 pos = transform.position + (Vector3)(dir * speed * Time.deltaTime);

        if (clampInsideWorld && LevelManager.instance != null)
        {
            float halfW = LevelManager.instance.worldWidth * 0.5f - 1f;
            float halfH = LevelManager.instance.worldHeight * 0.5f - 1f;
            pos.x = Mathf.Clamp(pos.x, -halfW, halfW);
            pos.y = Mathf.Clamp(pos.y, -halfH, halfH);
        }

        transform.position = pos;

        if (Mathf.Abs(dir.x) > 0.05f)
        {
            int newDir = dir.x > 0f ? 1 : -1;
            if (newDir != direction)
            {
                direction = newDir;
                UpdateFlip();
            }
        }
    }

    void CheckOutOfBounds()
    {
        if (LevelManager.instance == null) return;

        float limitX = LevelManager.instance.worldWidth * 0.5f + despawnMargin;
        float limitY = LevelManager.instance.worldHeight * 0.5f + despawnMargin;

        if (Mathf.Abs(transform.position.x) > limitX || Mathf.Abs(transform.position.y) > limitY)
        {
            Destroy(gameObject);
        }
    }

    public void UpdateFlip()
    {
        if (sr == null) sr = GetComponent<SpriteRenderer>();
        if (sr != null && direction != 0)
        {
            sr.flipX = (direction > 0) ? !spriteFacesRight : spriteFacesRight;
        }
    }

    public void PlayEat()
    {
        if (isEating) return;
        isEating = true;
        AudioManager.PlayEat(eatSound);
        if (anim != null)
        {
            anim.SetBool(IsMovingHash, false);
            anim.SetTrigger(EatHash);
        }
        StartCoroutine(EatRoutine());
    }

    IEnumerator EatRoutine()
    {
        yield return new WaitForSeconds(eatDuration);
        isEating = false;
    }

    void OnDrawGizmosSelected()
    {
        if (canChase)
        {
            Gizmos.color = new Color(1f, 0.3f, 0.2f, 0.5f);
            Gizmos.DrawWireSphere(transform.position, chaseRange);
        }
        if (canFlee)
        {
            Gizmos.color = new Color(0.2f, 0.9f, 1f, 0.5f);
            Gizmos.DrawWireSphere(transform.position, fleeRange);
        }
    }
}