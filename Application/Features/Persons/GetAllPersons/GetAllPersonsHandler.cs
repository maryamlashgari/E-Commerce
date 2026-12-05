using Application.Interfaces.Queries;
using Application.Interfaces.Repositories;
using Application.Interfaces.UnitOfWork;
using Application.ReadModels.Persons;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Persons.GetAllPersons
{
    public class GetAllPersonsHandler
    {
        private readonly IPersonQueries _personQueries;

        public GetAllPersonsHandler(IPersonQueries personQueries)
        {
            _personQueries = personQueries;

        }

        public async Task<List<GetAllPersonsResponse>> Handle()
        {
            List<GetAllPrsonsReadModel> personReadModels = await _personQueries.GetAllAsync();
            return personReadModels.Select(p => new GetAllPersonsResponse
            {
                Id = p.Id,
                FirstName = p.FirstName,
                LastName = p.LastName,
                NationalCode = p.NationalCode,
                BirthDate = p.BirthDate
            }).ToList();

        }
    }
}
