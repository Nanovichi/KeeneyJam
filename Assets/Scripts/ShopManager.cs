using SmallHedge.SoundManager;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;

public class ShopManager : MonoBehaviour
{
    public TMP_Text scoreText;


    public CameraManager cameraManager;
    public List<Turret> turrets = new List<Turret>();


    public Door door; 

    public Upgrade GeneratorUpgrade;
    public TMP_Text GeneratorText;

    public Upgrade FireRate;
    public TMP_Text fireRateText;

    public Upgrade Turrets;
    public TMP_Text TurretsText;



    void Start()
    {
        GeneratorUpgrade = new Upgrade
        {
            name = "Energy Generation",
            baseCost = 100,
            maxLevel = 3,
            costMultiplier = 2f,
            applyUpgrade = (level) =>
            {
                EnergyManager.Instance.energyPerTick += 10f;
                EnergyManager.Instance.tickInterval -= 1f; 
            }
        };
        FireRate = new Upgrade
        {
            name = "Fire Rate",
            baseCost = 50,
            maxLevel = 3,
            costMultiplier = 1.5f,
            applyUpgrade = (level) =>
            {
                cameraManager.shootCooldown -=0.2f; // Decrease fire rate by 20%
                Debug.Log($"Fire Rate upgraded to level {level}");
            }
        };
        Turrets = new Upgrade
        {
            name = "Turrets",
            baseCost = 200,
            maxLevel = 3,
            costMultiplier = 2f,
            applyUpgrade = (level) =>
            {
                foreach (var turret in turrets)
                {
                    turret.fireRate += 0.25f; 
                    turret.range += 5f; // Increase range by 5 units
                    turret.bulletForce += 50f; // Increase bullet force by 50
                    turret.energyPerTick += 10f; // Increase energy per tick by 10
                    turret.tickInterval -= 0.5f; // Decrease tick interval by 0.5 seconds
                    turret.activationPrice += 10f; // Decrease activation price by 5

                }
                Debug.Log($"Turrets upgraded to level {level}");
            }
        };

        UpdateUI();
    }

    public void BuyGeneratorUpgrade1()
    {
        TryBuy(GeneratorUpgrade);
    }

    public void BuyFireRateUpgrade()
    {
        TryBuy(FireRate);
    }
    public void BuyTurretsUpgrade()
    {
        TryBuy(Turrets);
    }

    private void TryBuy(Upgrade upgrade)
    {
        if (!upgrade.CanUpgrade) return;

        float cost = upgrade.CurrentCost;
        if (GameManager.Instance.score >= cost)
        {
            SoundManager.PlaySound(SoundType.power_on);
            GameManager.Instance.score -= cost;
            upgrade.UpgradeOnce();
            UpdateUI();
        }
        else
        {
            SoundManager.PlaySound(SoundType.error);

        }
    }

    public void UpdateUI()
    {
        scoreText.text = "Score: $" + GameManager.Instance.score;

        if (!GeneratorUpgrade.CanUpgrade)
            GeneratorText.text = "Generator - MAX";
        else
            GeneratorText.text = $"Generator (Lv {GeneratorUpgrade.level}) - ${GeneratorUpgrade.CurrentCost}";

        if (!FireRate.CanUpgrade)
            fireRateText.text = "Fire Rate - MAX";
        else
            fireRateText.text = $"Fire Rate (Lv {FireRate.level}) - ${FireRate.CurrentCost}";
        if (!Turrets.CanUpgrade)
            TurretsText.text = "Turrets - MAX";
        else
            TurretsText.text = $"Turrets (Lv {Turrets.level}) - ${Turrets.CurrentCost}";


    }
}
