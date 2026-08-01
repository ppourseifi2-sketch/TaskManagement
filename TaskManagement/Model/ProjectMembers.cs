using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskManagement.Model
{
   
    public class ProjectMember
    {
        public int Id { get; set; }
        public int ProjectId { get; set; }

        public int UserId { get; set; }

        public string Role { get; set; }
    }
}
