using Azure.Messaging.ServiceBus;
using BookWise.Application.Common.Interfaces;
using BookWise.Domain.Interfaces;
using BookWise.Infrastructure.Caching;
using BookWise.Infrastructure.Messaging;
using BookWise.Infrastructure.Persistence;
using BookWise.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;

namespace BookWise.Infrastructure.DependencyInjection;

public static class InfrastructureServiceExtensions
{
    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // ── Entity Framework / SQL Server ──────────────────────────────────
        services.AddDbContext<BookWiseDbContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection"),
                sql => sql.EnableRetryOnFailure()));

        // ── Repositories ───────────────────────────────────────────────────
        services.AddScoped<IBookRepository, BookRepository>();
        services.AddScoped<IMemberRepository, MemberRepository>();
        services.AddScoped<IBorrowingRepository, BorrowingRepository>();

        // ── Redis ──────────────────────────────────────────────────────────
        services.AddSingleton<IConnectionMultiplexer>(_ =>
            ConnectionMultiplexer.Connect(configuration.GetConnectionString("Redis")!));
        services.AddScoped<ICacheService, RedisCacheService>();

        // ── Azure Service Bus ──────────────────────────────────────────────
        services.AddSingleton(_ =>
            new ServiceBusClient(configuration.GetConnectionString("ServiceBus")));
        services.AddScoped<IEventPublisher, ServiceBusEventPublisher>();

        // ── Cover Image (Azure Blob) ───────────────────────────────────────
        // TODO: Register ICoverImageService with the Azure Blob container base URL
        // services.AddScoped<ICoverImageService, AzureBlobCoverImageService>();

        return services;
    }
}
