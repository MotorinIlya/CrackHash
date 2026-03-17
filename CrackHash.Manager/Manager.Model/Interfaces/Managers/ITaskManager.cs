namespace Manager.Model.Interfaces.Managers;

public interface ITaskManager
{
    Task<bool> TryTakeTaskAsync();

    Task DeleteAllFinishedTasks();
}