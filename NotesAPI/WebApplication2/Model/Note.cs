using System;
using System.ComponentModel.DataAnnotations;

namespace NotesApi.Models
{
    public class Note
    {
        public int Id { get; set; }
        [Required] public string Title { get; set; }
        public string Content { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public string Priority { get; set; } = "Medium";
    }
}
