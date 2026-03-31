using ElsaLessons.Dal;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LearnElsa.BusinessLibrary;

namespace LearnElsa.DalSqlite
{
    public class WorkLocationDal : IWorkLocationDal
    {
        private readonly LearnElsaDbContext _ctx;
        private readonly ITenantResolver<TenantInfo> _tenantResolver;

        public WorkLocationDal(LearnElsaDbContext ctx, ITenantResolver<TenantInfo> tenantResolver)
        {
            _ctx = ctx;
            _tenantResolver = tenantResolver;
        }

        private async Task<string> GetTenantIdAsync()
        {
            var tenant = await _tenantResolver.GetTenantAsync();
            return tenant?.Id ?? string.Empty;
        }

        public async Task<WorkLocationDto> GetAsync(int id)
        {
            var entity = await _ctx.WorkLocations.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
            return entity == null ? new WorkLocationDto() : ToDto(entity);
        }

        public async Task<List<WorkLocationDto>> FetchAsync()
        {
            var list = await _ctx.WorkLocations.AsNoTracking().ToListAsync();
            return list.Select(ToDto).ToList();
        }

        public async Task InsertAsync(WorkLocationDto data)
        {
            data.TenantId = await GetTenantIdAsync();
            data.LastChanged = GenerateNewTimeStamp();
            var entity = ToEntity(data);
            _ctx.WorkLocations.Add(entity);
            await _ctx.SaveChangesAsync();
            data.Id = entity.Id;
        }

        public async Task UpdateAsync(WorkLocationDto data)
        {
            var entity = await _ctx.WorkLocations.FirstOrDefaultAsync(x => x.Id == data.Id);
            if (entity == null) return;

            UpdateEntityFromDto(entity, data);
            entity.LastChanged = GenerateNewTimeStamp();
            data.LastChanged = entity.LastChanged;

            await _ctx.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _ctx.WorkLocations.FirstOrDefaultAsync(x => x.Id == id);
            if (entity != null)
            {
                _ctx.WorkLocations.Remove(entity);
                await _ctx.SaveChangesAsync();
            }
        }

        private static WorkLocationDto ToDto(WorkLocationEntity x) => new()
        {
            Id = x.Id,
            TenantId = x.TenantId,
            Name = x.Name,
            Address = x.Address,
            Latitude = x.Latitude,
            Longitude = x.Longitude,
            RadiusMetres = x.RadiusMetres,
            BoundaryGeoJson = x.BoundaryGeoJson,
            IsActive = x.IsActive,
            ExitBufferMetres = x.ExitBufferMetres,
            TimeZoneId = x.TimeZoneId,
            CreatedAt = x.CreatedAt,
            ModifiedAt = x.ModifiedAt,
            LastChanged = x.LastChanged
        };

        private static WorkLocationEntity ToEntity(WorkLocationDto x) => new()
        {
            Id = x.Id,
            TenantId = x.TenantId,
            Name = x.Name,
            Address = x.Address,
            Latitude = x.Latitude,
            Longitude = x.Longitude,
            RadiusMetres = x.RadiusMetres,
            BoundaryGeoJson = x.BoundaryGeoJson,
            IsActive = x.IsActive,
            ExitBufferMetres = x.ExitBufferMetres,
            TimeZoneId = x.TimeZoneId,
            CreatedAt = x.CreatedAt,
            ModifiedAt = x.ModifiedAt,
            LastChanged = x.LastChanged
        };

        private static void UpdateEntityFromDto(WorkLocationEntity entity, WorkLocationDto dto)
        {
            entity.Name = dto.Name;
            entity.Address = dto.Address;
            entity.Latitude = dto.Latitude;
            entity.Longitude = dto.Longitude;
            entity.RadiusMetres = dto.RadiusMetres;
            entity.BoundaryGeoJson = dto.BoundaryGeoJson;
            entity.IsActive = dto.IsActive;
            entity.ExitBufferMetres = dto.ExitBufferMetres;
            entity.TimeZoneId = dto.TimeZoneId;
            entity.ModifiedAt = dto.ModifiedAt;
        }

        private byte[] GenerateNewTimeStamp() => Encoding.UTF8.GetBytes(Guid.NewGuid().ToString());
    }
}
