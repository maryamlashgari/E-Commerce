using Application.ReadModels.Persons;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces.Queries
{
    public interface IPersonQueries
    {
        Task<List<GetAllPrsonsReadModel>> GetAllAsync();
        Task<GetPersonByIdReadModel?> GetByIdAsync(int id);
    }
}
