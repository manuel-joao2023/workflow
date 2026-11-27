using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore;
using WorkflowServiceApi.Domain;

namespace WorkflowServiceApi.Databases {
    public class WorkFlowDatabaseContext : DbContext {
        public WorkFlowDatabaseContext(DbContextOptions<WorkFlowDatabaseContext> options) : base(options) {}
        //public WorkFlowDatabaseContext(DbContextOptions options) : base(options) { }
         
        protected override void OnModelCreating(ModelBuilder modelBuilder) {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Seed(); 
        }
        public DbSet<Workflow> Workflow { get; set; }
        public DbSet<WorkflowExecution> WorkflowExecution { get; set; }
        public DbSet<WorkflowHistory> WorkflowHistory { get; set; }
        public DbSet<WorkflowSequence> WorkflowSequence { get; set; }
        public DbSet<WorkflowType> WorkflowType { get; set; }
        public DbSet<WorkflowTypeStep> WorkflowTypeStep { get; set; }
        public bool IsTransaction {
            get {
                try {
                    return Database.CurrentTransaction != null;
                } catch (Exception) {
                    return false;
                }
            }
        }

        private void callTrigger(List<KeyValuePair<EntityState, ModalBase>> modelTemps) {
            foreach (var item in modelTemps) {
                if (item.Key == EntityState.Added) {
                    item.Value.OnAfterTrigger();
                    item.Value.OnAfterInsertTrigger();
                } else if(item.Key == EntityState.Modified) {
                    item.Value.OnAfterTrigger();
                    item.Value.OnAfterUpdateTrigger();
                }
            }
        }
        private List<KeyValuePair<EntityState, ModalBase>> save() {
            var temp = new List<KeyValuePair<EntityState, ModalBase>>();
            var entries = ChangeTracker
                   .Entries()
                   .Where(e => e.Entity is ModalBase && (
                           e.State == EntityState.Added
                           || e.State == EntityState.Modified)).ToList();

            for (int i = 0; i < entries.Count; i++) {
                var entityEntry = entries[i];
                ModalBase model = ((ModalBase)entityEntry.Entity);
                model.Context = this;
                model.LastUpdate = DateTime.UtcNow;

                if (entityEntry.State == EntityState.Added) {
                    model.DateCreated = DateTime.UtcNow;
                    model.Active = true;
                    temp.Add(new KeyValuePair<EntityState, ModalBase>(EntityState.Added, model));
                    model.OnBeforeTrigger();
                    model.OnBeforeInsertTrigger();
                } else if (entityEntry.State == EntityState.Modified) {
                    temp.Add(new KeyValuePair<EntityState, ModalBase>(EntityState.Modified, model));
                    model.OnBeforeTrigger();
                    model.OnBeforeUpdateTrigger();
                }
            }
            return temp;
        }
        public override int SaveChanges() {
            int rs = 0;
            try {
                var triggers = this.save();
                rs = base.SaveChanges();
                callTrigger(triggers);
            } catch (Exception ex) {
                throw ex;
            }
            return rs;
        }
       
        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) {
            Task<int> rs;
            try {
                var triggers = this.save();
                rs = base.SaveChangesAsync(cancellationToken);
                rs.Wait();
                callTrigger(triggers);
            } catch (Exception ex) {
                throw ex;
            }
            return rs;
        }
        
    }
}
