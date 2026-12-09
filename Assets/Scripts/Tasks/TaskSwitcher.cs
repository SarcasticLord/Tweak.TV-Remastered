using UnityEngine;

public class TaskSwitcher : MonoBehaviour
{
    public TaskTemplate taskToRemove;
    public TaskTemplate taskToActivate;
    public TaskTemplate[] removeMultiTasks;


    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {

            foreach (TaskTemplate task in removeMultiTasks)
            {
                if (task != null)
                {
                    TaskMasterScript.instance.EndTask(task.TaskID);
                }
            }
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
