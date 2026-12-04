using System.Collections.Generic;
using UnityEngine;

namespace Environment.Tasks
{
    [CreateAssetMenu(fileName = "TaskQueue", menuName = "Tasks/Task Queue")]
    public class TaskQueue : Task
    {
        [SerializeField] private List<Task> initialTasks = new List<Task>();

        private CustomQueue<Task> _taskQueue = new CustomQueue<Task>();
        private bool _isInitialized = false;

        public void InitializeQueue()
        {
            _taskQueue.Clear();
            foreach (var task in initialTasks)
            {
                if (task != null)
                {
                    _taskQueue.Enqueue(task);
                }
            }
            _isInitialized = true;
        }

        public void EnqueueTask(Task task)
        {
            if (task != null)
            {
                _taskQueue.Enqueue(task);
            }
        }

        public override void Execute()
        {
            if (!_isInitialized)
            {
                InitializeQueue();
            }

            if (_taskQueue.Count > 0)
            {
                Task currentTask = _taskQueue.Dequeue();
                currentTask.Execute();
            }
            else
            {
                Debug.LogWarning("No tasks left in this queue.");
            }
        }
    }
}