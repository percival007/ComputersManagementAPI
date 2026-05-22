using ComputersManagementAPI.DTOs;

namespace ComputersManagementAPI.Services;

public interface IPCsService
{
    Task<IEnumerable<PCResponseDto>> GetAllAsync();
    Task<PCDetailsResponseDto?> GetDetailsByIdAsync(int id);
    Task<PCResponseDto> CreateAsync(CreatePCRequestDto request);
    Task<bool> UpdateAsync(int id, UpdatePCRequestDto request);
    Task<bool> DeleteAsync(int id);
    Task<bool> ExistsByNameAsync(string name, int? excludeId = null);
}