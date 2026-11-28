using App.Domain.Core.Cache.Service;
using App.Domain.Core.Service.Contracts.Repositories;
using App.Domain.Core.Service.Contracts.Services;
using App.Domain.Core.Service.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace App.Domain.Services.Service
{
    public class ServiceService:IServiceService
    {
        private readonly IServiceQueryRepository _serviceQueryRepository;
        private readonly ICacheService _cacheService;
        private readonly IServiceCommandRepository _serviceCommandRepository;

        public ServiceService(IServiceQueryRepository serviceQueryRepository,
            ICacheService cacheService,
            IServiceCommandRepository serviceCommandRepository)
        {
            _serviceQueryRepository = serviceQueryRepository;
            _cacheService = cacheService;
            _serviceCommandRepository = serviceCommandRepository;
        }

        public async Task Add(ServiceDto serviceDto, CancellationToken cancellationToken)
        {
           
          await _serviceCommandRepository.Add(serviceDto, cancellationToken);
                _cacheService.Remove("Services");
        }

        public async Task Delete(ServiceDto serviceDto, CancellationToken cancellationToken)
        {
           await _serviceCommandRepository.Delete(serviceDto.Id, cancellationToken);
            _cacheService.Remove("Services");
        }

        public async Task<ServiceDto?> Get(int id, CancellationToken cancellationToken)
        {
            return await _serviceQueryRepository.Get(id, cancellationToken);
        }

        public async Task<List<ServiceDto>> GetAll(CancellationToken cancellationToken)
        {
            var services = _cacheService.Get<List<ServiceDto>>("Services");
            if(services == null)
            {
            var serviceDto =await _serviceQueryRepository.GetAll(cancellationToken);
                _cacheService.Set<List<ServiceDto>>("Services", serviceDto, TimeSpan.FromMinutes(30));
                    return serviceDto;
            }
            else
                return services;
        }
        public async Task<int> GetId(string name, CancellationToken cancellationToken)
        {
            var service = await _serviceQueryRepository.Get(name, cancellationToken);
            return service.Id;
        }

        public async Task Update(ServiceDto serviceDto, CancellationToken cancellationToken)
        {
           await _serviceCommandRepository.Update(serviceDto, cancellationToken);
            _cacheService.Remove("Services");
        }
    }
}
