using Application.Interfaces.Repositories;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Persistence.Repositories
{
    public class PersonRepository : IPersonRepository
    {
        private readonly ApplicationDbContext _context;

        public PersonRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task AddAsync(Person Person)
        {
            await _context.Persons.AddAsync(Person);
        }

        public async Task<Person?> GetByIdAsync(int id)
        {
            return await _context.Persons.FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<Person?> GetByIdToRestoreAsync(int id)
        {
            return await _context.Persons.IgnoreQueryFilters().FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<Person?> GetByNationalCodeAsync(string nationalCode)
        {
            return await _context.Persons.FirstOrDefaultAsync(p => p.NationalCode == nationalCode);
        }

        public async Task<bool> IsNationalCodeExist(string nationalCode)
        {
            return await _context.Persons.IgnoreQueryFilters().AnyAsync(p => p.NationalCode == nationalCode);
        }
    }
}
