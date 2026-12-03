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
        Task<Person?> GetByNationalCodeAsync(string nationalCode);
        Task<bool> IsNationalCodeExist(string nationalCode);
        Task AddAsync(Person Person);
    }
}
