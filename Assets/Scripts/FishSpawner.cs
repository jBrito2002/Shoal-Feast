using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class StageProbabilities
{
    [Range(0f, 100f)] public float etapa1 = 25f;
    [Range(0f, 100f)] public float etapa2 = 25f;
    [Range(0f, 100f)] public float etapa3 = 25f;
    [Range(0f, 100f)] public float etapa4 = 25f;
    [Range(0f, 100f)] public float etapa5 = 25f;

    public float GetWeight(int stage)
    {
        switch (stage)
        {
            case 1: return Mathf.Max(0f, etapa1);
            case 2: return Mathf.Max(0f, etapa2);
            case 3: return Mathf.Max(0f, etapa3);
            case 4: return Mathf.Max(0f, etapa4);
            default: return Mathf.Max(0f, etapa5);
        }
    }

    public void SetWeight(int stage, float value)
    {
        float clamped = Mathf.Max(0f, value);
        switch (stage)
        {
            case 1: etapa1 = clamped; break;
            case 2: etapa2 = clamped; break;
            case 3: etapa3 = clamped; break;
            case 4: etapa4 = clamped; break;
            default: etapa5 = clamped; break;
        }
    }
}

[System.Serializable]
public class FishSpeciesEntry
{
    [HideInInspector] public string displayName;
    public GameObject prefab;
    [Tooltip("Peso de aparición en cada etapa del jugador (pon 0 para que deje de aparecer).")]
    public StageProbabilities probabilidades = new StageProbabilities();
}

public class FishSpawner : MonoBehaviour
{
    [Header("Especies y Probabilidades por Evolución")]
    public List<FishSpeciesEntry> species = new List<FishSpeciesEntry>();

    [Header("Control de Spawn Infinito")]
    public int initialSpawnCount = 18;    // Peces iniciales al cargar el nivel
    public int maxActiveFish = 30;        // Límite máximo simultáneo en escena
    public float minSpawnInterval = 0.4f; // Tiempo mínimo entre apariciones
    public float maxSpawnInterval = 1.7f; // Tiempo máximo entre apariciones

    [Header("Márgenes de Aparición")]
    public float edgeSpawnOffset = 1.5f;  // Distancia fuera del borde izquierdo/derecho al nacer

    void Start()
    {
        for (int i = 0; i < initialSpawnCount; i++)
        {
            SpawnOne(allowOnScreen: true);
        }

        StartCoroutine(InfiniteSpawnRoutine());
    }

    IEnumerator InfiniteSpawnRoutine()
    {
        while (true)
        {
            float waitTime = Random.Range(minSpawnInterval, maxSpawnInterval);
            yield return new WaitForSeconds(waitTime);

            if (LevelManager.instance != null && LevelManager.instance.IsGameEnded)
                continue;

            if (EdibleFish.ActiveFish.Count < maxActiveFish)
            {
                SpawnOne(allowOnScreen: false);
            }
        }
    }

    public float GetWeightForStage(FishSpeciesEntry entry, int playerStage)
    {
        if (entry == null || entry.prefab == null || entry.probabilidades == null) return 0f;
        return entry.probabilidades.GetWeight(playerStage);
    }

    public void SetSpeciesStageWeight(GameObject prefab, int stage, float newWeight)
    {
        foreach (var entry in species)
        {
            if (entry.prefab == prefab && entry.probabilidades != null)
            {
                entry.probabilidades.SetWeight(stage, newWeight);
                break;
            }
        }
    }

    void SpawnOne(bool allowOnScreen)
    {
        if (LevelManager.instance == null) return;

        GameObject prefab = PickWeightedPrefab();
        if (prefab == null) return;

        EdibleFish prefabInfo = prefab.GetComponent<EdibleFish>();
        bool isStatic = prefabInfo != null && prefabInfo.swimSpeed <= 0f;

        float halfW = LevelManager.instance.worldWidth * 0.5f;
        float halfH = LevelManager.instance.worldHeight * 0.5f;

        // Plancton estático o población inicial: dentro del escenario
        if (isStatic || allowOnScreen)
        {
            for (int attempt = 0; attempt < 25; attempt++)
            {
                Vector2 candidate = new Vector2(
                    Random.Range(-halfW + 2f, halfW - 2f),
                    Random.Range(-halfH + 2f, halfH - 2f)
                );

                if (!allowOnScreen && IsOnScreen(candidate, 2.5f))
                    continue;

                GameObject go = Instantiate(prefab, new Vector3(candidate.x, candidate.y, 0f), Quaternion.identity);
                EdibleFish fish = go.GetComponent<EdibleFish>();
                if (fish != null)
                    fish.InitializeMovement(Random.value < 0.5f ? 1 : -1);
                return;
            }
            return;
        }

        // Peces nadadores: aparecen fuera del borde izquierdo o derecho y entran hacia el mapa
        bool spawnOnLeft = Random.value < 0.5f;
        float spawnX = spawnOnLeft ? -(halfW + edgeSpawnOffset) : (halfW + edgeSpawnOffset);
        float spawnY = Random.Range(-halfH + 1.5f, halfH - 1.5f);
        Vector2 edgePos = new Vector2(spawnX, spawnY);

        if (IsOnScreen(edgePos, 1f))
            return;

        GameObject spawned = Instantiate(prefab, new Vector3(edgePos.x, edgePos.y, 0f), Quaternion.identity);
        EdibleFish spawnedFish = spawned.GetComponent<EdibleFish>();
        if (spawnedFish != null)
        {
            spawnedFish.InitializeMovement(spawnOnLeft ? 1 : -1);
        }
    }

    GameObject PickWeightedPrefab()
    {
        int currentStage = (LevelManager.instance != null && LevelManager.instance.player != null)
            ? LevelManager.instance.player.currentStage
            : 1;

        float totalWeight = 0f;
        for (int i = 0; i < species.Count; i++)
        {
            totalWeight += GetWeightForStage(species[i], currentStage);
        }

        if (totalWeight <= 0f) return null;

        float roll = Random.Range(0f, totalWeight);
        float cumulative = 0f;

        for (int i = 0; i < species.Count; i++)
        {
            float weight = GetWeightForStage(species[i], currentStage);
            if (weight <= 0f) continue;

            cumulative += weight;
            if (roll <= cumulative)
                return species[i].prefab;
        }

        return null;
    }

    bool IsOnScreen(Vector2 pos, float margin)
    {
        Camera cam = Camera.main;
        if (cam == null) return false;

        float halfH = cam.orthographicSize + margin;
        float halfW = cam.orthographicSize * cam.aspect + margin;
        Vector2 camPos = cam.transform.position;

        return Mathf.Abs(pos.x - camPos.x) < halfW && Mathf.Abs(pos.y - camPos.y) < halfH;
    }

    void OnValidate()
    {
        float totalStage1 = 0f;
        float totalStage4 = 0f;

        foreach (var s in species)
        {
            totalStage1 += GetWeightForStage(s, 1);
            totalStage4 += GetWeightForStage(s, 4);
        }

        foreach (var s in species)
        {
            if (s.prefab == null)
            {
                s.displayName = "Sin Prefab";
            }
            else
            {
                float pct1 = totalStage1 > 0f ? (GetWeightForStage(s, 1) / totalStage1) * 100f : 0f;
                float pct4 = totalStage4 > 0f ? (GetWeightForStage(s, 4) / totalStage4) * 100f : 0f;
                s.displayName = $"{s.prefab.name}  [E1: {pct1:0}% | E4: {pct4:0}%]";
            }
        }
    }
}