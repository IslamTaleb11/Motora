using Shared.Enums;

namespace BusinessLayer.DTOs.Dashboard
{
    public class RecentActivityDTO
    {
        public ActivityType ActivityType { get; set; }
        public string Description { get; set; } = string.Empty;
        public string? ReferenceNumber { get; set; }
        public string? PerformedBy { get; set; }
        public DateTime CreatedAt { get; set; }
        public int? RelatedEntityId { get; set; }
        public ActivityEntityType? RelatedEntityType { get; set; }
    }
}
