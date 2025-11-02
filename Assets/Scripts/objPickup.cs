using UnityEngine;

public class objPickup : MonoBehaviour
{
    [Header("Crosshairs")]
    public GameObject crosshair1, crosshair2;

    [Header("References")]
    public Transform objTransform;     // Object itself
    public Transform cameraTrans;      // Player camera
    public Rigidbody objRigidbody;

    [Header("Settings")]
    public float throwAmount = 50f;     // How fast the object is thrown
    public float dropTime = 10f;        // Auto-drop timer
    public float swingSensitivity = 3f; // Mouse swing threshold

    private bool pickedup = false;
    private bool interactable = false;
    private float pickupTimer;
    private Vector3 lastMousePosition;

    void Update()
    {
        CheckInteractable();

        // PICK UP
        if (interactable && !pickedup)
        {
            if (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.A))
            {
                PickUpObject();
            }
        }

        // PICKED UP LOGIC
        if (pickedup)
        {
            pickupTimer += Time.deltaTime;

            // Auto-drop
            if (pickupTimer >= dropTime)
            {
                DropObject();
            }

            // Throw via mouse swing or X
            Vector3 mouseDelta = Input.mousePosition - lastMousePosition;
            if (mouseDelta.magnitude > swingSensitivity || Input.GetKeyDown(KeyCode.X))
            {
                ThrowObject();
            }

            lastMousePosition = Input.mousePosition;
        }
    }

    // Check if object is in front of camera and close enough
    void CheckInteractable()
    {
        Vector3 toObject = objTransform.position - cameraTrans.position;
        float distance = toObject.magnitude;
        float facing = Vector3.Dot(cameraTrans.forward, toObject.normalized);

        // Simple distance + facing check
        if (distance < 3f && facing > 0.5f && !pickedup)
        {
            interactable = true;
            crosshair1.SetActive(false);
            crosshair2.SetActive(true);
        }
        else if (!pickedup)
        {
            interactable = false;
            crosshair1.SetActive(true);
            crosshair2.SetActive(false);
        }
    }

    void PickUpObject()
    {
        objTransform.parent = cameraTrans;
        objTransform.localPosition = new Vector3(0f, 0f, 1f); // Hold in front
        objRigidbody.useGravity = false;

        objRigidbody.linearVelocity = Vector3.zero;
        objRigidbody.angularVelocity = Vector3.zero;

        pickedup = true;
        pickupTimer = 0f;
        lastMousePosition = Input.mousePosition;
    }

    void DropObject()
    {
        objTransform.parent = null;
        objRigidbody.useGravity = true;

        objRigidbody.linearVelocity = Vector3.zero;
        objRigidbody.angularVelocity = Vector3.zero;

        pickedup = false;

        // Crosshair update
        CheckInteractable();
    }

    void ThrowObject()
    {
        objTransform.parent = null;
        objRigidbody.useGravity = true;

        objRigidbody.linearVelocity = Vector3.zero;
        objRigidbody.angularVelocity = Vector3.zero;

        // Apply strong throw
        objRigidbody.AddForce(cameraTrans.forward * throwAmount, ForceMode.VelocityChange);

        pickedup = false;

        // Crosshair update
        CheckInteractable();
    }
}