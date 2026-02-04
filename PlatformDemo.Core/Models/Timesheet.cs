using System;

namespace PlatformDemo.Core.Models
{
    /// <summary>
    /// Represents a timesheet entry for work performed under a service plan.
    /// Tracks start time, end time, and description of work completed.
    /// </summary>
    public class Timesheet
    {
        /// <summary>Unique identifier for the timesheet (Primary Key).</summary>
        public int Id { get; set; }

        /// <summary>Foreign key referencing the associated ServicePlan.</summary>
        public int ServicePlanId { get; set; }

        /// <summary>Date and time when the work started (in UTC).</summary>
        public DateTime StartTime { get; set; }

        /// <summary>Date and time when the work ended (in UTC).</summary>
        public DateTime EndTime { get; set; }

        /// <summary>Optional description of the work performed.</summary>
        public string? Description { get; set; }

        /// <summary>Navigation property to the associated ServicePlan.</summary>
        public ServicePlan? ServicePlan { get; set; }
    }
}
