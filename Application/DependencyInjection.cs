using Application.Features.Categories.CreateCategory;
using Application.Features.Products.CreateProcuct;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddScoped<CreateProductHandler >();
            services.AddScoped<CreateCategoryHandler >();
            return services;
        }
    }
}
