using System.ComponentModel.DataAnnotations.Schema;
using WorkflowServiceApi.Databases;
using WorkflowServiceApi.Domain.Enum;

namespace WorkflowServiceApi.Domain;
public class WorkflowHistory: ModalBase {
    [ForeignKey(nameof(WorkflowTypeStepCurrent))]
    public Guid IdWorkflowTypeStepCurrent { get; set; }
   
    [ForeignKey(nameof(WorkflowTypeStepNext))]
    public Guid IdWorkflowTypeStepNext { get; set; }
   
    [ForeignKey(nameof(Workflow))]
    public Guid IdWorflow { get; set; }
    public string? ParametersCriator { get; set; }
    public string? ParametersExecution { get; set; }
    public string? UserId { get; set; }
    public string? Description { get; set; }
    public WorkflowStepEnum Status { get; set; }
    public DateTime? ExecutionDate { get; set; }
    public DateTime? ExpirationDate { get; set; }
    public virtual WorkflowTypeStep? WorkflowTypeStepCurrent { get; set; }
    public virtual WorkflowTypeStep? WorkflowTypeStepNext { get; set; }
    

}

