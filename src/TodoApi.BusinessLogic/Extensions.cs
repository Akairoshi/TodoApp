using TodoApi.BusinessLogic.Services.NoteService;
using TodoApi.BusinessLogic.Services.TaskService;
using Microsoft.Extensions.DependencyInjection;

namespace TodoApi.BusinessLogic
{
    public static class Extensions
    {
        public static IServiceCollection AddBusinessLogic(this IServiceCollection servicesCollection)
        {
            servicesCollection.AddScoped<INoteService, NoteService>();
            servicesCollection.AddScoped<ITaskService, TaskService>();
            return servicesCollection;
        }
    }
}
