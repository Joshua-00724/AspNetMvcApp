using AspNetMvcApp.Data;
using AspNetMvcApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AspNetMvcApp.Controllers;

/// <summary>
/// Controller for managing tasks
/// </summary>
public class TasksController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<TasksController> _logger;

    /// <summary>
    /// Initializes a new instance of the TasksController
    /// </summary>
    /// <param name="context">The database context</param>
    /// <param name="logger">The logger service</param>
    public TasksController(ApplicationDbContext context, ILogger<TasksController> logger)
    {
        _context = context;
        _logger = logger;
    }

    /// <summary>
    /// GET: Tasks - Display all tasks
    /// </summary>
    /// <param name="status">Optional filter by status</param>
    /// <param name="priority">Optional filter by priority</param>
    /// <returns>View with list of tasks</returns>
    public async Task<IActionResult> Index(Models.TaskStatus? status = null, Priority? priority = null)
    {
        try
        {
            var query = _context.Tasks.Where(t => !t.IsDeleted).AsQueryable();

            if (status.HasValue)
            {
                query = query.Where(t => t.Status == status.Value);
            }

            if (priority.HasValue)
            {
                query = query.Where(t => t.Priority == priority.Value);
            }

            var tasks = await query.OrderByDescending(t => t.Priority)
                                   .ThenBy(t => t.DueDate)
                                   .ToListAsync();
            return View(tasks);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving tasks");
            return View("Error");
        }
    }

    /// <summary>
    /// GET: Tasks/Create - Display create task form
    /// </summary>
    /// <returns>Create view</returns>
    public IActionResult Create()
    {
        return View();
    }

    /// <summary>
    /// POST: Tasks/Create - Create new task
    /// </summary>
    /// <param name="task">The task model</param>
    /// <returns>Redirects to Index on success, returns Create view on error</returns>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Title,Description,Status,Priority,DueDate")] Models.Task task)
    {
        if (ModelState.IsValid)
        {
            try
            {
                task.CreatedDate = DateTime.Now;
                task.LastUpdatedDate = DateTime.Now;
                _context.Add(task);
                await _context.SaveChangesAsync();
                _logger.LogInformation($"Task '{task.Title}' created successfully");
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating task");
                ModelState.AddModelError("", "An error occurred while creating the task");
            }
        }
        return View(task);
    }

    /// <summary>
    /// GET: Tasks/Edit/5 - Display edit task form
    /// </summary>
    /// <param name="id">The task ID</param>
    /// <returns>Edit view with task data</returns>
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var task = await _context.Tasks.FindAsync(id);
        if (task == null || task.IsDeleted)
        {
            return NotFound();
        }
        return View(task);
    }

    /// <summary>
    /// POST: Tasks/Edit/5 - Update task
    /// </summary>
    /// <param name="id">The task ID</param>
    /// <param name="task">The updated task model</param>
    /// <returns>Redirects to Index on success</returns>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Description,Status,Priority,DueDate,CreatedDate,IsDeleted")] Models.Task task)
    {
        if (id != task.Id)
        {
            return NotFound();
        }

        var existingTask = await _context.Tasks.FindAsync(id);
        if (existingTask == null || existingTask.IsDeleted)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                existingTask.Title = task.Title;
                existingTask.Description = task.Description;
                existingTask.Status = task.Status;
                existingTask.Priority = task.Priority;
                existingTask.DueDate = task.DueDate;
                existingTask.LastUpdatedDate = DateTime.Now;

                _context.Update(existingTask);
                await _context.SaveChangesAsync();
                _logger.LogInformation($"Task '{existingTask.Title}' updated successfully");
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateConcurrencyException ex)
            {
                _logger.LogError(ex, "Concurrency error updating task");
                ModelState.AddModelError("", "The task has been modified by another user");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating task");
                ModelState.AddModelError("", "An error occurred while updating the task");
            }
        }
        return View(existingTask);
    }

    /// <summary>
    /// GET: Tasks/Delete/5 - Display delete confirmation
    /// </summary>
    /// <param name="id">The task ID</param>
    /// <returns>Delete confirmation view</returns>
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var task = await _context.Tasks
            .FirstOrDefaultAsync(m => m.Id == id && !m.IsDeleted);
        if (task == null)
        {
            return NotFound();
        }

        return View(task);
    }

    /// <summary>
    /// POST: Tasks/Delete/5 - Delete task (soft delete)
    /// </summary>
    /// <param name="id">The task ID</param>
    /// <returns>Redirects to Index on success</returns>
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var task = await _context.Tasks.FindAsync(id);
        if (task != null && !task.IsDeleted)
        {
            try
            {
                task.IsDeleted = true;
                task.LastUpdatedDate = DateTime.Now;
                _context.Update(task);
                await _context.SaveChangesAsync();
                _logger.LogInformation($"Task '{task.Title}' deleted successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting task");
                return View("Error");
            }
        }
        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// POST: Tasks/ChangeStatus/5 - Change task status (quick action)
    /// </summary>
    /// <param name="id">The task ID</param>
    /// <param name="status">The new status</param>
    /// <returns>Redirects to Index</returns>
    [HttpPost]
    public async Task<IActionResult> ChangeStatus(int id, Models.TaskStatus status)
    {
        var task = await _context.Tasks.FindAsync(id);
        if (task != null && !task.IsDeleted)
        {
            try
            {
                task.Status = status;
                task.LastUpdatedDate = DateTime.Now;
                _context.Update(task);
                await _context.SaveChangesAsync();
                _logger.LogInformation($"Task '{task.Title}' status changed to {status}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error changing task status");
            }
        }
        return RedirectToAction(nameof(Index));
    }
}
