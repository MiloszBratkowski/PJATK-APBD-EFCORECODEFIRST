using PJATK_APBD_EFCORECODEFIRST.DTOs;

namespace PJATK_APBD_EFCORECODEFIRST.Services;

public interface IPCService
{
    Task<IEnumerable<PCRandomDto>> GetAllPCsAsync();
    Task<PCWithComponentsDto?> GetPCWithComponentsAsync(int id);
    Task<PCRandomDto> CreatePCAsync(PCCreateUpdateDto dto);
    Task<bool> UpdatePCAsync(int id, PCCreateUpdateDto dto);
    Task<bool> DeletePCAsync(int id);
}