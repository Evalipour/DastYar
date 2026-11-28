using App.Domain.Core.User.Contracts.AppServices;
using App.Domain.Core.User.Contracts.Services;
using App.Domain.Core.User.Dtos;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;

namespace App.Domain.AppServices.User
{
    public class ExpertAppService : IExpertAppService
    {
        private readonly IExpertService _expertService;
        private readonly ILogger<ExpertAppService> _logger;

        public ExpertAppService(IExpertService expertService, ILogger<ExpertAppService> logger)
        {
            _expertService = expertService;
            _logger = logger;
        }

        public async Task<int?> Get(string userName, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Getting expert ID for user {UserName} in {MethodName}", userName, nameof(Get));
            var id = await _expertService.Get(userName, cancellationToken);
            if (id == null)
            {
                _logger.LogWarning("the Id of {UserName} dose not found in {MethodName} ", userName, nameof(Get));
                return null;

            }
            return id;
        }
        public async Task AddFavoriteServices(int expertId, List<int> serviceId, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Adding {ServiceCount} favorite services for expert {ExpertId} in {MethodName}",
                serviceId.Count, expertId, nameof(AddFavoriteServices));
            foreach (var id in serviceId)
            {
                await _expertService.AddFavoriteServices(expertId, id, cancellationToken);
            }
        }
        public async Task<ExpertDto> Get(int userId, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Getting ful information about user with id= {UserId} in {MethodName}", userId, nameof(Get));

            return await _expertService.Get(userId, cancellationToken);
        }
        public async Task<List<ExpertDto>> GetAll(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Getting All experts in {MethodName}", nameof(GetAll));

            var expert = await _expertService.GetAll(cancellationToken);
            return expert;
        }

        public async Task<IdentityResult> Register(ExpertRegisterDto expertRegisterDto, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Register expert in {MethodName}", nameof(Register));

            var result = await _expertService.Register(expertRegisterDto, cancellationToken);
            if (result.Succeeded)
            {
                _logger.LogInformation("Registered expert");
            }
            if (!result.Succeeded)
            {
                var errorCodes = string.Join(", ", result.Errors.Select(x => x.Code));
                _logger.LogWarning( "Expert registration failed. Error codes: {ErrorCodes}", errorCodes);
            }

            return result;
        }
        public async Task Update(int userId, string name, string phoneNumber, string email, string userName, string address, string lastName, int fileId, CancellationToken cancellationToken)
        {
            await _expertService.Update(userId, name, phoneNumber, email, userName, address, lastName, fileId, cancellationToken);
        }

        public async Task<ExpertDto> GetByExpertId(int? expertId, CancellationToken cancellationToken)
        {
            return await _expertService.GetByExpertId(expertId, cancellationToken);
        }
    }
}
