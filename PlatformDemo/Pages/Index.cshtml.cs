using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PlatformDemo.Core;
using PlatformDemo.Core.Models;
using PlatformDemo.Core.Service;

namespace PlatformDemo.Pages
{
    public class IndexModel : PageModel
    {
        private readonly PlanService _planService;
        private readonly ILogger<IndexModel> _logger;

        public List<ServicePlan> PlanSummaries { get; set; } = new();

        public IndexModel(ILogger<IndexModel> logger, PlanService planService)
        {
            _logger = logger;
            _planService = planService;
        }

        public async Task OnGetAsync()
        {
            PlanSummaries = await _planService.GetPlanSummariesAsync();
        }
    }
}
