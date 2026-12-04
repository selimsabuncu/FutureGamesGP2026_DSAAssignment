using System;
using System.Collections.Generic;
using System.Diagnostics;
using Environment.Json;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace Environment.Tasks
{
    [CreateAssetMenu(fileName = "TreeWorkerSearchTask", menuName = "Tasks/Tree Worker Search Task")]
    public class TreeWorkerSearchTask : Task
    {
        private class WorkerTreeNode
        {
            public DateTime EntranceTime;
            public List<Worker> Workers;
            public WorkerTreeNode Left;
            public WorkerTreeNode Right;

            public WorkerTreeNode(DateTime entranceTime, Worker worker)
            {
                EntranceTime = entranceTime;
                Workers = new List<Worker> { worker };
            }
        }

        [Header("Data Source")]
        [SerializeField] private InsertWorkersTask dataSourceTask;

        [Header("Search Range")]
        [SerializeField] private string minEntranceString;
        [SerializeField] private string maxEntranceString;

        private WorkerTreeNode _root;

        private DateTime MinEntranceDate => ParseTimestamp(minEntranceString);
        private DateTime MaxEntranceDate => ParseTimestamp(maxEntranceString);

        public override void Execute()
        {
            if (dataSourceTask == null || dataSourceTask.WorkerArray == null || dataSourceTask.WorkerArray.Length == 0)
            {
                Debug.LogError("Data source task is missing or WorkerArray is empty.");
                return;
            }
            
            BuildTree(dataSourceTask.WorkerArray);
            
            DateTime minTarget = MinEntranceDate;
            DateTime maxTarget = MaxEntranceDate;
            List<Worker> searchedWorkers = new List<Worker>();

            Stopwatch stopwatch = Stopwatch.StartNew();
            SearchRangeDFS(_root, minTarget, maxTarget, searchedWorkers);
            stopwatch.Stop();
            
            foreach (var worker in searchedWorkers)
            {
                Debug.Log($"Found worker: {worker.Name} | ID: {worker.EmployeeId} | LastEntranceDate: {worker.LastEntranceInEngineRoom}");
            }

            Debug.Log($"Found {searchedWorkers.Count} workers in {stopwatch.ElapsedTicks} elapsedTicks");
        }

        private void BuildTree(Worker[] workers)
        {
            _root = null;

            foreach (Worker worker in workers)
            {
                DateTime entranceTime = ParseTimestamp(worker.LastEntranceInEngineRoom);
                _root = InsertRecursive(_root, entranceTime, worker);
            }
        }

        private WorkerTreeNode InsertRecursive(WorkerTreeNode current, DateTime entranceTime, Worker worker)
        {
            if (current == null)
            {
                return new WorkerTreeNode(entranceTime, worker);
            }

            int comparison = entranceTime.CompareTo(current.EntranceTime);

            if (comparison < 0)
            {
                current.Left = InsertRecursive(current.Left, entranceTime, worker);
            }
            else if (comparison > 0)
            {
                current.Right = InsertRecursive(current.Right, entranceTime, worker);
            }
            else
            {
                current.Workers.Add(worker);
            }

            return current;
        }

        private void SearchRangeDFS(WorkerTreeNode node, DateTime minTarget, DateTime maxTarget, List<Worker> results)
        {
            if (node == null)
            {
                return;
            }

            if (node.EntranceTime > minTarget)
            {
                SearchRangeDFS(node.Left, minTarget, maxTarget, results);
            }

            if (node.EntranceTime >= minTarget && node.EntranceTime <= maxTarget)
            {
                results.AddRange(node.Workers);
            }

            if (node.EntranceTime < maxTarget)
            {
                SearchRangeDFS(node.Right, minTarget, maxTarget, results);
            }
        }

        private DateTime ParseTimestamp(string timestampStr)
        {
            if (DateTime.TryParse(timestampStr, out DateTime result))
            {
                return result;
            }

            return DateTime.MinValue;
        }
    }
}