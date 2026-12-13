using ChangeOil.Model.Responses;
using ChangeOil.Model.SearchObjects;
using ChangeOil.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ChangeOil.WebAPI.Controllers;

/// <summary>
/// Base controller for reading data (list and get by Id). All derived controllers require authentication.
/// </summary>
/// <typeparam name="TResponse">Model odgovora</typeparam>
/// <typeparam name="TSearch">Objekat za pretragu i filtriranje</typeparam>
/// <typeparam name="TService">Servis koji implementira IBaseReadService</typeparam>
[Authorize]
[ApiController]
[Route("[controller]")]
public abstract class BaseReadController<TResponse, TSearch, TService> : ControllerBase
    where TSearch : BaseSearchObject
    where TService : IBaseReadService<TResponse, TSearch>
{
    protected readonly TService _service;

    protected BaseReadController(TService service)
    {
        _service = service;
    }

    [HttpGet]
    public virtual async Task<PageResult<TResponse>> GetAll([FromQuery] TSearch? search)
    {
        return await _service.GetAllAsync(search);
    }

    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public virtual async Task<ActionResult<TResponse>> GetById(int id)
    {
        return await _service.GetByIdAsync(id);
    }
}
