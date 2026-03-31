using Csla;
using ElsaLessons.Dal;
using System;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;

namespace LearnElsa.BusinessLibrary
{
    [CslaImplementProperties]
    [Serializable]
    public partial class WorkLocation : BusinessBase<WorkLocation>
    {
        // --- Identity ---
        public partial int Id { get; private set; }

        [Required]
        public partial Guid OrganisationId { get; set; }

        // --- Basic Info ---
        [Required]
        public partial string Name { get; set; }

        public partial string Address { get; set; }

        // --- Geofence Center ---
        public partial decimal Latitude { get; set; }

        public partial decimal Longitude { get; set; }

        // --- Geofence Boundary ---
        // Radius in metres — defines the circular geofence around the center point
        public partial double RadiusMetres { get; set; }

        // Optional: polygon boundary for irregular shapes (stored as GeoJSON string)
        public partial string? BoundaryGeoJson { get; set; }

        // --- Configuration ---
        public partial bool IsActive { get; set; }

        // Grace distance buffer in metres (e.g. 50m) before triggering exit event
        public partial double ExitBufferMetres { get; set; }

        // Timezone for this location (critical for payroll calculations)
        public partial string TimeZoneId { get; set; }

        // --- Audit ---
        public partial DateTimeOffset CreatedAt { get; private set; }

        public partial DateTimeOffset ModifiedAt { get; private set; }

        public partial byte[] LastChanged { get; private set; }

        protected override void AddBusinessRules()
        {
            base.AddBusinessRules();
            // Note: Required rules for Name and OrganisationId are handled by [Required] attribute with CslaImplementProperties
            BusinessRules.AddRule(new Csla.Rules.CommonRules.MinValue<double>(RadiusMetresProperty, 10.0)); // min 10m radius
            BusinessRules.AddRule(new ValidCoordinatesRule(LatitudeProperty, LongitudeProperty));
        }

        [Create]
        private void Create()
        {
            LoadProperty(IsActiveProperty, true);
            LoadProperty(RadiusMetresProperty, 100.0); // default 100m
            LoadProperty(ExitBufferMetresProperty, 50.0);
            LoadProperty(CreatedAtProperty, DateTimeOffset.UtcNow);
            BusinessRules.CheckRules();
        }

        [Fetch]
        private async Task FetchAsync(int id, [Inject] IWorkLocationDal dal)
        {
            var data = await dal.GetAsync(id);
            using (BypassPropertyChecks)
            {
                Id = data.Id;
                OrganisationId = data.OrganisationId;
                Name = data.Name;
                Address = data.Address;
                Latitude = data.Latitude;
                Longitude = data.Longitude;
                RadiusMetres = data.RadiusMetres;
                BoundaryGeoJson = data.BoundaryGeoJson;
                IsActive = data.IsActive;
                ExitBufferMetres = data.ExitBufferMetres;
                TimeZoneId = data.TimeZoneId;
                CreatedAt = data.CreatedAt;
                ModifiedAt = data.ModifiedAt;
                LastChanged = data.LastChanged;
            }
        }

        [InsertChild]
        private async Task InsertAsync([Inject] IWorkLocationDal dal)
        {
            using (BypassPropertyChecks)
            {
                var data = new WorkLocationDto
                {
                    OrganisationId = OrganisationId,
                    Name = Name,
                    Address = Address,
                    Latitude = Latitude,
                    Longitude = Longitude,
                    RadiusMetres = RadiusMetres,
                    BoundaryGeoJson = BoundaryGeoJson,
                    IsActive = IsActive,
                    ExitBufferMetres = ExitBufferMetres,
                    TimeZoneId = TimeZoneId,
                    CreatedAt = CreatedAt,
                    ModifiedAt = ModifiedAt
                };
                await dal.InsertAsync(data);
                Id = data.Id;
                LastChanged = data.LastChanged;
            }
        }

        [UpdateChild]
        private async Task UpdateAsync([Inject] IWorkLocationDal dal)
        {
            LoadProperty(ModifiedAtProperty, DateTimeOffset.UtcNow);
            using (BypassPropertyChecks)
            {
                var data = new WorkLocationDto
                {
                    Id = Id,
                    OrganisationId = OrganisationId,
                    Name = Name,
                    Address = Address,
                    Latitude = Latitude,
                    Longitude = Longitude,
                    RadiusMetres = RadiusMetres,
                    BoundaryGeoJson = BoundaryGeoJson,
                    IsActive = IsActive,
                    ExitBufferMetres = ExitBufferMetres,
                    TimeZoneId = TimeZoneId,
                    CreatedAt = CreatedAt,
                    ModifiedAt = ModifiedAt,
                    LastChanged = LastChanged
                };
                await dal.UpdateAsync(data);
                LastChanged = data.LastChanged;
            }
        }

        [FetchChild]
        private void FetchChild(WorkLocationDto data)
        {
            using (BypassPropertyChecks)
            {
                Id = data.Id;
                OrganisationId = data.OrganisationId;
                Name = data.Name;
                Address = data.Address;
                Latitude = data.Latitude;
                Longitude = data.Longitude;
                RadiusMetres = data.RadiusMetres;
                BoundaryGeoJson = data.BoundaryGeoJson;
                IsActive = data.IsActive;
                ExitBufferMetres = data.ExitBufferMetres;
                TimeZoneId = data.TimeZoneId;
                CreatedAt = data.CreatedAt;
                ModifiedAt = data.ModifiedAt;
                LastChanged = data.LastChanged;
            }
        }

        [DeleteSelfChild]
        private async Task DeleteAsync(int id, [Inject] IWorkLocationDal dal)
        {
            await dal.DeleteAsync(id);
        }
    }
}
