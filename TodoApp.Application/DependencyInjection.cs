using Microsoft.Extensions.DependencyInjection;
using TodoApp.Application.Services;

namespace TodoApp.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<ITodoTaskService, TodoTaskService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IProjectService, ProjectService>();
        services.AddScoped<INotificationService, NotificationService>();
        services.AddScoped<IMessageService, MessageService>();
        services.AddScoped<IResourceService, ResourceService>();
        services.AddScoped<ISubscriptionService, SubscriptionService>();
        
        // AI Service - HttpClient được tạo trong constructor
        services.AddScoped<IAIService, AIService>();
        
        return services;
    }
}

