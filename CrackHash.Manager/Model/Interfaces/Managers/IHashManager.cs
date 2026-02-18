using Model.Dto;

namespace Model.Interfaces.Managers;

public interface IHashManager
{
     Task<JobIdDto> CreateAndStartTaskAsync(HashDto dto);
     Task<StatusDto> GetStatus(string jobId);
}