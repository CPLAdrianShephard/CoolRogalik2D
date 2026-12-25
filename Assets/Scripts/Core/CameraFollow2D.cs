using UnityEngine;

public class CameraFollow2D : MonoBehaviour
{
    public Transform Target;
    public float SmoothSpeed = 8f;
    public float ZOffset = -10f;
    private void Awake()
    {
        if (Target == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                Target = player.transform;
            }
        }
    }
    private void LateUpdate()
    {
        if (Target == null)
        {
            return;
        }
        Vector3 desiredPosition = new Vector3(Target.position.x, Target.position.y, ZOffset);
        transform.position = Vector3.Lerp(transform.position, desiredPosition, SmoothSpeed * Time.deltaTime);
        transform.rotation = Quaternion.identity;
    }
}