using System;
using UnityEngine.Serialization;

namespace Environment.Json
{
    [Serializable]
    public class Worker
    {
        public string Name;
        public int EmployeeId;
        public bool HasEngineRoomClearance;
        public string LastEntranceInEngineRoom;
        public string LastExitFromEngineRoom;
    }

    [Serializable]
    public class WorkerListWrapper
    {
        public Worker[] Employees;
    }
}