using System;
using System.Collections.Generic;
using System.Diagnostics;
using Environment.Json;
using UnityEngine;
using UnityEngine.Serialization;
using Debug = UnityEngine.Debug;

namespace Environment.Tasks
{
    [CreateAssetMenu(fileName = "SearchWorkersTask", menuName = "Tasks/Search Workers Task")]
    public class SearchWorkersTask : Task
    {
        [SerializeField] private SortWorkersTask dataSourceTask;
        
        [SerializeField] private string minEntranceString;
        [SerializeField] private string maxEntranceString;
        private DateTime MinEntranceDate => ParseTimestamp(minEntranceString);
        private DateTime MaxEntranceDate => ParseTimestamp(maxEntranceString);
        
        public override void Execute()
        {
            Worker[] workers = dataSourceTask.SortedWorkerArray;
            Stopwatch stopwatch = Stopwatch.StartNew();
            List<Worker> searchedWorkers = GetWorkersInRange(workers, MinEntranceDate, MaxEntranceDate);
            stopwatch.Stop();
            foreach (var worker in searchedWorkers)
            {
                Debug.Log($"Found worker name: {worker.Name} | ID: {worker.EmployeeId} | LastEntranceDate: {worker.LastEntranceInEngineRoom}");
            }
            
            Debug.Log(stopwatch.ElapsedTicks + "elapsedTicks");
        }
         
        private DateTime ParseTimestamp(string timestampStr)
        {
            if (DateTime.TryParse(timestampStr, out DateTime result))
            {
                return result;
            }

            return DateTime.MinValue;
        }
        
        private int BinarySearch(Worker[] workers, DateTime target)
        {
            int low = 0, high = workers.Length - 1;
            
            while (low <= high) 
            {
                int mid = low + (high - low) / 2;
                Debug.Log(mid);
                //check if x is present at mid
                if (ParseTimestamp(workers[mid].LastEntranceInEngineRoom) == target)
                {
                    return mid;
                }
                
                //if x greater, ignore left half
                if (ParseTimestamp(workers[mid].LastEntranceInEngineRoom) < target)
                {
                    low = mid + 1;    
                }
                
                //if x is smaller, ignore right half
                else
                {
                    high = mid - 1;
                }
            }

            return -1;
        }

        private List<Worker> GetWorkersInRange(Worker[] workers, DateTime minTarget, DateTime maxTarget)
        {
            List<Worker> searchedWorkerArray = new List<Worker>();
            int low = 0;
            int high = workers.Length - 1;
            int startIndex = -1; //return -1 when error
            //find the minTarget first

            while (low <= high) 
            {
                int mid = low + (high - low) / 2;

                DateTime workerDate = ParseTimestamp(workers[mid].LastEntranceInEngineRoom); 
                
                //check if x is present at mid
                if (workerDate >= minTarget)
                {
                    startIndex = mid;
                    high = mid - 1;
                }
                
                //if x greater, ignore left half
                if (workerDate < minTarget)
                {
                    low = mid + 1;    
                }
            }

            if (startIndex == -1)
            {
                Debug.LogWarning("Error with searching minEntranceDate");
            }

            for (int i = startIndex; i < workers.Length; i++)
            {
                DateTime workerDate = ParseTimestamp(workers[i].LastEntranceInEngineRoom);

                if (workerDate > maxTarget)
                {
                    break;
                }

                searchedWorkerArray.Add(workers[i]);
            }

            return searchedWorkerArray;
        }
    }
}
