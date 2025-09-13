using SmallHedge.SoundManager;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using DG.Tweening;

public class CameraManager : MonoBehaviour
{

    public List<CameraMover> cameraMovers;
    private int currentCameraIndex = 0;



    public float shootCooldown = 0.5f; // time between shots
    private float lastShootTime = -Mathf.Infinity;



    public Transform playerTransform; 


    [Header("Interaction Settings")]
    public Transform interactionSource; // Reference to the interaction source (e.g., player camera)
    public float interactRange = 4f;
      public GameObject interactionText;

    public float bulletForce = 800f;

    public TextMeshProUGUI currentCamera;


    public float attackPrice = 10f; // Price for each attack


    private List<GameObject> interactionList = new List<GameObject>(1);
    private Ray r;

    private void Start()
    {
        interactionSource = this.transform;
        currentCamera.text = "Cam" + " " + currentCameraIndex;
        playerTransform = cameraMovers[currentCameraIndex].transform;
    }
    private void Update()
    {
        if (GameManager.Instance.isTutorial)
        {
            InteractionTutorial();
        }
        else
        {
            ChangeCameras();
            InteractionRay();
            HandleShooting();
        }
      
    }

    public void ResetMovement()
    {
        cameraMovers[currentCameraIndex].canMove = !cameraMovers[currentCameraIndex].canMove;
    }
    public void StopMovement()
    {
        cameraMovers[currentCameraIndex].canMove = false;
    }

    void ChangeCameras() {

        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            cameraMovers[currentCameraIndex].gameObject.SetActive(false);
            currentCameraIndex--;
            if (currentCameraIndex < 0)
            {
                currentCameraIndex = cameraMovers.Count - 1; 
            }
            currentCamera.text = "Cam"+ " " + currentCameraIndex;
            cameraMovers[currentCameraIndex].gameObject.SetActive(true);
            playerTransform = cameraMovers[currentCameraIndex].transform;
        }
        if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            cameraMovers[currentCameraIndex].gameObject.SetActive(false);
            currentCameraIndex++;
            if (currentCameraIndex >= cameraMovers.Count)
            {
                currentCameraIndex = 0; 
            }
            currentCamera.text = "Cam" +" "+ currentCameraIndex;
            cameraMovers[currentCameraIndex].gameObject.SetActive(true);
            playerTransform = cameraMovers[currentCameraIndex].transform;
        }

    }
    private Dictionary<GameObject, Vector3> originalScales = new();
    void InteractionTutorial()
    {
        r = new Ray(interactionSource.position, interactionSource.forward);
        Debug.DrawRay(interactionSource.position, interactionSource.forward * interactRange, Color.red, 2f);

        if (Physics.Raycast(r, out RaycastHit hitInfo, interactRange))
        {
            if (hitInfo.collider.gameObject.TryGetComponent(out IInteractable interactObj))
            {
                GameObject interactable = hitInfo.collider.gameObject;

                // Save original scale if not already
                if (!originalScales.ContainsKey(interactable))
                    originalScales[interactable] = interactable.transform.localScale;

                if (!interactionList.Contains(interactable))
                {
                    interactionList.Add(interactable);

                    // ✅ Text color to yellow
                    TextMeshPro tmp = interactable.GetComponentInChildren<TextMeshPro>();
                    tmp.DOColor(Color.yellow, 0.3f);

                    // ✅ Scale up X and Z (keep original Y)
                    Vector3 targetScale = originalScales[interactable];
                    targetScale.x *= 1.2f;
                    targetScale.z *= 1.2f;
                    interactable.transform.DOScale(targetScale, 0.3f).SetEase(Ease.OutBack);
                }

                interactionText.SetActive(true);

                if (Input.GetKeyDown(KeyCode.Mouse0) && !interactable.TryGetComponent<Ennemy>(out _))
                {
                    SoundManager.PlaySound(SoundType.power_on);
                    interactObj.Interact();
                }
            }
            else
            {
                interactionText.SetActive(false);
            }
        }
        else
        {
            interactionText.SetActive(false);
        }

        // ✅ Reset when out of range
        if (!interactionText.activeSelf && interactionList.Count > 0)
        {
            GameObject last = interactionList[0];
            if (last != null)
            {
                // Reset text color to white
                TextMeshPro tmp = last.GetComponentInChildren<TextMeshPro>();
                tmp.DOColor(Color.white, 0.3f);

                // Scale back to original
                if (originalScales.TryGetValue(last, out Vector3 originalScale))
                {
                    last.transform.DOScale(originalScale, 0.3f).SetEase(Ease.OutBack);
                }
            }

            interactionList.RemoveAt(0);
        }
    }

    void InteractionRay()
    {
        r = new Ray(interactionSource.position, interactionSource.forward);
        Debug.DrawRay(interactionSource.position, interactionSource.forward * interactRange, Color.red, 2f);

        if (Physics.Raycast(r, out RaycastHit hitInfo, interactRange))
        {
            if (hitInfo.collider.gameObject.TryGetComponent(out IInteractable interactObj))
            {
                GameObject interactable = hitInfo.collider.gameObject;

                interactionList.Add(interactable);
                interactable.GetComponent<Outline>().enabled = true;
                interactionText.SetActive(true);

                if (Input.GetKeyDown(KeyCode.Mouse0) && !interactable.TryGetComponent<Ennemy>(out _))
                {
                    
                    interactObj.Interact();
                }
            }
            else
            {
                interactionText.SetActive(false);
            }
        }
        else
        {
            interactionText.SetActive(false);
        }

        if (interactionText.activeSelf == false && interactionList.Count != 0)
        {
            interactionList[0].gameObject.GetComponent<Outline>().enabled = false;
            interactionList.RemoveAt(0);
        }
    }
    void HandleShooting()
    {
        if (Input.GetKeyDown(KeyCode.Mouse1) && Time.time >= lastShootTime + shootCooldown)
        {
            lastShootTime = Time.time;

            Ray shootRay = new Ray(interactionSource.position, interactionSource.forward);
            if (Physics.Raycast(shootRay, out RaycastHit hit, 100f))
            {
                Shoot(hit.point);
            }
            else
            {
                // shoot in the direction if nothing is hit
                Shoot(interactionSource.position + interactionSource.forward * 100f);
            }
        }
    }
    void Shoot(Vector3 targetPoint)
    {
        if(GameManager.Instance.isTutorial)
        {
            Debug.Log("Shooting is disabled in tutorial mode.");
            return;
        }
        if (EnergyManager.Instance.energy < attackPrice)
        {
            SoundManager.PlaySound(SoundType.error);
            return;
        }
        else
        {

            EnergyManager.Instance.energy -= attackPrice;
            GameObject bulletObj = ObjectPool.Instance.SpawnFromPool("Bullet", interactionSource.position + Vector3.forward *2.5f, Quaternion.identity);
            bulletObj.transform.position = interactionSource.position;

            Vector3 dir = (targetPoint - interactionSource.position).normalized;
            Quaternion lookRot = Quaternion.LookRotation(dir);
            Vector3 euler = lookRot.eulerAngles;
            euler.x = 90f; // Fix the x rotation
            bulletObj.transform.rotation = Quaternion.Euler(euler);

            Rigidbody rb = bulletObj.GetComponent<Rigidbody>();
            bulletObj.SetActive(true);
            rb.linearVelocity = Vector3.zero;
            rb.AddForce(dir * bulletForce);
            SoundManager.PlaySound(SoundType.shooting, cameraMovers[currentCameraIndex].gameObject.GetComponent<AudioSource>(),1f);
        }
        
        }
        
    }


