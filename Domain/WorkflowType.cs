using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using WorkflowServiceApi.Databases;

namespace WorkflowServiceApi.Domain;
public class WorkflowType : ModalBase {
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public override Guid Id { get; set; }
    public string? Name { get; set; }
    public string? Description { get; set; }
  
}

