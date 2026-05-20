using MessagingService.Application.Abstract_Services;
using MessagingService.Application.Services;
using MessagingService.Infrastructure.Kafka;
using MessagingService.Infrastructure.Repository;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace MessagingService.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<IConversationRepository, ConversationRepository>();
            services.AddScoped<IConversationService, ConversationService>();
            services.AddScoped<IMessageRepository, MessageRepository>();
            services.AddScoped<IMessageService, MessageService>();

            services.Configure<KafkaSettings>(configuration.GetSection("Kafka"));
            services.AddSingleton<IMessageEventPublisher, KafkaMessageEventPublisher>();

            return services;
        }
    }
}
