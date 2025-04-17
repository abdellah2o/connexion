using UnityEngine;

public class CameraScript : MonoBehaviour
{

    private GameObject player;
    private Vector3 velocity;

    public Vector3 posOffset;
    public float timeOffset;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
    }

    void Update()
    {
        transform.position = Vector3.SmoothDamp(transform.position, player.transform.position + posOffset, ref velocity, timeOffset);
    }
}
