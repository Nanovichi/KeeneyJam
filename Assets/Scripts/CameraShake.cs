using UnityEngine;
using DG.Tweening;

public class CameraShake : MonoBehaviour
{
    public static CameraShake Instance { get; private set; }

    [Header("Shake Settings")]
    public float duration = 0.2f;
    public float strength = 0.5f;
    public int vibrato = 10;
    public float randomness = 90f;
    public bool fadeOut = true;

    private Vector3 originalPos;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        originalPos = transform.localPosition;
    }

    public void Shake()
    {Debug.Log("Camera Shake Triggered");
        transform.DOComplete(); // Cancel ongoing shake
        transform.localPosition = originalPos; // Reset before shaking

        transform.DOShakePosition(duration, strength, vibrato, randomness, false, fadeOut)
                 .OnComplete(() => transform.localPosition = originalPos);
    }
}
