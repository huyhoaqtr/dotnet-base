using DotNetBase.DTOs;

namespace DotNetBase.Services;

public interface IDeviceService
{
    Task<IEnumerable<DeviceDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<DeviceDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<DeviceDto> CreateAsync(DeviceCreateUpdateDto dto, CancellationToken cancellationToken = default);
    Task<DeviceDto> UpdateAsync(Guid id, DeviceCreateUpdateDto dto, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
