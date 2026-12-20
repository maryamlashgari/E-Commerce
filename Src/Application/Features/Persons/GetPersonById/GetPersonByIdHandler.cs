using Application.Interfaces.Queries;
using System;
using System.Collections.Generic;
using System.Text;
using Application.Exceptions;

namespace Application.Features.Persons.GetPersonById
{
    public class GetPersonByIdHandler
    {
        private readonly IPersonQueries _personQueries;

        public GetPersonByIdHandler(IPersonQueries personQueries)
        {
            _personQueries = personQueries;
        }

        public async Task<GetPersonByIdResponse> Handle(GetPersonByIdRequest request)
        {
            var result = await _personQueries.GetByIdAsync(request.Id);
            if (result == null)
            {
                throw new NotFoundException("The Person Not Found!!");
            }

            return new GetPersonByIdResponse
            {
                Id = request.Id,
                FirstName = result.FirstName,
                LastName = result.LastName,
                NationalCode = result.NationalCode,
                BirthDate = result.BirthDate
            };
        }
    }
}
