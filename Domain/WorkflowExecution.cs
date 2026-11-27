using System.ComponentModel.DataAnnotations.Schema;
using WorkflowServiceApi.Databases;
using WorkflowServiceApi.Domain.Enum;

namespace WorkflowServiceApi.Domain {
    public class WorkflowExecution: ModalBase {
        [ForeignKey(nameof(WorkflowTypeStepCurrent))]
        public Guid IdWorkflowTypeStepCurrent { get; set; }

        [ForeignKey(nameof(Workflow))]
        public Guid IdWorflow { get; set; }
        public int Order { get; set; }
        public string? ParametersCriator { get; set; }
        public string? ParametersExecution { get; set; }
        public string? UserId { get; set; }
        public string? Description { get; set; }
        public WorkflowStepEnum Status { get; set; }
        public DateTime? ExecutionDate { get; set; }
        public DateTime? ExpirationDate { get; set; }
        public bool IsLock { get; set; }
        public virtual WorkflowTypeStep? WorkflowTypeStepCurrent { get; set; }
        public virtual WorkflowTypeStep? WorkflowTypeStepNext { get; set; }
        internal override void OnAfterTrigger() {
            if(Status != WorkflowStepEnum.Retrocedido && ExecutionDate.HasValue) {
                var nextStep = Database.WorkflowSequence.FirstOrDefault(a => a.IdWorkflowTypeStepCurrent == IdWorkflowTypeStepCurrent && a.Order == Order);
                if( nextStep is not null && nextStep.IdWorkflowTypeStepNext.HasValue) {
                    Database.WorkflowExecution.Add(new() {
                        IdWorflow = IdWorflow,
                        IdWorkflowTypeStepCurrent = nextStep.IdWorkflowTypeStepNext.Value,
                        UserId = UserId,
                        Order = Order + 1,
                        ParametersCriator = ParametersExecution,
                        Status = WorkflowStepEnum.EmCurso,
                    });
                    //save in history
                    Database.WorkflowHistory.Add(new() {
                        IdWorflow = IdWorflow,
                        IdWorkflowTypeStepCurrent = IdWorkflowTypeStepCurrent,
                        IdWorkflowTypeStepNext = nextStep.IdWorkflowTypeStepNext.Value,
                        ParametersExecution = ParametersExecution,
                        ParametersCriator = ParametersExecution,
                        Description = Description,
                        ExecutionDate = ExecutionDate,
                        ExpirationDate = ExpirationDate,
                        Status = Status                        
                    });
                    Database.Remove(this);
                    Database.SaveChanges();
                }
            }
        }
    }
}
