using UnityEngine;

public class PillBottle : PickupAndThrow
{

    [SerializeField] private Vector3 rotationAxis = new Vector3(30f,20f,0f);
    [SerializeField] private float rotSpeed = 5f;
    void FixedUpdate()
    {
        if(!pickupInHand)
        {
            transform.Rotate(rotationAxis * rotSpeed * Time.deltaTime);
        }
    }
}
