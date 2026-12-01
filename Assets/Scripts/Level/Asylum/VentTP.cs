using UnityEngine;

public class VentTP : MonoBehaviour
{
    // private GameObject[] ventTPpoints;

    // void Start()
    // {
    //     ventTPpoints = GameObject.FindGameObjectsWithTag("VentPoint");
    // }

    public Transform ventDestination; //Set this to where the player will teleport to based on the prefab instance

    public void Teleport()
    {
        // if(ventTPpoints.Length == 0)
        //     return;

        // int randomPoint = Random.Range(0, ventTPpoints.Length); // 0 - total random point
        //Should not be random. 

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        CharacterController controller = player.GetComponent<CharacterController>(); // gets the controller, disables it, tps, then reenables it
        
        controller.enabled = false;
        player.transform.position = ventDestination.position;
        controller.enabled = true;
             
    }


}