using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using OAProjects.Models.Common.Responses;
using OAProjects.Models.ShowLogger.Models.VinylRecord;
using OAProjects.Models.ShowLogger.Requests.VinylRecord;
using OAProjects.Models.ShowLogger.Responses.VinylRecord;
using OAProjects.Store.OAIdentity.Stores.Interfaces;
using OAProjects.Store.ShowLogger.Stores.Interfaces;
using System.Linq.Expressions;

namespace OAProjects.API.Controllers.ShowLogger;

[ApiController]
[Route("api/show-logger/[controller]")]
[EnableCors("_myAllowSpecificOrigins")]
[Authorize("User.ReadWrite")]
public class VinylRecordController(
    ILogger<VinylRecordController> logger, 
    IUserStore userStore,
    IHttpClientFactory httpClientFactory,
    IVinylRecordStore vinylRecordStore) 
    : BaseController(logger, userStore, httpClientFactory)
{
    private readonly ILogger<VinylRecordController> _logger = logger;
    private readonly IVinylRecordStore _vinylRecordStore = vinylRecordStore;

    [HttpGet("Load")]
    public async Task<IActionResult> Load()
    {
        GetResponse<VinylRecordLoadResponse> response = new GetResponse<VinylRecordLoadResponse>();

        try
        {
            int take = 10;
            int userId = await GetUserId();
            response.Model = new VinylRecordLoadResponse();

            response.Model.VinylRecords = GetVinylRecords(userId);
            response.Model.Count = response.Model.VinylRecords.Count();
            response.Model.VinylRecords = response.Model.VinylRecords.OrderByDescending(m => m.PurchaseDate).Take(take).ToArray();
        }
        catch (Exception ex)
        {
            response.Errors = new List<string>() { ex.Message };
        }

        return Ok(response);
    }

    [HttpGet("Get")]
    public async Task<IActionResult> Get(int offset = 0, string? search = null, int take = 10)
    {
        GetResponse<VinylRecordGetResponse> response = new GetResponse<VinylRecordGetResponse>();

        try
        {
            int userId = await GetUserId();

            response.Model = new VinylRecordGetResponse();

            response.Model.VinylRecords = GetVinylRecords(userId, search);
            response.Model.Count = response.Model.VinylRecords.Count();
            response.Model.VinylRecords = response.Model.VinylRecords.OrderByDescending(m => m.PurchaseDate).Skip(offset).Take(take).ToArray();
        }
        catch (Exception ex)
        {
            response.Errors = new List<string>() { ex.Message };
        }
        return Ok(response);
    }

    private IEnumerable<VinylRecordModel> GetVinylRecords(int userId, string? search = null)
    {
        Expression<Func<VinylRecordModel, bool>>? predicate = null;

        if (!string.IsNullOrEmpty(search))
        {
            predicate = m => (m.AlbumTitle.ToLower().Contains(search.ToLower())
                || m.Artist.ToLower().Contains(search.ToLower()))
                && m.UserId == userId;
        }
        else
        {
            predicate = m => m.UserId == userId;
        }

        IEnumerable<VinylRecordModel> query = _vinylRecordStore.GetVinylRecords(predicate);

        return query;
    }

    [HttpPost("Save")]
    public async Task<IActionResult> Save(VinylRecordModel model,
        [FromServices] IValidator<VinylRecordModel> validator)
    {
        PostResponse<VinylRecordModel> response = new PostResponse<VinylRecordModel>();
        try
        {
            int userId = await GetUserId();
            ValidationResult result = await validator.ValidateAsync(model);

            if (!result.IsValid)
            {
                response.Errors = result.Errors.Select(m => m.ErrorMessage);
            }
            else
            {
                int vinylRecordId = model.VinylRecordId;

                if (vinylRecordId <= 0)
                {
                    vinylRecordId = _vinylRecordStore.CreateVinylRecord(userId, model);
                }
                else
                {
                    _vinylRecordStore.UpdateVinylRecord(userId, model);
                }

                response.Model = _vinylRecordStore.GetVinylRecords(m => m.UserId == userId && m.VinylRecordId == vinylRecordId).First();
            }
        }
        catch (Exception ex)
        {
            response.Errors = new List<string>() { ex.Message };
        }

        return Ok(response);
    }

    [HttpPost("Delete")]
    public async Task<IActionResult> Delete(VinylRecordIdRequest request,
        [FromServices] IValidator<VinylRecordIdRequest> validator)
    {
        PostResponse<bool> response = new PostResponse<bool>();

        try
        {
            int userId = await GetUserId();
            ValidationResult result = await validator.ValidateAsync(request);

            if (!result.IsValid)
            {
                response.Errors = result.Errors.Select(m => m.ErrorMessage);
            }
            else
            {
                response.Model = _vinylRecordStore.DeleteVinylRecord(userId, request.VinylRecordId);
            }
        }
        catch (Exception ex)
        {
            response.Errors = new List<string>() { ex.Message };
        }

        return Ok(response);
    }


}
