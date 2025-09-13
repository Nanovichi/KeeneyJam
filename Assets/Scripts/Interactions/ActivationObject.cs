using System.Collections;
using UnityEngine;

public class ActivationObject : MonoBehaviour
{

    private Animator activationAnimator;

    private bool isActivated = false;

    public float desactivationDelay = 2f;


    public float energyPerTick = 20f;       // Amount of energy to add
    public float tickInterval = 2f;         // Time interval in seconds
    private float timer = 0f;

    private void Start()
    {
        activationAnimator = GetComponent<Animator>();
      
    }

    private void Update()
    {
        if (isActivated)
        {
            ConsumeEnergy(energyPerTick);
        }
    }

  
    public void Activate()
    {

        if (activationAnimator != null)
        {
            isActivated = !isActivated;
            activationAnimator.SetBool("Activate", isActivated);
        }
        else
        {
            Debug.LogWarning("ActivationObject: Animator is null, cannot activate.");
        }
        // Additional logic for activation can be added here
        Debug.Log("ActivationObject activated!");
        StartCoroutine(Desactivate());  

    }

    void ConsumeEnergy(float amount)
    {
        timer += Time.deltaTime;

        if (timer >= tickInterval)
        {
            EnergyManager.Instance.energy -= amount;
            if (EnergyManager.Instance.energy < 0)
            {
                EnergyManager.Instance.energy = 0; // Prevent negative energy
            }
            timer = 0f;
        }

    }
    IEnumerator Desactivate()
    {
        yield return new WaitForSeconds(desactivationDelay);
        if(isActivated)
        {
            isActivated = false;
            activationAnimator.SetBool("Activate", false);
        }
       
    }


    
}
