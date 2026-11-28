using UnityEngine;

public class CameraFollow : MonoBehaviour
{

    [SerializeField] private Transform target;
    [SerializeField] private float camSpeed = 8f;
    [SerializeField] private float cameraZ = -10f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        if (target == null) {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null) {
                target = player.transform;
            }
            transform.position = new Vector3(transform.position.x, transform.position.y, cameraZ);
        }
    }

    // change to late update so camera does not jitter around
    private void LateUpdate()
    {
        if (target == null) return;

        Vector3 desired = new Vector3(target.position.x, target.position.y, cameraZ);
        transform.position = Vector3.Lerp(transform.position, desired, camSpeed * Time.deltaTime);
    }
}
