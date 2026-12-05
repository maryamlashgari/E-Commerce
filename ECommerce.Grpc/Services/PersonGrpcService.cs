using Application.Features.Persons.CreatePerson;
using Application.Features.Persons.UpdatePerson;
using Azure.Core;
using Grpc.Core;
using System.Globalization;
using System.Runtime.CompilerServices;
namespace ECommerce.Grpc.Services
{
    public class PersonGrpcService : PersonService.PersonServiceBase
    {
        private readonly CreatePersonHandler _createPersonHandler;
        private readonly UpdatePersonHandler _updatePersonHandler;

        public PersonGrpcService(CreatePersonHandler createPersonHandler, UpdatePersonHandler updatePersonHandler)
        {
            _createPersonHandler = createPersonHandler;
            _updatePersonHandler = updatePersonHandler;
        }
        public async override Task<PersonResponse> CreatePerson(CreatePersonRequest request,
            ServerCallContext context)
        {
            var applicationRequest = new Application.Features.Persons.CreatePerson.CreatePersonRequest
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
                NationalCode = request.NationalCode,
                BirthDate = ParseBirthDate(request.BirthDate)
            };
            var result = await _createPersonHandler.Handle(applicationRequest);
            return new PersonResponse { Id = result.PersonId };
        }

        public DateOnly? ParseBirthDate(string date)
        {
            if (string.IsNullOrWhiteSpace(date))
                return null;

            if (!DateOnly.TryParseExact(
                date,
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out var outDate))
            {
                throw new RpcException(
                    new Status(StatusCode.InvalidArgument, "Invalid  date format."));
            }
            return outDate;
        }

        public async override Task<PersonResponse> UpdatePerson(UpdatePersonRequest request,
            ServerCallContext context)
        {
            var applicationRequest = new Application.Features.Persons.UpdatePerson.UpdatePersonRequest
            {
                Id = request.Id,
                FirstName = request.FirstName,
                LastName = request.LastName,
                NationalCode = request.NationalCode,
                BirthDate = ParseBirthDate(request.BirthDate)
            };
            var result = await _updatePersonHandler.Handle(applicationRequest);
            return new PersonResponse
            {
                Id = result.Id,
                FirstName = result.FirstName,
                LastName = result.LastName,
                NationalCode = result.NationalCode,
                BirthDate = result.BirthDate?.ToString("yyyy-MM-dd") ?? ""
            };
        }
    }
}
