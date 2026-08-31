using MercadoMultiverso.Catalog.Application.Categories;
using MercadoMultiverso.Catalog.Application.Products;
using Microsoft.Extensions.DependencyInjection;

namespace MercadoMultiverso.Catalog.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<GetProductByIdHandler>();
        services.AddScoped<CreateProductHandler>();
        services.AddScoped<GetProductsHandler>();
        services.AddScoped<GetCategoriesHandler>();

        return services;
    }
}
