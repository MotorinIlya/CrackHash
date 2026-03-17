namespace Worker.Model.Interfaces.Managers;

public interface IRegisterManager
{
    Task RegisterAsync(string url);
}