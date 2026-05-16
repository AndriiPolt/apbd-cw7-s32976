using CodeFirstAnnotations.DTOs;

namespace CodeFirstAnnotations.Services;

public interface IDbService
{
    Task<IEnumerable<GetPcDto>> GetPcsAsync();

    Task<IEnumerable<GetPcComponentsDto>> GetPcComponentsAsync(int id);

    Task<GetPcDto> CreatePcAsync(CreatePcDto dto);

    Task UpdatePcAsync(int id, UpdatePcDto dto);

    Task DeletePcAsync(int id);
}