using Microsoft.EntityFrameworkCore;
using WorkflowServiceApi.Domain;
using WorkflowServiceApi.Domain.Enum;

namespace WorkflowServiceApi.Databases;
public static class ModelBuilderSimulate {
    public static void Seed(this ModelBuilder modelBuilder) {
        modelBuilder.Entity<WorkflowType>().HasData(
            new WorkflowType { 
                Id = new Guid("0e1946c3-6b89-4e7e-a9de-22f921ed4074"),
                Active=true,
                DateCreated = DateTime.UtcNow,
                Description ="Siispa Workflow",
                LastUpdate=DateTime.UtcNow, 
                Name="Siispa" 
            }
        ); 
        modelBuilder.Entity<Workflow>().HasData(
            new Workflow { 
                Id = new Guid("df01eaed-2d2a-40d5-b8c7-ef7975ac10d4"),
                Active=true,
                DateCreated = DateTime.UtcNow,
                LastUpdate=DateTime.UtcNow, 
                WorkflowTypeId = Guid.Parse("0e1946c3-6b89-4e7e-a9de-22f921ed4074"),
                Status = WorkflowStatusEnum.EmCurso
            }
        ); 
        
        
        modelBuilder.Entity<WorkflowTypeStep>().HasData(
            new WorkflowTypeStep {
                Id = new Guid("4bbb1241-b65b-411c-ba65-52901ccee7da"), 
                Active=true, 
                DateCreated = DateTime.UtcNow,
                Description ="Registo",
                LastUpdate=DateTime.UtcNow, 
                WorkflowTypeId = Guid.Parse("0e1946c3-6b89-4e7e-a9de-22f921ed4074")
            },
            new WorkflowTypeStep { 
                Id = new Guid("eddd16cf-585f-452e-b1aa-3ed91be761a8"), 
                Active=true, 
                DateCreated = DateTime.UtcNow, 
                Description ="Digitalizacao", 
                LastUpdate=DateTime.UtcNow,
                WorkflowTypeId = Guid.Parse("0e1946c3-6b89-4e7e-a9de-22f921ed4074")
            },
            new WorkflowTypeStep { 
                Id = new Guid("123da0bd-a3a8-4302-9d7f-e78175ced464"),
                Active=true, 
                DateCreated = DateTime.UtcNow, 
                Description ="Penal", 
                LastUpdate=DateTime.UtcNow,
                WorkflowTypeId = Guid.Parse("0e1946c3-6b89-4e7e-a9de-22f921ed4074")
            },
            new WorkflowTypeStep {
                Id = new Guid("71adc218-4a04-4359-96fa-503a090cdc8f"),
                Active=true, 
                DateCreated = DateTime.UtcNow, 
                Description ="Prisional",
                LastUpdate=DateTime.UtcNow,
                WorkflowTypeId = Guid.Parse("0e1946c3-6b89-4e7e-a9de-22f921ed4074") 
            },
            new WorkflowTypeStep {
                Id = new Guid("a37a147f-8f9a-48c6-be47-e599fc2b8a22"),
                Active=true, 
                DateCreated = DateTime.UtcNow,
                Description ="Confirmacao Encarceramento",
                LastUpdate=DateTime.UtcNow,
                WorkflowTypeId = Guid.Parse("0e1946c3-6b89-4e7e-a9de-22f921ed4074")
            },
            new WorkflowTypeStep {
                Id = new Guid("937f1ac2-2fae-4455-a415-4b3ceb38173b"),
                Active=true, 
                DateCreated = DateTime.UtcNow,
                Description ="Arquivo",
                LastUpdate=DateTime.UtcNow,
                WorkflowTypeId = Guid.Parse("0e1946c3-6b89-4e7e-a9de-22f921ed4074")
            }
        );

         modelBuilder.Entity<WorkflowSequence>().HasData(
            new WorkflowSequence { 
                Id = new Guid("f80e8e4f-2f90-44ac-a877-5b349b61be9c"),
                Active=true, 
                DateCreated = DateTime.UtcNow, 
                LastUpdate=DateTime.UtcNow, 
                IdWorkflowTypeStepCurrent = Guid.Parse("4bbb1241-b65b-411c-ba65-52901ccee7da"),
                IdWorkflowTypeStepNext = Guid.Parse("eddd16cf-585f-452e-b1aa-3ed91be761a8"),
                Order = 1,
                WorkflowTypeId = Guid.Parse("0e1946c3-6b89-4e7e-a9de-22f921ed4074")
            },
            new WorkflowSequence {
                Id = new Guid("b72daff1-33f9-4ffc-af8e-2c9e7112cb38"), 
                Active=true, 
                DateCreated = DateTime.UtcNow, 
                LastUpdate=DateTime.UtcNow,
                IdWorkflowTypeStepCurrent = Guid.Parse("eddd16cf-585f-452e-b1aa-3ed91be761a8"),
                IdWorkflowTypeStepNext = Guid.Parse("123da0bd-a3a8-4302-9d7f-e78175ced464"),
                Order = 2,
                WorkflowTypeId = Guid.Parse("0e1946c3-6b89-4e7e-a9de-22f921ed4074")
            },
            new WorkflowSequence { 
                Id = new Guid("4ecd7662-9acb-41c0-8e62-2e890b449598"),
                Active=true,
                DateCreated = DateTime.UtcNow,
                LastUpdate=DateTime.UtcNow, 
                IdWorkflowTypeStepCurrent = Guid.Parse("123da0bd-a3a8-4302-9d7f-e78175ced464"),
                IdWorkflowTypeStepNext = Guid.Parse("71adc218-4a04-4359-96fa-503a090cdc8f"),
                Order = 3,
                WorkflowTypeId = Guid.Parse("0e1946c3-6b89-4e7e-a9de-22f921ed4074")
            },
            new WorkflowSequence { 
                Id = new Guid("758c2d68-f466-46bc-af35-ba300b6e9272"), 
                Active=true, 
                DateCreated = DateTime.UtcNow,
                LastUpdate=DateTime.UtcNow, 
                IdWorkflowTypeStepCurrent = Guid.Parse("71adc218-4a04-4359-96fa-503a090cdc8f"),
                IdWorkflowTypeStepNext = Guid.Parse("a37a147f-8f9a-48c6-be47-e599fc2b8a22"),
                Order = 4,
                WorkflowTypeId = Guid.Parse("0e1946c3-6b89-4e7e-a9de-22f921ed4074")
            },
            new WorkflowSequence { 
                Id = new Guid("19789811-6de1-4a71-b72d-ce7958710f93"),
                Active=true, 
                DateCreated = DateTime.UtcNow, 
                LastUpdate=DateTime.UtcNow,
                IdWorkflowTypeStepCurrent = Guid.Parse("a37a147f-8f9a-48c6-be47-e599fc2b8a22"),
                IdWorkflowTypeStepNext = Guid.Parse("937f1ac2-2fae-4455-a415-4b3ceb38173b"),
                Order = 5,
                WorkflowTypeId = Guid.Parse("0e1946c3-6b89-4e7e-a9de-22f921ed4074")
            }
        );


    }
}

