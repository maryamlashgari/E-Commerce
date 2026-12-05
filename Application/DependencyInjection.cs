using Application.Features.Categories.CreateCategory;
using Application.Features.Persons.CreatePerson;
using Application.Features.Persons.DeletePerson;
using Application.Features.Persons.GetAllPersons;
using Application.Features.Persons.GetPersonById;
using Application.Features.Persons.UpdatePerson;
using Application.Features.Products.CreateProcuct;
using Application.Features.Products.DeleteProduct;
using Application.Features.Products.GetAllProducts;
using Application.Features.Products.RestoreProduct;
using Application.Features.Products.UpdateProduct;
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
            services.AddScoped<UpdateProductHandler >();
            services.AddScoped<DeleteProductHandler >();
            services.AddScoped<RestoreProductHandler >();
            services.AddScoped<GetAllProductsHandler >();
            services.AddScoped<CreateCategoryHandler >();
            services.AddScoped<CreatePersonHandler >();
            services.AddScoped<UpdatePersonHandler >();
            services.AddScoped<GetAllPersonsHandler >();
            services.AddScoped<GetPersonByIdHandler >();
            services.AddScoped<DeletePersonHandler>();
            return services;
        }
    }
}
