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

    private Animator anim;
    private bool isEating;
    static readonly int IsMovingHash = Animator.StringToHash("IsMoving");
    static readonly int EatHash      = Animator.StringToHash("Eat");

    [HideInInspector] public int direction = 1; // 1 = derecha, -1 = izquierda

    private SpriteRenderer sr;
    private float bobOffset;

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
        bobOffset = Random.Range(0f, 10f);
        UpdateFlip();
        anim = GetComponent<Animator>();   // null en el plancton, y está bien
    }

    void Update()
    {
        if (isEating) return;            // se queda quieto mientras come
        if (swimSpeed <= 0f) return;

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
                Vector2 dir = dist > 0.001f ? toPlayer / dist : Vector2.right * direction;
                MoveDirected(dir, swimSpeed * chaseSpeedMultiplier);
            }
            // Huye si el jugador ya puede comerlo y se acerca demasiado
            else if (canFlee && player.currentStage >= requiredStage && dist <= fleeRange)
            {
                isFleeing = true;
                Vector2 dir = dist > 0.001f ? -toPlayer / dist : Vector2.right * direction;
                MoveDirected(dir, swimSpeed * fleeSpeedMultiplier);
            }
        }

        // Patrulla original cuando no persigue ni huye
        if (!isChasing && !isFleeing)
        {
            // Nado horizontal + leve ondulación vertical natural
            float bobY = Mathf.Sin((Time.time + bobOffset) * 2.5f) * 0.35f;
            Vector3 move = new Vector3(direction * swimSpeed, bobY, 0f) * Time.deltaTime;
            transform.position += move;

            // Dar la vuelta si llega al borde del mapa
            if (LevelManager.instance != null)
            {
                float halfW = LevelManager.instance.worldWidth * 0.5f - 1f;
                if (transform.position.x > halfW && direction > 0)
                {
                    direction = -1;
                    UpdateFlip();
                }
                else if (transform.position.x < -halfW && direction < 0)
                {
                    direction = 1;
                    UpdateFlip();
                }
            }
        }

        if (anim != null) anim.SetBool(IsMovingHash, true);
    }

    void MoveDirected(Vector2 dir, float speed)
    {
        Vector3 pos = transform.position + (Vector3)(dir * speed * Time.deltaTime);

        if (LevelManager.instance != null)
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