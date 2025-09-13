using System.Collections.Generic;
using TMPro;
using UnityEngine;

interface IInteractable
{
    void Interact();
}
public class CameraMover : MonoBehaviour
{
    public float sensitivity = 2f;

    [Header("Clamp Settings")]
    public float verticalClamp = 80f;
    public float horizontalClampRange = 90f; // Total allowed rotation range (e.g., 90° means 45° left, 45° right)

    private float rotationX = 0f; // yaw (left-right)
    private float rotationY = 0f; // pitch (up-down)

    private float baseYaw; // starting yaw

    [Header("Interaction Settings")]
    public Transform interactionSource; // Reference to the interaction source (e.g., player camera)
    public float interactRange = 4f;
    public GameObject interactionText;

    public bool canMove = true; // Flag to control camera movement




    private List<GameObject> interactionList = new List<GameObject>(1);
    private Ray r;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        Vector3 rot = transform.localEulerAngles;
        baseYaw = rot.y; // store the initial yaw as center
        rotationX = baseYaw;
        rotationY = rot.x;

        interactionSource = this.transform;  


    }

    void Update()
    {
       handleMouseMovement();
    }

  

    void handleMouseMovement()
    {
        if (!canMove) return; // If movement is disabled, skip processing
        float mouseX = Input.GetAxis("Mouse X") * sensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * sensitivity;

        rotationX += mouseX;
        rotationY -= mouseY;

        // Clamp pitch (up/down)
        rotationY = Mathf.Clamp(rotationY, -verticalClamp, verticalClamp);

        // Clamp yaw (left/right) around baseYaw
        float minYaw = baseYaw - horizontalClampRange / 2f;
        float maxYaw = baseYaw + horizontalClampRange / 2f;
        rotationX = Mathf.Clamp(rotationX, minYaw, maxYaw);

        transform.rotation = Quaternion.Euler(rotationY, rotationX, 0f);
    }
}
