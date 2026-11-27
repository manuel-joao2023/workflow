using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WorkflowServiceApi.Databases {
    public abstract class ModalBase {
        [Key]
        public virtual Guid Id { get; set; }
        public bool Active { get; set; }
        public DateTime DateCreated { get; set; }
        public DateTime LastUpdate { get; set; }
        [NotMapped]
        internal WorkFlowDatabaseContext Context = null;
        [NotMapped]
        protected WorkFlowDatabaseContext Database {
            get {
                return Context;
            }
        }

        internal virtual void OnAfterInsertTrigger() { }
        internal virtual void OnBeforeInsertTrigger() { }
        internal virtual void OnAfterUpdateTrigger() { }
        internal virtual void OnBeforeUpdateTrigger() { }
        internal virtual void OnAfterTrigger() { }
        internal virtual void OnBeforeTrigger() { }
    }
}
