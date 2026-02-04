using System;
using System.Collections.Generic;

namespace PlatformDemo.Core.Models
{
    /// <summary>
    /// Represents a service plan purchased by a client.
    /// A service plan can have multiple associated timesheets for tracking work performed.
    /// </summary>
    public class ServicePlan
    {
        /// <summary>Unique identifier for the service plan (Primary Key).</summary>
        public int Id { get; set; }

        /// <summary>Date when the service plan was purchased (in UTC).</summary>
        public DateTime PurchaseDate { get; set; }

        /// <summary>Collection of timesheets associated with this service plan. Can be empty if no work has been logged.</summary>
        public ICollection<Timesheet> Timesheets { get; set; } = new List<Timesheet>();
    }
}
