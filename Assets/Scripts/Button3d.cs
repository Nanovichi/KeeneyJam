using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Button3d : MonoBehaviour,IInteractable
{
    public GameObject controlPanel;
    public GameObject camerUi;
    public GameObject energy;
    public List<GameObject> objectsToDisable = new List<GameObject>();
    public int buttonID;  
    
    public void Interact()
    {
        switch (buttonID) { 
        case 0:
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1); 
                break;
        case 1:
            Debug.Log("Button 1 pressed, performing action 1");
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
                controlPanel.SetActive(true);
                camerUi.SetActive(false);
                energy.SetActive(false);
                foreach (GameObject obj in objectsToDisable)
                {
                    if (obj != null)
                    {
                        obj.SetActive(false);
                    }
                }
                break;
        }
    }

    

}
