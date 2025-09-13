using SmallHedge.SoundManager;
using Unity.VisualScripting;
using UnityEngine;

public class Levier : MonoBehaviour,IInteractable
{

    public ActivationObject activationObject;

    public float activationPrice = 10f; // Price to activate the lever
    private Animator leverAnimator;
    bool isActivated = false;


    void Start()
    {
        
        leverAnimator = GetComponent<Animator>();
        isActivated = false;
    }

    public void Interact()
    {
        if (activationObject != null)
        {
            if (!isActivated && EnergyManager.Instance.energy >= activationPrice)
            {
                SoundManager.PlaySound(SoundType.power_on, this.gameObject.GetComponent<AudioSource>());
                activationObject.Activate();
                leverAnimator.SetBool("Activate", true);
                isActivated = true;
                EnergyManager.Instance.energy -= activationPrice;
            }
            else if (isActivated)
            {
                activationObject.Activate();
                leverAnimator.SetBool("Activate", false);
                isActivated = false;
                EnergyManager.Instance.energy += activationPrice; 
            }
            else
            {
               SoundManager.PlaySound(SoundType.error, this.gameObject.GetComponent<AudioSource>());
                Debug.Log("Not enough energy to activate the lever.");
            }
        }
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created



}
