using Application.Exceptions;
using Application.Interfaces.Repositories;
using Application.Interfaces.UnitOfWork;
using Domain.Entities;
using Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace Application.Features.Persons.CreatePerson
{
    public class CreatePersonHandler
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPersonRepository _personRepository;

        public CreatePersonHandler(IUnitOfWork unitOfWork, IPersonRepository personRepository)
        {
            _personRepository = personRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<CreatePersonResponse> Handle(CreatePersonRequest request)
        {
            if (await _personRepository.IsNationalCodeExist(request.NationalCode))
            {
                throw new DuplicateNationalCodeException("This NationalCode already exists.");
            }
            try
            {
                Person person = new(request.FirstName, request.LastName, request.NationalCode, request.BirthDate);
                await _personRepository.AddAsync(person);
                await _unitOfWork.SaveChangesAsync();
                return new CreatePersonResponse
                {
                    Id = person.Id,
                    FirstName = person.FirstName,
                    LastName = person.LastName,
                    NationalCode = person.NationalCode,
                    BirthDate = person.BirthDate
                };
            }
            catch (DomainValidationException ex)
            {
                throw new BadRequestException(ex.Message);
            }
        }
    }
}
