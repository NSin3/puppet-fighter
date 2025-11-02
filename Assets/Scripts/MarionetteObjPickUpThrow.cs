using UnityEngine;

public class MarionetteObjPickUpThrow : MonoBehaviour
{
    [Header("References")]
    public Rigidbody objRigidbody;               // The object to pick up
    public MarionetteControl marionette;         // Reference to the MarionetteControl script

    [Header("Settings")]
    public float throwForce = 50f;               // Force applied when throwing
    public float dropTime = 10f;                 // Auto-drop timer

    private bool pickedUp = false;
    private float pickupTimer = 0f;

    // Optional offset so the object sits nicely in the hand
    public Vector3 handOffset = new Vector3(0f, 0f, 0.2f);

    void Update()
    {
        if (!pickedUp)
        {
            // Pick up with A key
            if (Input.GetKeyDown(KeyCode.A))
            {
                PickUpObject();
            }
        }
        else
        {
            pickupTimer += Time.deltaTime;

            // Auto-drop after timer
            if (pickupTimer >= dropTime)
            {
                DropObject();
            }

            // Throw with X key
            if (Input.GetKeyDown(KeyCode.X))
            {
                ThrowObject();
            }
        }
    }

    void PickUpObject()
    {
        if (marionette == null || marionette.modelRightArmJoint == null)
        {
            Debug.LogWarning("Marionette or right hand not assigned!");
            return;
        }

        // Parent object to right hand bone
        objRigidbody.transform.parent = marionette.modelRightArmJoint.transform; //
        objRigidbody.transform.localPosition = handOffset;
        objRigidbody.transform.localRotation = Quaternion.identity;

        objRigidbody.useGravity = false;
        objRigidbody.linearVelocity = Vector3.zero;
        objRigidbody.angularVelocity = Vector3.zero;

        pickedUp = true;
        pickupTimer = 0f;
    }

    void DropObject()
    {
        objRigidbody.transform.parent = null;
        objRigidbody.useGravity = true;

        objRigidbody.linearVelocity = Vector3.zero;
        objRigidbody.angularVelocity = Vector3.zero;

        pickedUp = false;
    }

    void ThrowObject()
    {
        objRigidbody.transform.parent = null;
        objRigidbody.useGravity = true;

        objRigidbody.linearVelocity = Vector3.zero;
        objRigidbody.angularVelocity = Vector3.zero;

        // Throw forward relative to hand's forward
        objRigidbody.AddForce(marionette.modelRightArmJoint.transform.forward * throwForce, ForceMode.VelocityChange); //

        pickedUp = false;
    }
}
