using DotNetBase.DTOs;
using DotNetBase.Entities;
using DotNetBase.Helpers;
using DotNetBase.Repositories;

namespace DotNetBase.Services;

public class DeviceService : IDeviceService
{
    private readonly IDeviceRepository _repository;

    public DeviceService(IDeviceRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<DeviceDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var devices = await _repository.GetAllAsync(cancellationToken);
        return devices.Select(d => new DeviceDto
        {
            Id = d.Id,
            Name = d.Name,
            IpAddress = d.IpAddress,
            Status = d.Status,
            CreatedAt = d.CreatedAt
        });
    }

    public async Task<DeviceDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var device = await _repository.GetByIdAsync(id, cancellationToken);
        if (device is null)
        {
            throw new ApiException("Device not found", 404);
        }


        return new DeviceDto
        {
            Id = device.Id,
            Name = device.Name,
            IpAddress = device.IpAddress,
            Status = device.Status,
            CreatedAt = device.CreatedAt
        };
    }

    public async Task<DeviceDto> CreateAsync(DeviceCreateUpdateDto dto, CancellationToken cancellationToken = default)
    {
        var device = new Device
        {
            Id = Guid.NewGuid(),
            Name = dto.Name,
            IpAddress = dto.IpAddress,
            Status = dto.Status,
            CreatedAt = DateTime.UtcNow
        };

        await _repository.AddAsync(device, cancellationToken);
        await _repository.SaveChangesAsync(cancellationToken);

        return new DeviceDto
        {
            Id = device.Id,
            Name = device.Name,
            IpAddress = device.IpAddress,
            Status = device.Status,
            CreatedAt = device.CreatedAt
        };
    }

    public async Task<DeviceDto> UpdateAsync(Guid id, DeviceCreateUpdateDto dto, CancellationToken cancellationToken = default)
    {
        var existing = await _repository.GetByIdAsync(id, cancellationToken);
        if (existing is null)
        {
            throw new ApiException("Device not found", 404);
        }

        existing.Name = dto.Name;
        existing.IpAddress = dto.IpAddress;
        existing.Status = dto.Status;

        await _repository.UpdateAsync(existing, cancellationToken);
        await _repository.SaveChangesAsync(cancellationToken);


        return new DeviceDto
        {
            Id = existing.Id,
            Name = existing.Name,
            IpAddress = existing.IpAddress,
            Status = existing.Status,
            CreatedAt = existing.CreatedAt
        };
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var existing = await _repository.GetByIdAsync(id, cancellationToken);
        if (existing is null)
        {
            throw new ApiException("Device not found", 404);
        }

        await _repository.DeleteAsync(existing, cancellationToken);
        await _repository.SaveChangesAsync(cancellationToken);
    }
}
