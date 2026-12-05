using Application.Features.Persons.CreatePerson;
using Application.Features.Persons.DeletePerson;
using Application.Features.Persons.GetAllPersons;
using Application.Features.Persons.GetPersonById;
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
        private readonly GetAllPersonsHandler _getAllPersonsHandler;
        private readonly DeletePersonHandler _deletePersonHandler;
        private readonly GetPersonByIdHandler _getPersonByIdHandler;

        public PersonGrpcService(CreatePersonHandler createPersonHandler,
            UpdatePersonHandler updatePersonHandler,
            GetAllPersonsHandler getAllPersonsHandler,
            DeletePersonHandler deletePersonHandler,
            GetPersonByIdHandler getPersonByIdHandler
            )
        {
            _createPersonHandler = createPersonHandler;
            _updatePersonHandler = updatePersonHandler;
            _getAllPersonsHandler = getAllPersonsHandler;
            _deletePersonHandler = deletePersonHandler;
            _getPersonByIdHandler = getPersonByIdHandler;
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
            return new PersonResponse
            {
                Id = result.Id,
                FirstName = result.FirstName,
                LastName = result.LastName,
                NationalCode = result.NationalCode,
                BirthDate = result.BirthDate?.ToString("yyyy-MM-dd") ?? ""
            };
        }

        public override async Task<PersonResponse> GetPersonById(GetPersonByIdRequest request, ServerCallContext context)
        {
            var result = await _getPersonByIdHandler.Handle(
               new Application.Features.Persons.GetPersonById.GetPersonByIdRequest { Id = request.Id }
               );
            return new PersonResponse
            {
                Id = result.Id,
                FirstName = result.FirstName,
                LastName = result.LastName,
                NationalCode = result.NationalCode,
                BirthDate = result.BirthDate?.ToString("yyyy-MM-dd") ?? ""
            };
        }


        public override async Task<GetAllPersonsResponse> GetAllPersons(GetAllPersonsRequest request,
            ServerCallContext context)
        {
            var result = await _getAllPersonsHandler.Handle();
            var response = new GetAllPersonsResponse();

            response.Persons.AddRange(
                result.Select(p => new PersonResponse
                {
                    Id = p.Id,
                    FirstName = p.FirstName,
                    LastName = p.LastName,
                    NationalCode = p.NationalCode,
                    BirthDate = p.BirthDate?.ToString("yyyy-MM-dd") ?? "",
                })
            );

            return response;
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

        public override async Task<DeletePersonResponse> DeletePerson(DeletePersonRequest request,
             ServerCallContext context)
        {
            var result = await _deletePersonHandler.Handle(
                new Application.Features.Persons.DeletePerson.DeletePersonRequest
                { Id = request.Id });
            return new DeletePersonResponse { Success = result.DeleteDone };
        }

        private DateOnly? ParseBirthDate(string date)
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

    }
}
