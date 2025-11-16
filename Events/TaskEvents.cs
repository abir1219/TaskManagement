using System;

namespace TaskManagement.Events
{
    public static class TaskEvent
    {
        public delegate void TaskAddHandler(object sender, TaskItem taskItem);
        public delegate void TaskCompleteHandler(object sender, TaskItem taskItem);

        public static event TaskAddHandler OnTaskAdded;
        public static event TaskCompleteHandler OnTaskComplete;

        internal static void RaiseTaskAdded(object sender, TaskItem taskItem)
        {
            OnTaskAdded.Invoke(sender, taskItem);
        }

        internal static void RaiseTaskCompleted(object sender, TaskItem taskItem)
        {
            OnTaskComplete.Invoke(sender,taskItem);
        }
    }
}