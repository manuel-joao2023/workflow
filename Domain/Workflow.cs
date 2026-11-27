using System.ComponentModel.DataAnnotations.Schema;
using WorkflowServiceApi.Databases;
using WorkflowServiceApi.Domain.Enum;

namespace WorkflowServiceApi.Domain;
public class Workflow : ModalBase {
    [ForeignKey(nameof(WorkflowType))]
    public Guid WorkflowTypeId { get; set; }
    public DateTime? ExpirationDate { get; set; }
    public WorkflowStatusEnum? Status { get; set; }
}

