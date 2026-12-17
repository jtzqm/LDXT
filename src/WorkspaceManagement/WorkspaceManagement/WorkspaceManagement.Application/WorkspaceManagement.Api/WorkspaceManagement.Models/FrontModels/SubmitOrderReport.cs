

using WorkspaceManagement.Models.Entities.Application;

namespace WorkspaceManagement.Models.FrontModels
{
    public class SubmitOrderReport
    {
        public Guid? Id { get; set; }
        public Guid OrderId { get; set; }
        public Guid UserId { get; set; }
        public string? CompleteWork { get; set; }

        public string? Remarks { get; set; }
        public   List<Guid> SubmitUserIds { get; set; }
        public List<FilesEntity>? Attachments { get; set; }
        public DateTime? StartTime { get; set; }
        public DateTime? EndTime { get; set; }

        public string GameScore { get; set; }

    }
}
