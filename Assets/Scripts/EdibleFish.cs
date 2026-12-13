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
    }

    void Update()
    {
        if (swimSpeed <= 0f) return;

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

    public void UpdateFlip()
    {
        if (sr == null) sr = GetComponent<SpriteRenderer>();
        if (sr != null && direction != 0)
        {
            sr.flipX = (direction > 0) ? !spriteFacesRight : spriteFacesRight;
        }
    }
}