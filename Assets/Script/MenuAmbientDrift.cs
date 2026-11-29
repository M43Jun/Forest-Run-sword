using UnityEngine;

/// <summary>
/// Menggerakkan objek langit (awan / burung) melintasi layar secara loop mulus.
/// </summary>
public class MenuAmbientDrift : MonoBehaviour
{
    [SerializeField] private float speed = 0.45f;
    [SerializeField] private float minX = -13f;
    [SerializeField] private float maxX = 13f;
    [SerializeField] private float bobAmplitude = 0.08f;
    [SerializeField] private float bobSpeed = 1.4f;

    private float baseY;
    private float phase;

    void Start()
    {
        baseY = transform.position.y;
        phase = Random.Range(0f, Mathf.PI * 2f);
    }

    void Update()
    {
        Vector3 pos = transform.position;
        pos.x += speed * Time.unscaledDeltaTime;

        if (speed > 0f && pos.x > maxX)
        {
            pos.x = minX;
        }
        else if (speed < 0f && pos.x < minX)
        {
            pos.x = maxX;
        }

        pos.y = baseY + Mathf.Sin(Time.unscaledTime * bobSpeed + phase) * bobAmplitude;
        transform.position = pos;
    }
}
