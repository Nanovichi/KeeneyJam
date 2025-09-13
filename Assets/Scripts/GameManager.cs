using NUnit.Framework;
using SmallHedge.SoundManager;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
  
    public bool isTutorial = false; // Flag to indicate if the game is in tutorial mode 

    public float score = 0f; // Example score variable  

    public GameObject shopUI;

    public GameObject cameraUI;
    public GameObject EnergyUI;

    

    public List<EnnemySpawner> ennemySpawners = new List<EnnemySpawner>();


    public TextMeshProUGUI waveText;
    public TextMeshProUGUI countdownText;

    public List<Wave> waves = new();
    public int currentWaveIndex = 0;
    private float waveTimer = 0f;
    private bool isWaveActive = false;
    private float timeBetweenWaves = 10f;


    public GameObject homeButton;


    public ShopManager shopManager; // Reference to the ShopManager for shop functionality



    [Header("Loose Settings")]
    public GameObject LoosePanel;
    public TextMeshProUGUI looseText;
    private List<string> looseMessages = new List<string>
    {
        "Alert: All systems compromised. Intruders threw a party in Sector 4. You weren’t invited. Facility integrity: 0%. Hope your résumé is up to date.",
        "You had cameras. You had power. You had control. And now… you have regret. The intruders thank you for the warm welcome.",
        "Mission Failed. The enemy waltzed in, helped themselves to everything, and even used your chair. The facility’s gone, but hey, at least you looked cool flipping through cameras.",
        "The AI trusted you. The system trusted you. Even the vending machine trusted you. Now it dispenses nothing but despair. Well done, Operator.",
        "Security log #FINAL: All defenses breached. Enemy dance party detected in the main control room. Operator observed sipping tea. Ending simulation.",
        "In a shocking twist, turning everything off and hoping for the best didn’t work. The enemies thank you for the smooth entry. Game over, Chief.",
        "You watched them come. You watched them conquer. And then you just… watched. Maybe next time, hit some buttons too."
    };

    [Header("Win Settings")]
    public GameObject WinPanel; // Reference to the win panel UI
    public TextMeshProUGUI winText; // Reference to the win text UI
    private List<string> winMessages = new List<string>
    {
        "Congratulations! You have successfully defended the facility!",
        "Victory! The intruders have been repelled!",
        "Well done! The facility is safe once again!",
        "You did it! The enemies have been defeated!",
        "Mission accomplished! The facility is secure!"
    };



    public CameraManager cameraManager; // Reference to the CameraManager for camera control

    // Reference to the shop UI GameObject    
    public static GameManager Instance { get; private set; }
    private void Awake()
    {
        if(Instance == null)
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
        SoundManager.StopMusic();
        if (waves.Count > 0)
        {
            StartNextWave();
        }
        if(looseText != null || winText != null)
        {
            looseText.text = looseMessages[Random.Range(0, looseMessages.Count)];
            winText.text = winMessages[Random.Range(0, winMessages.Count)];
            return;
        }
       
    }
    private IEnumerator UpdateWaveTimer()
    {
        while (waveTimer > 0)
        {
            waveTimer -= Time.deltaTime;
            countdownText.text = $"Time Left: {Mathf.Ceil(waveTimer)}s";
            yield return null;
        }

        EndWave();
    }
    public void EndWave()
    {
        isWaveActive = false;

        foreach (var spawner in ennemySpawners)
            spawner.enabled = false;
        SoundManager.StopMusic();
        KillAllEnemies(); 
        
        // Kill all enemies at the end of the wave
        StartCoroutine(StartNextWaveAfterDelay());
    }

    private IEnumerator StartNextWaveAfterDelay()
    {
        float countdown = timeBetweenWaves;
        while (countdown > 0)
        {
            countdownText.text = $"Next wave in: {Mathf.Ceil(countdown)}s";
            countdown -= Time.deltaTime;
            yield return null;
        }

        currentWaveIndex++;
        StartNextWave();
    }
    public void Win()
    {
        Cursor.lockState = CursorLockMode.None; // Unlock the cursor
        Cursor.visible = true;
        WinPanel.SetActive(true); // Show the win panel
        cameraManager.enabled = false; // Disable camera movement
        cameraUI.SetActive(false); // Hide camera UI
        EnergyUI.SetActive(false); // Hide energy UI
        waveText.gameObject.SetActive(false); // Hide wave text
        countdownText.gameObject.SetActive(false); // Hide countdown text
        homeButton.SetActive(true);
        cameraManager.StopMovement();// Show home button
        Time.timeScale = 0f; // Pause the game

    }
    public void MainMenu()
    {
        SceneManager.LoadScene(0); // Load the main menu scene (assuming it's the previous scene)
    }
    public void Retry()
    {
       SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex); // Reload the current scene
        LoosePanel.SetActive(false); // Hide the loose panel
        cameraManager.enabled = true; // Enable camera movement
        cameraUI.SetActive(true); // Show camera UI
        EnergyUI.SetActive(true); // Show energy UI
        waveText.gameObject.SetActive(true); // Show wave text
        countdownText.gameObject.SetActive(true); // Show countdown text
        Time.timeScale = 1f; // Resume time
        Cursor.lockState = CursorLockMode.Locked; // Lock the cursor
        Cursor.visible = false; // Hide the cursor
    }
    public void Loose()
    {
        Cursor.lockState = CursorLockMode.None; // Unlock the cursor
        Cursor.visible = true;
        LoosePanel.SetActive(true);
        cameraManager.enabled = false; // Disable camera movement
        cameraUI.SetActive(false); // Hide camera UI
        EnergyUI.SetActive(false); // Hide energy UI
        waveText.gameObject.SetActive(false); // Hide wave text
        countdownText.gameObject.SetActive(false);
        homeButton.SetActive(true);
        cameraManager.StopMovement(); 

        Time.timeScale = 0f;
        // Show the loose panel 

    } // Example method to handle losing the game

    public void AddScore(float amount)
    {
        score += amount;
    }
    public void ToggleShop()
    {
        shopManager.UpdateUI(); // Update the shop UI before toggling
        bool isOpen = shopUI.activeSelf;


        cameraUI.SetActive(isOpen);
        EnergyUI.SetActive(isOpen);
        waveText.gameObject.SetActive(isOpen);
        countdownText.gameObject.SetActive(isOpen);
        shopUI.SetActive(!isOpen);
        cameraManager.ResetMovement(); 
        cameraManager.enabled = isOpen;
        homeButton.SetActive(!isOpen); // Show or hide the home button based on shop state

        Time.timeScale = isOpen ? 1f : 0f;

        Cursor.lockState = isOpen ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !isOpen;
    }

    private void Update()
    {
        CheckState();
        if(Input.GetKeyDown(KeyCode.Escape))
        {
            ToggleShop(); // Toggle shop UI when Escape is pressed
        }
    }
    public void KillAllEnemies()
    {
        foreach (var spawner in ennemySpawners)
        {
            foreach (var enemy in spawner.curentEnnemies.ToArray()) // Copy to avoid modifying during iteration
            {
                if (enemy != null && enemy.gameObject.activeInHierarchy)
                {
                    enemy.Die();
                     // Return the enemy to the pool
                }
            }

            spawner.curentEnnemies.Clear(); // Clear the list to reset tracking
        }
    }

    public void StartNextWave()
    {
        if (currentWaveIndex >= waves.Count)
        {
            Debug.Log("All waves completed!");
            Win(); // Call Win method if all waves are completed
            return;
        }
        SoundManager.PlaySound(SoundType.Music,null,0.15f);
        Wave wave = waves[currentWaveIndex];
        waveTimer = wave.duration;
        isWaveActive = true;

        foreach (var spawner in ennemySpawners)
            spawner.enabled = false;

        foreach (var spawner in wave.activeSpawners)
        {
            spawner.spawnInterval = wave.spawnInterval;
            spawner.maxEnnemies = wave.enemyCount;
            spawner.minSpeed = wave.enemyMinSpeed;
            spawner.maxSpeed = wave.enemyMaxSpeed;

            spawner.enabled = true;
        }

        StartCoroutine(UpdateWaveTimer());
        waveText.text = $"Wave {currentWaveIndex + 1}";
    }

    void CheckState()
    {
               if (EnergyManager.Instance.energy <= 10)
        {
            Debug.Log("Game Over: Not enough energy!");
            Loose();
        }
    }
}
[System.Serializable]
public class Upgrade
{
    public string name;
    public float baseCost;
    public int level = 0;
    public int maxLevel = 5;
    public float costMultiplier = 1.5f;
    public System.Action<int> applyUpgrade;

    public float CurrentCost => Mathf.Round(baseCost * Mathf.Pow(costMultiplier, level));

    public bool CanUpgrade => level < maxLevel;

    public void UpgradeOnce()
    {
        if (!CanUpgrade) return;
        level++;
        applyUpgrade?.Invoke(level);
    }
}
[System.Serializable]
public class Wave
{
    public int enemyCount;
    public float spawnInterval;
    public float enemyMinSpeed;
    public float enemyMaxSpeed;
    public float duration;

    public List<EnnemySpawner> activeSpawners; // assign these in the Inspector
}