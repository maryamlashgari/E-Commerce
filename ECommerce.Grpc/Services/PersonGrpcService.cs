using Grpc.Core;
namespace ECommerce.Grpc.Services
{
    public class PersonGrpcService : PersonService.PersonServiceBase
    {
        public override Task<PersonResponse> CreatePerson(CreatePersonRequest request,
            ServerCallContext context)
        {
            return base.CreatePerson(request, context);
        }
    }
}
