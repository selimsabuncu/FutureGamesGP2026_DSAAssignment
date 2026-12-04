using System;
using Environment.Json;
using UnityEngine;

namespace Environment.Tasks
{
    [CreateAssetMenu(fileName = "InsertWorkersTask", menuName = "Tasks/Insert Workers Task")]
    public class InsertWorkersTask : Task
    {
        [NonSerialized]
        private Worker[] workerArray;

        public Worker[] WorkerArray
        {
            get
            {
                return workerArray;
            }
        }

        public void PopulateArray(Worker[] incomingWorkers)
        {
            if (incomingWorkers == null)
            {
                Debug.LogError("Incoming workers array is null.");
                return;
            }

            workerArray = new Worker[incomingWorkers.Length];

            for (int i = 0; i < incomingWorkers.Length; i++)
            {
                workerArray[i] = incomingWorkers[i];
                /*Debug.Log($"Inserted worker [{i}] -> " +
                          $"Name: {workerArray[i].Name}, " +
                          $"ID: {workerArray[i].EmployeeId}, " +
                          $"Clearance: {workerArray[i].HasEngineRoomClearance}, "+
                          $"Last Entrance: {workerArray[i].LastEntranceInEngineRoom}, " +
                          $"Last Exit: {workerArray[i].LastExitFromEngineRoom}");
                          */
            }

            Debug.Log($"Successfully populated array with {workerArray.Length} workers.");
        }

        public override void Execute()
        {
            if (workerArray == null || workerArray.Length == 0)
            {
                Debug.LogWarning("Worker array is empty or unpopulated.");
            }
            else
            {
                Debug.Log($"Currently holding {workerArray.Length} workers.");
            }
        }
    }
}