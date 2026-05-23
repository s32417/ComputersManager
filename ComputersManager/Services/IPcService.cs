using ComputersManager.DTOs;

namespace ComputersManager.Services;

public interface IPcService
{
    Task<IEnumerable<PcResponseDto>> GetAllAsync();
    Task<PcDetailDto?> GetByIdWithComponentsAsync(int id);
    Task<PcResponseDto> CreateAsync(PcRequestDto dto);
    Task<PcResponseDto?> UpdateAsync(int id, PcRequestDto dto);
    Task<bool> DeleteAsync(int id);
}
