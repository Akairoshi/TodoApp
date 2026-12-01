using TodoApi.BusinessLogic.Dto;
using TodoApi.DataAccess.Models;

namespace TodoApi.BusinessLogic.Mapping;

internal static class TaskMappings
{
    public static TaskDto ToDto(this TaskModel task) =>
        new(task.ItemId, task.Name, task.Description, task.Status, task.Created, task.Updated);
}
