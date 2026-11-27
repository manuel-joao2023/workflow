using System.ComponentModel.DataAnnotations.Schema;
using WorkflowServiceApi.Databases;

namespace WorkflowServiceApi.Domain {
    public class WorkflowSequence: ModalBase {
        [ForeignKey(nameof(WorkflowTypeStep))]
        public Guid IdWorkflowTypeStepCurrent { get; set; }
        [ForeignKey(nameof(WorkflowTypeStep))]
        public Guid? IdWorkflowTypeStepNext { get; set; }
        [ForeignKey(nameof(WorkflowType))]
        public Guid WorkflowTypeId { get; set; }
        public int Order { get; set; }
    }
}
