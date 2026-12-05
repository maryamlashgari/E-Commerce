using Application.ReadModels.Products;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces.Queries
{
    public interface IPersonQueries
    {
        Task<List<GetAllPrsonsReadModel>> GetAllAsync();
    }
}
