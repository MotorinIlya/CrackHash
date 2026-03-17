using Schema = Ru.Nsu.Ccfit.Schema.Crack.Hash.Request.CrackHashManagerRequest;
namespace Worker.Model.Interfaces.Managers;

public interface IJobManager
{
    Task<bool> WriteJob(Schema schema);
}