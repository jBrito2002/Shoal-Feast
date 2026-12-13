using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class FishSpeciesEntry
{
    public GameObject prefab;
    public int targetCount = 6; // Cuántos de este tipo mantener en el mapa
}

public class FishSpawner : MonoBehaviour
{
    [Header("Especies de este Nivel")]
    public List<FishSpeciesEntry> species = new List<FishSpeciesEntry>();
    public float checkInterval = 0.5f;

    private float timer;

    void Start()
    {
        // Poblar el mapa al iniciar el nivel
        for (int i = 0; i < 40; i++)
        {
            MaintainPopulations(true);
        }
    }

    void Update()
    {
        if (LevelManager.instance != null && LevelManager.instance.IsGameEnded) return;

        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            timer = checkInterval;
            MaintainPopulations(false);
        }
    }

    void MaintainPopulations(bool allowOnScreen)
    {
        if (LevelManager.instance == null) return;

        foreach (var entry in species)
        {
            if (entry.prefab == null) continue;

            EdibleFish prefabInfo = entry.prefab.GetComponent<EdibleFish>();
            if (prefabInfo == null) continue;

            // Contar cuántos peces activos coinciden con esta especie
            int currentCount = 0;
            foreach (var active in EdibleFish.ActiveFish)
            {
                if (active != null && active.requiredStage == prefabInfo.requiredStage && active.pointsValue == prefabInfo.pointsValue)
                    currentCount++;
            }

            if (currentCount < entry.targetCount)
            {
                SpawnOne(entry.prefab, allowOnScreen);
            }
        }
    }

    void SpawnOne(GameObject prefab, bool allowOnScreen)
    {
        float halfW = LevelManager.instance.worldWidth * 0.5f - 2f;
        float halfH = LevelManager.instance.worldHeight * 0.5f - 2f;

        for (int attempt = 0; attempt < 25; attempt++)
        {
            Vector2 candidate = new Vector2(Random.Range(-halfW, halfW), Random.Range(-halfH, halfH));

            if (!allowOnScreen && IsOnScreen(candidate, 2.5f))
                continue;

            GameObject go = Instantiate(prefab, new Vector3(candidate.x, candidate.y, 0f), Quaternion.identity);
            EdibleFish fish = go.GetComponent<EdibleFish>();
            if (fish != null)
            {
                fish.direction = Random.value > 0.5f ? 1 : -1;
                fish.UpdateFlip();
            }
            return;
        }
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
}