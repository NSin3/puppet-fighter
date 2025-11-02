using UnityEngine;

public class ThirdPersonFollow : MonoBehaviour
{
    public Transform target;   // The player
    public Vector3 offset = new Vector3(0f, 2f, -4f);
    public float smoothSpeed = 5f;

    void LateUpdate()
    {
        Vector3 desiredPos = target.position + target.TransformDirection(offset);
        transform.position = Vector3.Lerp(transform.position, desiredPos, smoothSpeed * Time.deltaTime);
        transform.LookAt(target);
    }
}
