using CMCS.Prototype.Data;
using CMCS.Prototype.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CMCS.Prototype.Services
{
    public interface IApprovalWorkflow
    {
        Task<IEnumerable<string>> EvaluateFlagsAsync(Claim claim);
        Task AdvanceAsync(Claim claim, string actorRole);
    }

   
    
}

