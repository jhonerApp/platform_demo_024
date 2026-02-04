using Microsoft.EntityFrameworkCore;
using PlatformDemo.Core.Interface;
using PlatformDemo.Core.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PlatformDemo.Core.Service
{
    /// <summary>
    /// Service class for managing service plan operations.
    /// Provides business logic for retrieving and processing service plan data from the database.
    /// </summary>
    public class PlanService : IPlanService
    {
        private readonly PlatformDbContext _context;

        /// <summary>Initializes a new instance of the PlanService with the database context.</summary>
        /// <param name="context">The Entity Framework database context.</param>
        public PlanService(PlatformDbContext context) => _context = context;

        /// <summary>
        /// Asynchronously retrieves all service plans with their associated timesheets.
        /// </summary>
        /// <returns>A list of ServicePlan objects including all related timesheets.</returns>
        /// <exception cref="ApplicationException">Thrown when a database error occurs during retrieval.</exception>
        public async Task<List<ServicePlan>> GetPlanSummariesAsync()
        {
            try
            {
                // Include related timesheets for each plan and use AsNoTracking for read-only performance optimization
                return await _context.ServicePlans
                      .Include(p => p.Timesheets)
                      .AsNoTracking()
                      .ToListAsync();
            }
            catch (Exception ex)
            {
                // Wrap database exceptions in an ApplicationException for consistent error handling
                throw new ApplicationException("Database error while retrieving service plans.", ex);
            }
        }
    }
}
