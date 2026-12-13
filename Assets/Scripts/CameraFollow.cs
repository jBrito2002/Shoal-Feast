using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public PlayerController player;
    public float followSmooth = 5f;
    public float zoomSmooth = 2f;

    private Camera cam;

    void Awake()
    {
        cam = GetComponent<Camera>();
    }

    void LateUpdate()
    {
        if (player == null) return;

        float dt = Time.deltaTime;

        // Zoom suave según la etapa actual del jugador
        float targetSize = player.GetTargetCameraSize();
        cam.orthographicSize = Mathf.Lerp(cam.orthographicSize, targetSize, 1f - Mathf.Exp(-zoomSmooth * dt));

        Vector3 targetPos = player.transform.position;

        // No salir de los límites del escenario
        if (LevelManager.instance != null)
        {
            float halfH = cam.orthographicSize;
            float halfW = halfH * cam.aspect;
            float maxX = Mathf.Max(0f, LevelManager.instance.worldWidth * 0.5f - halfW);
            float maxY = Mathf.Max(0f, LevelManager.instance.worldHeight * 0.5f - halfH);

            targetPos.x = Mathf.Clamp(targetPos.x, -maxX, maxX);
            targetPos.y = Mathf.Clamp(targetPos.y, -maxY, maxY);
        }

        Vector3 pos = transform.position;
        float k = 1f - Mathf.Exp(-followSmooth * dt);
        pos.x = Mathf.Lerp(pos.x, targetPos.x, k);
        pos.y = Mathf.Lerp(pos.y, targetPos.y, k);
        pos.z = -10f;
        transform.position = pos;
    }
}