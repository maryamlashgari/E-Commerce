using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Persistence.Queries
{
    public class PersonQueries
    {
        private readonly ApplicationDbContext _context;

        public PersonQueries(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Person>> GetAllAsync()
        {
            return _context.Persons.ToList();
        }
    }
}
