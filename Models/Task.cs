using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace WorkControl.Models
{
    public class Task
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; }

        public string Description { get; set; }

        public DateTime? Deadline { get; set; }

        public int ProjectId { get; set; }
        public Project Project { get; set; }

        public string AssigneeId { get; set; }
        public ApplicationUser Assignee { get; set; }

        public bool IsCompleted { get; set; } = false;
    }
}