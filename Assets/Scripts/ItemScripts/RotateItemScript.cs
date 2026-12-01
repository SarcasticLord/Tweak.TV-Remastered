using UnityEngine;

public class RotateItemScript : MonoBehaviour
{

    [SerializeField] private Vector3 rotationAxis = new Vector3(30f,20f,0f);
    [SerializeField] private float rotSpeed = 5f;
    private PickupAndThrow playerPickupAndThrow;

    void Awake()
    {
        playerPickupAndThrow = GameObject.FindGameObjectWithTag("Player").GetComponent<PickupAndThrow>();
    }
    void FixedUpdate()
    {
        if(!playerPickupAndThrow.getPickupInHandStatus())
        {
            transform.Rotate(rotationAxis * rotSpeed * Time.deltaTime);
        }
    }
}
