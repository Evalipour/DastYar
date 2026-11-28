using App.Domain.Core.AppFile.Dtos;
using App.Domain.Core.Service.Dtos;
using App.Domain.Core.Service.Entities;
using App.Infrastructure.DataBase.SQL.DbContext;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace App.Domain.Core.Service.Contracts.Repositories;

public class ExpertFavoritServiceCommandRepository : IExpertFavoritServiceCommandRepository
{
    private readonly AppDbContext _appDbContext;
    private readonly ILogger<ExpertFavoritServiceCommandRepository> _logger;

    public ExpertFavoritServiceCommandRepository(AppDbContext appDbContext, ILogger<ExpertFavoritServiceCommandRepository> logger)
    {
        _appDbContext = appDbContext;
        _logger = logger;
    }
    public async Task<int> Add(ExpertFavoritServiceDto expertFavoritServiceDto, CancellationToken cancellationToken)
    {
        try
        {

            var expertFavoriteService = new ExpertFavoritService();

            expertFavoriteService.ServiceId = expertFavoritServiceDto.ServiceId;
            expertFavoriteService.ExpertId = expertFavoritServiceDto.ExpertId;
            expertFavoriteService.CreatedAt = DateTime.UtcNow;
            _logger.LogInformation("Adding favorite service {ServiceId} for expert {ExpertId} in {MethodName}",
                expertFavoritServiceDto.ServiceId, expertFavoritServiceDto.ExpertId, nameof(Add));

            await _appDbContext.AddAsync(expertFavoriteService, cancellationToken);
            await _appDbContext.SaveChangesAsync(cancellationToken);
            _logger.LogInformation(" {ExpertFavoriteService} with Id={Id} is succesfully added", expertFavoriteService.Id, nameof(Add));
            return expertFavoriteService.Id;
        }
        catch (OperationCanceledException)
        {

            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to save favorite service for expert {ExpertId} and service {ServiceId} in {MethodName}",
                expertFavoritServiceDto.ExpertId,
                expertFavoritServiceDto.ServiceId,
                nameof(Add));

            throw;
        }
    }
    public async Task Update(ExpertFavoritServiceDto expertFavoritServiceDto, CancellationToken cancellationToken)
    {
        try
        {

            var expertFavoriteService = await _appDbContext.ExpertFavoritServices.SingleOrDefaultAsync(x => x.Id == expertFavoritServiceDto.Id);
            if (expertFavoriteService != null)
            {
                expertFavoriteService.ServiceId = expertFavoritServiceDto.ServiceId;
                expertFavoriteService.ExpertId = expertFavoritServiceDto.ExpertId;
                expertFavoriteService.Id = expertFavoritServiceDto.Id;
                expertFavoriteService.CreatedAt = expertFavoritServiceDto.CreatedAt;
                _logger.LogInformation("update expertFavoritService with serviceId= {ServiceId}  for expert {ExpertId}  in {MethodName}",
                    expertFavoritServiceDto.ServiceId, expertFavoritServiceDto.ExpertId, nameof(Update));

                await _appDbContext.SaveChangesAsync(cancellationToken);
            }
            else
            {
                _logger.LogWarning("There is no  favorite service for expert {ExpertId} and service {ServiceId} in {MethodName}",
                   expertFavoritServiceDto.ExpertId,
                   expertFavoritServiceDto.ServiceId,
                   nameof(Update));
                throw new Exception($"expertFavoriteService with Id={expertFavoritServiceDto.Id} dosnt exist");

            }
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to Update favorite service for expert {ExpertId} and service {ServiceId} in {MethodName}",
                expertFavoritServiceDto.ExpertId,
                expertFavoritServiceDto.ServiceId,
                nameof(Add));

            throw;
        }
    }
    public async Task Delete(int id, CancellationToken cancellationToken)
    {
        var expertFavoriteService = await _appDbContext.ExpertFavoritServices.SingleOrDefaultAsync(x => x.Id == id);
        if (expertFavoriteService != null)
        {
            expertFavoriteService.IsDeleted = true;
            await _appDbContext.SaveChangesAsync(cancellationToken);
        }
        else
        {
            throw new Exception($"expertFavoriteService with Id={id} dosnt exist");
        }
    }
}

