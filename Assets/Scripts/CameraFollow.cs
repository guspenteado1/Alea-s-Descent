using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public float MoveSpeed = 5f; 
    public float BaseShakeIntensity = 0.00f;
    public float ShakeIncreasePerLevel = 0.0005f;
    public float ShakeFrequency = 0.01f;
    private Transform m_PlayerTransform;
    private float m_ZOffset;
    private float m_ShakeTimer = 0f;

    void Start()
    {
        m_ZOffset = transform.position.z;
        TryGetPlayerTransform();
    }

    void LateUpdate()
    {
        if (m_PlayerTransform == null)
        {
            TryGetPlayerTransform();
        }

        if (m_PlayerTransform != null)
        {
            Vector3 targetPosition = new Vector3(
                m_PlayerTransform.position.x, 
                m_PlayerTransform.position.y, 
                m_ZOffset
            );

            transform.position = Vector3.MoveTowards(
                transform.position, 
                targetPosition, 
                MoveSpeed * Time.deltaTime
            );

            ApplyGradualShake();
        }
    }

    private void ApplyGradualShake()
    {
        if (GameManager.Instance == null) return;

        int currentLevel = GameManager.Instance.CurrentLevel;

        if (currentLevel < 7) return;

        float shakeIntensity = BaseShakeIntensity + (ShakeIncreasePerLevel * (currentLevel - 5));

        m_ShakeTimer += Time.deltaTime * ShakeFrequency;

        float offsetX = Mathf.PerlinNoise(m_ShakeTimer, 0f) - 0.5f;
        float offsetY = Mathf.PerlinNoise(0f, m_ShakeTimer) - 0.5f;

        transform.position += new Vector3(offsetX, offsetY, 0f) * shakeIntensity;
    }

    private void TryGetPlayerTransform()
    {
        if (GameManager.Instance != null && GameManager.Instance.PlayerController != null)
        {
            m_PlayerTransform = GameManager.Instance.PlayerController.transform;
        }
    }
}
