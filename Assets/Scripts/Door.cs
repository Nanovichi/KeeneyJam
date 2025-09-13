using UnityEngine;
using DG.Tweening;
using SmallHedge.SoundManager;
interface IITarget
{
    // Interface for interactable targets
    void Reaction();
}
public class Door : MonoBehaviour,IITarget
{
    public int health = 100;

    public bool isFinal = false;// Health of the door

    public void Reaction()
    {
        // Shake the door
        SoundManager.PlaySound(SoundType.Door,this.gameObject.GetComponent<AudioSource>());
        transform.DOKill();
        transform.DOShakePosition(0.3f, 0.2f, 10, 90, false, true);
        // duration, strength, vibrato, randomness, fadeOut, snapping

        if (health - 20 <= 0)
        {
            Debug.Log("Door is destroyed!");
            gameObject.SetActive(false);
            if(isFinal)
            {
                // Trigger end of game or level completion
                GameManager.Instance.Loose();
            }
        }
        else
        {
            health -= 20;
        }
    }


  
}
