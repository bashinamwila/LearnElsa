using System;
using System.Collections.Generic;
using System.Text;

namespace LearnElsa.Workflows.Activities
{
    public record OrganisationSettingsUserTaskPayload(string taskName, string? uiSchema, string instanceId, List<ValidationError>? errors, Dictionary<string, object>? formData);
}
