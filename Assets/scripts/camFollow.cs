using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform player;
    public float offsetx;
    public float offsety;
    public float offsetz;
    private Vector3 offset;
    private Quaternion rotation;
    public float rotx;
    public float roty;
    public float rotz;

    void Start()
    {
        offset = transform.position;
        Debug.Log(offset);
    }

    void Update()
    {
        rotation = Quaternion.identity;

        float currentY = transform.position.y;
        transform.position = new Vector3(offsetx, currentY, offsetz) + player.position;

        transform.LookAt(player);
        transform.eulerAngles = new Vector3(rotx, roty, rotz);
    }
}