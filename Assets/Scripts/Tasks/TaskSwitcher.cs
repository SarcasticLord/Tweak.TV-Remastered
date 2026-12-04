using UnityEngine;

public class TaskSwitcher : MonoBehaviour
{
    public TaskTemplate taskToRemove;
    public TaskTemplate taskToActivate;


    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if(taskToRemove != null)
            {
                TaskMasterScript.instance.EndTask(taskToRemove.TaskID);

            }

            if(taskToActivate != null)
            {
                TaskMasterScript.instance.ActivateTask(taskToActivate);
            }
            
            Destroy(this);            
        }
        
        
    }
}
