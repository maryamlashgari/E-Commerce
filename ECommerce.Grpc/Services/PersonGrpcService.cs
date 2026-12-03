using Application.Features.Persons.CreatePerson;
using Grpc.Core;
namespace ECommerce.Grpc.Services
{
    public class PersonGrpcService : PersonService.PersonServiceBase
    {
        private readonly CreatePersonHandler _createPersonHandler;

        public PersonGrpcService(CreatePersonHandler createPersonHandler)
        {
            _createPersonHandler = createPersonHandler;
        }
        public async override  Task<PersonResponse> CreatePerson(CreatePersonRequest request,
            ServerCallContext context)
        {
            var applicationRequest = new Application.Features.Persons.CreatePerson.CreatePersonRequest
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
                NationalCode = request.NationalCode,
                BirthDate = string.IsNullOrWhiteSpace(request.BirthDate) 
                ? null
                :DateOnly.Parse(request.BirthDate)
            };
            var result = await _createPersonHandler.Handle(applicationRequest);
            return new PersonResponse { Id = result.PersonId };
        }
    }
}
