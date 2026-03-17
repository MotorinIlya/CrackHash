using Schema = Ru.Nsu.Ccfit.Schema.Crack.Hash.Response.CrackHashWorkerResponse;
namespace Worker.Model.Interfaces.Managers;

public interface IRequestManager
{
    HttpRequestMessage BuildPatchRequest(Schema schema);
    HttpRequestMessage BuildRegisterRequest(string url);
}