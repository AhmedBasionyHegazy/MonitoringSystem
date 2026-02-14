using System;
using System.Collections.Generic;
using System.Text;

namespace MonitoringSystem.Domain.Entities
{
    public class Role
    {
        public int RoleId { get; set; }

        public string Name { get; set; }

        public ICollection<User> Users { get; set; }
    }

}
