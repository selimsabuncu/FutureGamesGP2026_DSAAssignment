using Environment;
using Environment.Tasks;
using UnityEngine;

public class Computer : MonoBehaviour, IInteractable
{
    [SerializeField]
    private Task testTask = null;

    private void Start()
    {
        //reset the queue state at the start of the scene
        if (testTask is TaskQueue queueTask)
        {
            queueTask.InitializeQueue();
        }
    }

    public void OnInteract()
    {
        if (testTask != null)
        {
            testTask.Execute();
        }
        else
        {
            Debug.LogError("[Computer]: No Task assigned to testTask.");
        }
    }
}