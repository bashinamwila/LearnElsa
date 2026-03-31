using Csla.Core;
using Csla.Rules;
using System.Collections.Generic;

namespace LearnElsa.BusinessLibrary
{
    public class ValidCoordinatesRule : BusinessRule
    {
        public ValidCoordinatesRule(IPropertyInfo latitudeProperty, IPropertyInfo longitudeProperty)
            : base(latitudeProperty)
        {
            PrimaryProperty = latitudeProperty;
            if (InputProperties == null)
            {
                // In some CSLA versions InputProperties might be null, but usually it's initialized.
                // If it's read-only and pre-initialized, we just add to it.
            }
            InputProperties?.Add(latitudeProperty);
            InputProperties?.Add(longitudeProperty);
        }

        protected override void Execute(IRuleContext context)
        {
            var latitude = (decimal?)context.InputPropertyValues[PrimaryProperty!];
            var longitude = (decimal?)context.InputPropertyValues[InputProperties![1]];

            if (latitude.HasValue && (latitude.Value < -90 || latitude.Value > 90))
            {
                context.AddErrorResult("Latitude must be between -90 and 90 degrees.");
            }

            if (longitude.HasValue && (longitude.Value < -180 || longitude.Value > 180))
            {
                context.AddErrorResult("Longitude must be between -180 and 180 degrees.");
            }
        }
    }
}
