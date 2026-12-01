using System.Collections;
using System.IO.Compression;
using System.Threading.Tasks;
using Unity.VisualScripting;

//using Microsoft.Unity.VisualStudio.Editor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class PlayerItemInteract : MonoBehaviour
{
    public float maxDistance = 0.1f;
    public float interactDistance = 5f;
    public GameObject heldObject; //Should be empty in editor
    private PickupAndCarry heldObjectScript; //Should be empty in editor
    public GameObject playerCamera; //should be attached to camera
    public float pickupCooldown = 1f;
    
    
    //public ViewTracker viewTracker; //Should be empty in editor
    public float testRayScatter;
    LayerMask carry;
    LayerMask interactable;

    public string summaryStatsScene;
    public string level;
    [SerializeField] private TrainTicket trainTicket;
    [SerializeField] private GameObject ticketWarning;


    void OnProvideMarks(InputValue movementValue)
    {
        
       GrafittiChallenge.instance.CommandInputs = movementValue.Get<Vector2>();
    }
    
    //private IEnumerator PickupDelay()
    //{
    //    canPickup = false;
    //    yield return new WaitForSeconds(.5f);
    //    canPickup = true;
    //}

    void Start()
    {
        carry = LayerMask.GetMask("Carry");
        interactable = LayerMask.GetMask("Interactable");
    }
    private void Update()
    {
        
        if(pickupCooldown > 0)
            pickupCooldown -= Time.deltaTime;

    }


    void OnPickup(InputValue pickupValue)
    {
        RaycastHit hit = default;
        if(heldObject == null && pickupCooldown <= 0)
        {
            
            Vector3 rayDirection = playerCamera.transform.forward; //Direction you're facing
            
            bool hasHit = false;

            float x = testRayScatter;
            float y = testRayScatter;
            float z = testRayScatter;

            Vector3 baseOrigin = playerCamera.transform.position;
            Vector3 rayOrigin = new Vector3(baseOrigin.x + x, baseOrigin.y + y, baseOrigin.z + z);
            for (int i = 0; i < 10; i++)
            {
                if(i == 9) {x=0;y=0;z=0;}
                else if (i % 4 == 0) { x *= -1; }
                else if (i % 2 == 0) { y *= -1; }
                else { z *= -1; }

                
                rayOrigin = new Vector3(baseOrigin.x + x, baseOrigin.y + y, baseOrigin.z + z);
                Debug.DrawRay(rayOrigin, rayDirection * maxDistance, Color.red, 1000f);
                
                // Check if THIS specific raycast hit something
                
                if (Physics.Raycast(rayOrigin, rayDirection, out hit, maxDistance, carry) || 
                Physics.Raycast(rayOrigin, rayDirection, out hit, maxDistance, interactable))
                {
                    hasHit = true;
                    break; // Stop looping once the first valid hit is found 
                }
                
                
            }

            if (!hasHit)
            {
                return;
            }
            else if (hit.collider.gameObject.CompareTag("Object") || hit.collider.gameObject.CompareTag("KeyItem")) //If an object or key item
            {
                heldObject = hit.collider.gameObject; //Know who the held object is
                heldObjectScript = heldObject.GetComponent<PickupAndCarry>(); 
                //heldObjectScript.StartPickup(); //Have the item react as if its being held
            }
            else if (hit.collider.gameObject.CompareTag("GrafittiWall")) //Start grafitti challenge if appropriate
            {

                TaskEnder taskEnder = hit.collider.gameObject.GetComponent<TaskEnder>();
                GrafittiChallenge.instance.canBeStarted=taskEnder.canGrafitti;
                GrafittiChallenge.instance.grafittiResult=taskEnder.grafittiImage;
                GrafittiChallenge.instance.wallTaskEnder=taskEnder;

                GrafittiChallenge.instance.Activate();
            }

        }
    }    
    

    void OnThrow(InputValue throwValue)
    {
        if (heldObject != null)
        {
            heldObjectScript.Throw();
            pickupCooldown = 1.0f;
            heldObject = null;
        }
    }

    // Exit/Death Logic is here, move to other script some point in the future
    void OnTriggerEnter(Collider other)
    {
        switch (other.gameObject.tag)
        {
            case "Exit":

                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
                if(level == "Tutorial")
                {
                    Debug.Log("From PlayerItemInteract: Exitting level!");
                    GameController.instance.StopGame();
                    GameController.instance.viewCount = 10; // always get one subsciver to unlock the other level
                    SceneManager.LoadScene(summaryStatsScene);
                }

                else if(level == "asylum" || level == "Center")
                {
                    GameController.instance.StopGame();
                    SceneManager.LoadScene(summaryStatsScene);
                }

                else if(trainTicket != null && level == "subway") // the train ticket is required to leave :)))
                {
                    if ( trainTicket.hasTicket == true)
                    {
                        GameController.instance.StopGame();
                        SceneManager.LoadScene(summaryStatsScene);
                    }
                    else
                    {
                        ticketWarning.SetActive(true);
                    }
                }
                
                break;

            case "KillZone":
                Cursor.lockState = CursorLockMode.None;
                //if (GrafittiChallenge.instance.systemActive){GrafittiChallenge.instance.FailState();} //Fail them if they get hit in the minigame
                Cursor.visible = true;
                TaskMasterScript.instance.coffeeTaskLocation.Clear();
                TaskMasterScript.instance.pillTaskLocation.Clear();
                TaskMasterScript.instance.logTaskLocation.Clear();
                GameController.instance.StopGame();
                SceneManager.LoadScene("DeathScene");
                break;
            case "AttackZone":
                //GameObject.FindGameObjectWithTag("ViewTracker").GetComponent<ViewTracker>().baseOffset-=100;
                if(GrafittiChallenge.instance.systemActive){GrafittiChallenge.instance.FailState();} //Fail them if they get hit in the minigame
                break;
            default:
                break;
        }
    }

    void OnTriggerExit(Collider other)
    {
        ticketWarning.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    //void OnInteract(InputValue value)
    //{
    //    RaycastHit hit;

    //    Debug.Log("E");

    //    if(Physics.Raycast(playerCamera.transform.position, playerCamera.transform.forward, out hit, interactDistance))
    //    {
    //        VentTP vent = hit.collider.GetComponentInChildren<VentTP>();

    //        if(vent != null)
    //        {
    //            Debug.Log("VENT");
    //            vent.Teleport();
    //        }
    //    }
    //    else
    //    {
    //        Debug.Log("Nothing");
    //    }
    //}
        
}
