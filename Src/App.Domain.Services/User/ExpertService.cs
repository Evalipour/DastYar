using App.Domain.Core.Service.Contracts.Repositories;
using App.Domain.Core.Service.Dtos;
using App.Domain.Core.Service.Entities;
using App.Domain.Core.User.Contracts.AppServices;
using App.Domain.Core.User.Contracts.Repositories;
using App.Domain.Core.User.Contracts.Services;
using App.Domain.Core.User.Dtos;
using App.Domain.Core.User.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace App.Domain.Services.User
{
    public class ExpertService : IExpertService
    {
       
        private readonly IExpertCommandRepository _expertCommandRepository;
        private readonly IExpertQueryRepository _expertQueryRepository;
        private readonly IExpertFavoritServiceCommandRepository _expertFavoritServiceCommandRepository;
        private readonly ILogger<ExpertService> _logger;

        public ExpertService(IExpertCommandRepository expertCommandRepository,
            IExpertQueryRepository expertQueryRepository,
            IExpertFavoritServiceCommandRepository expertFavoritServiceCommandRepository,
            ILogger<ExpertService> logger)
        {
            _expertCommandRepository = expertCommandRepository;
            _expertQueryRepository = expertQueryRepository;
            _expertFavoritServiceCommandRepository = expertFavoritServiceCommandRepository;
            _logger = logger;
        }

        public async Task AddFavoriteServices(int expertId, int serviceId, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Adding {ServiceId} for expert with id={ExpertId} in {MethodeName}",serviceId,expertId,nameof(AddFavoriteServices));
            var expertFavoritServiceDto = new ExpertFavoritServiceDto()
            {
                ExpertId = expertId,
                ServiceId = serviceId,
                CreatedAt = DateTime.Now,
            };

            var id = await _expertFavoritServiceCommandRepository.Add(expertFavoritServiceDto, cancellationToken);
            _logger.LogInformation("Successfully added favorite service with id {Id} for expert {ExpertId} in {MethodName}",
                id, expertId,nameof(AddFavoriteServices));
        }

        public async Task<int> Get(string userName, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Getting expert information for {UserName} in {MethodName}", userName, nameof(Get));

            var expert = await _expertQueryRepository.Get(userName, cancellationToken);
            _logger.LogInformation("Retrieved expert Id {ExpertId} for user {UserName} in {MethodName}", expert.Id, userName,nameof(Get));
            if (expert == null)
            {
                _logger.LogWarning("Expert with username {UserName} was not found in {MethodName}", userName,nameof(Get));

                throw new KeyNotFoundException($"Expert {userName} not found.");
            }
            return expert.Id;

        }
        public async Task<ExpertDto> Get(int userId, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Getting expert information for {UserId} in {MethodName}", userId, nameof(Get));

            var expert = await _expertQueryRepository.Get(userId, cancellationToken);
            return expert;
        }
      
        public async Task<List<ExpertDto>> GetAll( CancellationToken cancellationToken)
        {
            _logger.LogInformation("Getting All expert information  in {MethodName}", nameof(GetAll));

            var expert = await _expertQueryRepository.GetAll( cancellationToken);
            return expert;
        }

        public async Task<ExpertDto> GetByExpertId(int? expertId, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Getting expert information for {ExpertId} in {MethodName}", expertId, nameof(GetByExpertId));

            return await _expertQueryRepository.GetByExpertId( expertId, cancellationToken);
        }

        public async Task<IdentityResult> Register(ExpertRegisterDto expertRegisterDto, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Register {ExpertUserName} in {MethodName}",expertRegisterDto.UserName ,nameof(Register));

            return await _expertCommandRepository.Add(expertRegisterDto,cancellationToken);
        }
        public async Task Update(int userId, string name, string phoneNumber, string email, string userName, string address,string lastName ,int fileId, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Update {ExpertUserName} in {MethodName}", userName, nameof(Update));

            var expertDto = new ExpertDto()
            {
                UserId = userId,
                Name = name,
                PhoneNumber = phoneNumber,
                Email = email,
                UserName = userName,
                Address = address,
                PictureFileId = fileId,
                LastName=lastName,
            };
            await _expertCommandRepository.Update(expertDto, cancellationToken);
        }
    }
}
