using ElsaLessons.Dal;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LearnElsa.DalSqlite
{
    public class WorkLocationDal : IWorkLocationDal
    {
        private readonly LearnElsaDbContext _ctx;

        public WorkLocationDal(LearnElsaDbContext ctx)
        {
            _ctx = ctx;
        }

        public async Task<WorkLocationDto> GetAsync(int id)
        {
            var entity = await _ctx.WorkLocations.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
            return entity == null ? new WorkLocationDto() : ToDto(entity);
        }

        public async Task<List<WorkLocationDto>> FetchAsync(string organisationId)
        {
            if (!Guid.TryParse(organisationId, out var orgId)) return new List<WorkLocationDto>();

            var list = await _ctx.WorkLocations.AsNoTracking()
                .Where(x => x.OrganisationId == orgId)
                .ToListAsync();
            return list.Select(ToDto).ToList();
        }


        public async Task<List<WorkLocationDto>> FetchAsync()
        {
            

            var list = await _ctx.WorkLocations.AsNoTracking()
                  .ToListAsync();
            return list.Select(ToDto).ToList();
        }
        public async Task InsertAsync(WorkLocationDto data)
        {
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
            OrganisationId = x.OrganisationId,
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
            OrganisationId = x.OrganisationId,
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
            entity.OrganisationId = dto.OrganisationId;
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
