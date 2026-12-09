using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ExitManager : MonoBehaviour
{
    public GameObject exitTrain;
    public Animator exitDoor;
    public GameObject exitWall;
    public GameObject exitFloor;
    public TextMeshPro exitTutorialText;


    private void OnEnable()
    {
        TaskMasterScript.AllTasksComplete += SpawnExit;
    }

    private void OnDisable()
    {
        TaskMasterScript.AllTasksComplete -= SpawnExit;

    }

    private void Awake()
    {
        if (exitTrain)
            exitTrain.SetActive(false);
        if (exitDoor)
            exitDoor.GetComponent<Animator>().enabled = false ;
        if (exitWall)
        {
            exitWall.SetActive(true);
        }
        if (exitFloor)
        {
            exitWall.SetActive(false);
        }
    }

    public void SpawnExit()
    {
        if (exitTrain)
            exitTrain.SetActive(true);
        if(exitDoor)
            exitDoor.GetComponent<Animator>().enabled = true;
        if (exitWall)
        {
            exitWall.SetActive(false);//Hide exit wall
            exitTutorialText.text = "Do Not disappoint us.\nNow go farm engagement";
        }
        if (exitFloor)
        {
            exitWall.SetActive(true);
        }
    }


}
