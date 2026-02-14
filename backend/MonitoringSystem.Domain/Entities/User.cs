using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace MonitoringSystem.Domain.Entities
{
    public class User
    {
        public int UserId { get; set; }

        public string UserName { get; set; }

        public string Email { get; set; }

        public string PasswordHash { get; set; }

        public int RoleId { get; set; }

        public Role Role { get; set; }
    }

}
