using UnityEngine;
using UnityEngine.UI;

public class EnergyManager : MonoBehaviour
{
    public float energy = 1000f;
    public float maxEnergy = 2000f;

    public Slider energySlider;

    public float energyPerTick = 20f;       // Amount of energy to add
    public float tickInterval = 2f;         // Time interval in seconds
    private float timer = 0f;

    public static EnergyManager Instance { get; private set; }


    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // Keep this instance across scenes
        }
        else
        {
            Destroy(gameObject); // Ensure only one instance exists
        }
    }
    private void Start()
    {
        if (energySlider != null)
        {
            energySlider.maxValue = maxEnergy;
            energySlider.value = energy;
        }
    }

    private void Update()
    {
        timer += Time.deltaTime;

        if (timer >= tickInterval)
        {
            Generator();
            timer = 0f;
        }

        UpdateUI();
    }

    private void Generator()
    {
        energy += energyPerTick;
        energy = Mathf.Min(energy, maxEnergy); // Clamp to max
    }

    private void UpdateUI()
    {
        if (energySlider != null)
        {
            energySlider.value = energy;
        }
    }
}
