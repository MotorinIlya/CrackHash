namespace Model.Interfaces.Managers;

public interface ITaskManager
{
    Task<bool> TakeTaskAsync();
}