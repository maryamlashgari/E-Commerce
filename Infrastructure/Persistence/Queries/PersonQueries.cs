using Application.Interfaces.Queries;
using Application.ReadModels.Products;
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
                FirstName = p.FirstName,
                LastName = p.LastName,
                NationalCode = p.NationalCode,
                BirthDate = p.BirthDate
            }).ToListAsync();
        }
    }
}
