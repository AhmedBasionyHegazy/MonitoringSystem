using System;
using System.Collections.Generic;
using System.Text;

namespace MonitoringSystem.Domain.Entities
{
    public class Server
    {
        public int ServerId { get; set; }

        public string Name { get; set; }

        public string IPAddress { get; set; }

        public string Status { get; set; }

        public DateTime CreatedAt { get; set; }

        public ICollection<Metric> Metrics { get; set; }
    }
}
