using System.Collections.Generic;
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WorkControl.Models
{
    [Table("Project")]
    public class Project
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public string LeaderId { get; set; }
        public ApplicationUser Leader { get; set; }

        public int ProjectTypeId { get; set; }
        public ProjectType ProjectType { get; set; } 

        public int StatusId { get; set; }
        public ProjectStatus Status { get; set; } 

        public ICollection<ProjectUser> Users { get; set; } = new List<ProjectUser>();
        public ICollection<Task> Tasks { get; set; } = new List<Task>();

        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
}