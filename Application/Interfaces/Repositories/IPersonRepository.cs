using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces.Repositories
{
    public interface IPersonRepository
    {
        Task<Person?> GetByIdAsync(int id);
        Task<Person?> GetByIdToRestoreAsync(int id);
        Task AddAsync(Person Person);
    }
}
