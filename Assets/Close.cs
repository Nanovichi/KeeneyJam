using UnityEngine;
using System.Collections.Generic;
public class Close : MonoBehaviour
{
    public GameObject controlPanel;
    public GameObject cameraUI;
    public GameObject energy;
    public List<GameObject> objectsToDisable = new List<GameObject>();

    public void close()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        controlPanel.SetActive(false);
        cameraUI.SetActive(true);
        energy.SetActive(true);
        foreach (GameObject obj in objectsToDisable)
        {
            if (obj != null)
            {
                obj.SetActive(true);
            }
        }
    }
}
