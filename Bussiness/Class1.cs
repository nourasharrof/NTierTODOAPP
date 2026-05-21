
using DataAccess.Models;
using DataAccess;

public interface ITaskService
{
    IEnumerable<TaskItem> GetAllTasks();
    TaskItem? GetTaskById(int id);
    void AddTask(string title);
    void CompleteTask(int id);
    void UpdateTask(TaskItem task);
    void DeleteTask(int id);
}


public class TaskService : ITaskService
{

    private readonly ITaskRepositry _taskRepository;

    public TaskService(ITaskRepositry taskRepository)
    {
        _taskRepository = taskRepository;
    }

    // جلب جميع المهام
    public IEnumerable<TaskItem> GetAllTasks()
    {
        return _taskRepository.GetAll();
    }

    // جلب مهمة واحدة
    public TaskItem? GetTaskById(int id)
    {
        return _taskRepository.GetById(id);
    }

    // إضافة مهمة
    public void AddTask(string title)
    {
        if (!string.IsNullOrWhiteSpace(title))
        {
            var task = new TaskItem
            {
                Title = title,
                IsCompleted = false
            };
            _taskRepository.AddTask(task);
        }
    }

    // إتمام مهمة
    public void CompleteTask(int id)
    {
        var task = _taskRepository.GetById(id);
        if (task != null)
        {
            task.IsCompleted = true;
            _taskRepository.Update(task);
        }
    }

    // تعديل مهمة
    public void UpdateTask(TaskItem task)
    {
        _taskRepository.Update(task);
    }

    // ==============================
    // حذف مهمة (Delete Task Feature)
    // ==============================
    public void DeleteTask(int id)
    {
        _taskRepository.Delete(id);
    }
}