using TaskManager.Models;

namespace TaskManager.Services;

public class ProjectService
{
    private readonly IStorageService _storage;
    private const string STORAGE_KEY = "task_manager_projects";

    public ProjectService(IStorageService storage)
    {
        _storage = storage;
    }

    public async Task<List<Project>> GetProjectsAsync()
    {
        var projects = await _storage.GetAsync<List<Project>>(STORAGE_KEY);
        return projects ?? new List<Project>();
    }

    public async Task<Project?> GetProjectByIdAsync(Guid id)
    {
        var projects = await GetProjectsAsync();
        return projects.FirstOrDefault(p => p.Id == id);
    }

    public async Task AddProjectAsync(Project project)
    {
        var projects = await GetProjectsAsync();
        projects.Add(project);
        await _storage.SetAsync(STORAGE_KEY, projects);
    }

    public async Task UpdateProjectAsync(Project project)
    {
        var projects = await GetProjectsAsync();
        var index = projects.FindIndex(p => p.Id == project.Id);
        if (index >= 0)
        {
            projects[index] = project;
            await _storage.SetAsync(STORAGE_KEY, projects);
        }
    }

    public async Task DeleteProjectAsync(Guid id)
    {
        var projects = await GetProjectsAsync();
        var project = projects.FirstOrDefault(p => p.Id == id);
        if (project != null)
        {
            projects.Remove(project);
            await _storage.SetAsync(STORAGE_KEY, projects);
        }
    }

    public async Task AddTaskAsync(Guid projectId, TaskItem task)
    {
        var projects = await GetProjectsAsync();
        var project = projects.FirstOrDefault(p => p.Id == projectId);
        if (project != null)
        {
            project.Tasks.Add(task);
            await _storage.SetAsync(STORAGE_KEY, projects);
        }
    }

    public async Task UpdateTaskAsync(Guid projectId, TaskItem task)
    {
        var projects = await GetProjectsAsync();
        var project = projects.FirstOrDefault(p => p.Id == projectId);
        if (project != null)
        {
            var index = project.Tasks.FindIndex(t => t.Id == task.Id);
            if (index >= 0)
            {
                project.Tasks[index] = task;
                await _storage.SetAsync(STORAGE_KEY, projects);
            }
        }
    }

    public async Task DeleteTaskAsync(Guid projectId, Guid taskId)
    {
        var projects = await GetProjectsAsync();
        var project = projects.FirstOrDefault(p => p.Id == projectId);
        if (project != null)
        {
            var task = project.Tasks.FirstOrDefault(t => t.Id == taskId);
            if (task != null)
            {
                project.Tasks.Remove(task);
                await _storage.SetAsync(STORAGE_KEY, projects);
            }
        }
    }

    public async Task ToggleTaskDoneAsync(Guid projectId, Guid taskId)
    {
        var projects = await GetProjectsAsync();
        var project = projects.FirstOrDefault(p => p.Id == projectId);
        if (project != null)
        {
            var task = project.Tasks.FirstOrDefault(t => t.Id == taskId);
            if (task != null)
            {
                task.Status = task.Status == TaskManager.Models.TaskStatus.Done 
                    ? TaskManager.Models.TaskStatus.Todo 
                    : TaskManager.Models.TaskStatus.Done;
                await _storage.SetAsync(STORAGE_KEY, projects);
            }
        }
    }
}
