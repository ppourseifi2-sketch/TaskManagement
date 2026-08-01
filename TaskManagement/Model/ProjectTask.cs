using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;

namespace TaskManagement.Model
{
    [Table("Tasks")]
    public class ProjectTask
    {

       
        public int Id { get; set; }

        public string Title { get; set; }

        public string Description { get; set; }

        public string Status { get; set; }

        public int ProjectId { get; set; }

        public int? AssignedUserId { get; set; }
    }
}

