using Application.Interfaces.Repositories;
using Application.Interfaces.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Text;
using Application.Exceptions;

namespace Application.Features.Persons.UpdatePerson
{
    public class UpdatePersonHandler
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPersonRepository _personRepository;
        public UpdatePersonHandler(IUnitOfWork unitOfWork, IPersonRepository personRepository)
        {
            _personRepository = personRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<UpdatePersonResponse> Handle(UpdatePersonRequest request)
        {
            var person = await _personRepository.GetByIdAsync(request.Id) ??
                throw new NotFoundException("The Person Doesn't Exist!");
            person.Update(request.FirstName, request.LastName, request.NationalCode, request.BirthDate);
            await _unitOfWork.SaveChangesAsync();
            return new UpdatePersonResponse
            {
                Id = person.Id,
                FirstName = person.FirstName,
                LastName = person.LastName,
                NationalCode = person.NationalCode,
                BirthDate = person.BirthDate
            };
        }
    }
}
