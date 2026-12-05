using Application.Interfaces.Queries;
using Application.ReadModels.Persons;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Persistence.Queries
{
    public class PersonQueries : IPersonQueries
    {
        private readonly ApplicationDbContext _context;

        public PersonQueries(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<GetAllPrsonsReadModel>> GetAllAsync()
        {
            return await _context.Persons.AsNoTracking().Select(p => new GetAllPrsonsReadModel
            {
                Id = p.Id,
                FirstName = p.FirstName,
                LastName = p.LastName,
                NationalCode = p.NationalCode,
                BirthDate = p.BirthDate
            }).ToListAsync();
        }

        public async Task<GetPersonByIdReadModel?> GetByIdAsync(int id)
        {
            var result = await _context.Persons.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);

            if (result is null)
                return null;

            return new GetPersonByIdReadModel
            {
                Id = result.Id,
                FirstName = result.FirstName,
                LastName = result.LastName,
                NationalCode = result.NationalCode,
                BirthDate = result.BirthDate
            };
        }
    }
}
