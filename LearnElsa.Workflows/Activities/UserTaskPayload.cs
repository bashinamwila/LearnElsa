using System;
using System.Collections.Generic;
using System.Text;

namespace LearnElsa.Workflows.Activities
{
    public record UserTaskPayload(object decision,string instanceId);
    
}
