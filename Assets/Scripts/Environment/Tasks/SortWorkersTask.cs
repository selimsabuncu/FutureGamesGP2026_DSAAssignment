using System;
using System.Linq;
using Environment.Json;
using UnityEngine;

namespace Environment.Tasks
{
    [CreateAssetMenu(fileName = "SortWorkersTask", menuName = "Tasks/Sort Workers Task")]
    public class SortWorkersTask : Task
    {
        [SerializeField] private InsertWorkersTask dataSourceTask;
        [SerializeField] private bool isDescending;
        
        public Worker[] SortedWorkerArray { get; private set; }


        public override void Execute()
        {
            if (dataSourceTask == null)
            {
                Debug.LogError("Data source task reference is missing.");
                return;
            }

            Worker[] workers = dataSourceTask.WorkerArray;

            if (workers == null || workers.Length == 0)
            {
                Debug.LogWarning("Worker array is empty or unpopulated.");
                return;
            }
            
            QuickSort(workers, 0, workers.Length - 1);

            Debug.Log($"Successfully sorted {workers.Length} workers by LastEntranceInEngineRoom.");
            
            /*for (int i = 0; i < workers.Length; i++)
            {
                Debug.Log($"[Sorted Worker {i}]: " +
                          $"Name: {workers[i].Name} | " +
                          $"ID: {workers[i].EmployeeId} | " +
                          $"Entrance: {workers[i].LastEntranceInEngineRoom} | " +
                          $"Exit: {workers[i].LastExitFromEngineRoom}");
            }*/

            SortedWorkerArray = workers;
        }

        private void QuickSort(Worker[] array, int low, int high)
        {
            if (low < high)
            {
                int pivotIndex = Partition(array, low, high);

                QuickSort(array, low, pivotIndex - 1);
                QuickSort(array, pivotIndex + 1, high);
            }
        }

        private int Partition(Worker[] array, int low, int high)
        {
            Worker pivot = array[high];
            int i = low - 1;

            for (int j = low; j < high; j++)
            {
                if (isDescending)
                {
                    if (CompareWorkers(array[j], pivot) >= 0)
                    {
                        i++;
                        Swap(array, i, j);
                    }    
                }
                else
                {
                    if (CompareWorkers(array[j], pivot) <= 0)
                    {
                        i++;
                        Swap(array, i, j);
                    }
                }
            }

            Swap(array, i + 1, high);
            return i + 1;
        }

        private int CompareWorkers(Worker a, Worker b)
        {
            //by lastEntrance
            DateTime entranceA = ParseTimestamp(a.LastEntranceInEngineRoom);
            DateTime entranceB = ParseTimestamp(b.LastEntranceInEngineRoom);

            int primaryComparison = entranceA.CompareTo(entranceB);
            if (primaryComparison != 0)
            {
                return primaryComparison;
            }
            
            //by lastExit
            DateTime exitA = ParseTimestamp(a.LastExitFromEngineRoom);
            DateTime exitB = ParseTimestamp(b.LastExitFromEngineRoom);

            int secondaryComparison = exitA.CompareTo(exitB);
            if (secondaryComparison != 0)
            {
                return secondaryComparison;
            }
            
            //by ID
            return a.EmployeeId.CompareTo(b.EmployeeId);
        }

        private DateTime ParseTimestamp(string timestampStr)
        {
            if (DateTime.TryParse(timestampStr, out DateTime result))
            {
                return result;
            }

            return DateTime.MinValue;
        }

        private void Swap(Worker[] array, int i, int j)
        {
            Worker temp = array[i];
            array[i] = array[j];
            array[j] = temp;
        }
    }
}