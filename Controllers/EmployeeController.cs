using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

[Authorize]
[ApiController]
[Route("api/employee")]
public class EmployeeController : ControllerBase //JWT + Status MApping
{
    private readonly EmployeeRepository _repo;

    public EmployeeController(EmployeeRepository repo)
    {
        _repo = repo;
    }

    [EnableRateLimiting("per-user")]
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(_repo.GetAll());
    }

    [HttpPost]
    public IActionResult Post(Employee emp)
    {
        var msg = _repo.Insert(emp);
        return ApiResponseMapper.Map(this, msg);
    }

    [HttpPut]
    public IActionResult Put(Employee emp)
    {
        var msg = _repo.Update(emp);
        return ApiResponseMapper.Map(this, msg);
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var msg = _repo.Delete(id);
        return ApiResponseMapper.Map(this, msg);
    }
}

//if i want any API can be access without the token that API can be marked as [AllowAnonymous]
