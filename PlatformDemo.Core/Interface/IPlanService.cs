using PlatformDemo.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlatformDemo.Core.Interface
{
    interface  IPlanService
    {
        Task<List<ServicePlan>> GetPlanSummariesAsync();
    }
}
