using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WorkflowServiceApi.Databases;
using WorkflowServiceApi.Domain;

namespace WorkflowServiceApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WorkflowExecutionsController : ControllerBase
    {
        private readonly WorkFlowDatabaseContext _context;

        public WorkflowExecutionsController(WorkFlowDatabaseContext context)
        {
            _context = context;
        }

        // GET: api/WorkflowExecutions
        [HttpGet]
        public async Task<ActionResult<IEnumerable<WorkflowExecution>>> GetWorkflowExecution()
        {
          if (_context.WorkflowExecution == null)
          {
              return NotFound();
          }
            return await _context.WorkflowExecution.ToListAsync();
        }

        // GET: api/WorkflowExecutions/5
        [HttpGet("{id}")]
        public async Task<ActionResult<WorkflowExecution>> GetWorkflowExecution(Guid id)
        {
          if (_context.WorkflowExecution == null)
          {
              return NotFound();
          }
            var workflowExecution = await _context.WorkflowExecution.FindAsync(id);

            if (workflowExecution == null)
            {
                return NotFound();
            }

            return workflowExecution;
        }

        // PUT: api/WorkflowExecutions/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutWorkflowExecution(Guid id, WorkflowExecution workflowExecution)
        {
            if (id != workflowExecution.Id)
            {
                return BadRequest();
            }

            _context.Entry(workflowExecution).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!WorkflowExecutionExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/WorkflowExecutions
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<WorkflowExecution>> PostWorkflowExecution(WorkflowExecution workflowExecution)
        {
          if (_context.WorkflowExecution == null)
          {
              return Problem("Entity set 'WorkFlowDatabaseContext.WorkflowExecution'  is null.");
          }
            _context.WorkflowExecution.Add(workflowExecution);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetWorkflowExecution", new { id = workflowExecution.Id }, workflowExecution);
        }

        // DELETE: api/WorkflowExecutions/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteWorkflowExecution(Guid id)
        {
            if (_context.WorkflowExecution == null)
            {
                return NotFound();
            }
            var workflowExecution = await _context.WorkflowExecution.FindAsync(id);
            if (workflowExecution == null)
            {
                return NotFound();
            }

            _context.WorkflowExecution.Remove(workflowExecution);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool WorkflowExecutionExists(Guid id)
        {
            return (_context.WorkflowExecution?.Any(e => e.Id == id)).GetValueOrDefault();
        }
    }
}
