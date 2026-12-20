using Grpc.Core;
using Grpc.Core.Interceptors;
using Application.Exceptions;

namespace ECommerce.Grpc.Exceptions
{
    public class GlobalExceptionInterceptor : Interceptor
    {
        private readonly ILogger<GlobalExceptionInterceptor> _logger;

        public GlobalExceptionInterceptor(
            ILogger<GlobalExceptionInterceptor> logger)
        {
            _logger = logger;
        }
        public override async Task<TResponse> UnaryServerHandler<TRequest, TResponse>(TRequest request,
            ServerCallContext context, UnaryServerMethod<TRequest, TResponse> continuation)
        {
            try
            {
                return await continuation(request, context);
            }
            catch (NotFoundException ex)
            {
                throw new RpcException(
                    new Status(StatusCode.NotFound, ex.Message));
            }
            catch (BadRequestException ex)
            {
                throw new RpcException(
                    new Status(StatusCode.InvalidArgument, ex.Message));
            }
            catch (DuplicateNationalCodeException ex)
            {
                throw new RpcException(
                    new Status(StatusCode.AlreadyExists, ex.Message));
            }
            catch (Exception ex)
            {
                // Log exception
                // TODO: Add Serilog
                _logger.LogError(ex,"An unexpected error occurred while processing gRPC request.");
                throw new RpcException(
                    new Status(StatusCode.Internal, "An internal server error occurred."));
            }

        }
    }
}
