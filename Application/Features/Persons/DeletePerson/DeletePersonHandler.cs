using Application.Interfaces.Repositories;
using Application.Interfaces.UnitOfWork;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using Application.Exceptions;

namespace Application.Features.Persons.DeletePerson
{
    public class DeletePersonHandler
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPersonRepository _personRepository;

        public DeletePersonHandler(IUnitOfWork unitOfWork, IPersonRepository personRepository)
        {
            _unitOfWork = unitOfWork;
            _personRepository = personRepository;
        }

        public async Task<DeletePersonResponse> Handle(DeletePersonRequest request)
        {
            var person = await _personRepository.GetByIdAsync(request.Id);
            if (person is null)
            {
                throw new NotFoundException("The Person Not Found!!");
            }
            person.Delete();
            await _unitOfWork.SaveChangesAsync();
            return new DeletePersonResponse() { DeleteDone = true };
        }
    }
}
