using System.IO;
using Environment.Json;
using UnityEngine;

namespace Environment.Tasks
{
    [CreateAssetMenu(fileName = "ReadWorkerFileTask", menuName = "Tasks/Read Worker File Task")]
    public class ReadWorkerFileTask : Task
    {
        [SerializeField] private string fileName = "testEmployees";
        [SerializeField] private InsertWorkersTask targetInsertTask;

        public override void Execute()
        {
            string filePath = Path.Combine(Application.streamingAssetsPath, fileName);

            if (!File.Exists(filePath))
            {
                Debug.LogError($"File not found at: {filePath}");
                return;
            }

            string jsonContent = File.ReadAllText(filePath);
            Debug.Log($"Succesfully loaded file");

            WorkerListWrapper parsedData = JsonUtility.FromJson<WorkerListWrapper>(jsonContent);

            if (parsedData != null && parsedData.Employees != null)
            {
                if (targetInsertTask != null)
                {
                    targetInsertTask.PopulateArray(parsedData.Employees);
                }
                else
                {
                    Debug.LogError("InsertWorkersTask missing");
                }
            }
            else
            {
                Debug.LogError("parse failed.");
            }
        }
    }
}