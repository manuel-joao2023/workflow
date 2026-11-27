using System.ComponentModel.DataAnnotations.Schema;
using WorkflowServiceApi.Databases;

namespace WorkflowServiceApi.Domain {
    public class WorkflowTypeStep: ModalBase {
        [ForeignKey(nameof(WorkflowType))]
        public Guid WorkflowTypeId { get; set; }
        public string? Description { get; set; }
        public virtual WorkflowType? WorkflowType { get; set; }
        
    }
}
