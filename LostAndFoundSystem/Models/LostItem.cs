using System;

namespace LostAndFoundSystem.Models
{
    public class LostItem
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty; // Lost or Found
        public DateTime DateReported { get; set; } = DateTime.Now;
        public string Location { get; set; } = string.Empty;
        public int ReportedById { get; set; }
        public string ReportedByUsername { get; set; } = string.Empty;
    }
}
