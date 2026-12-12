using Microsoft.Extensions.DependencyInjection;
using SmallBusinessOrganizer.Data.Repositories;
using SmallBusinessOrganizer.Services.Products;

namespace SmallBusinessOrganizer.Services;

public static class ServiceCollectionExtensions
{
    /// <summary>Registers the repositories and the business services (Dependency Injection).</summary>
    public static IServiceCollection AddBusinessServices(this IServiceCollection services)
    {
        services.AddScoped(typeof(IRepository<>), typeof(EfRepository<>));
        services.AddScoped<IProductService, ProductService>();
        return services;
    }
}
