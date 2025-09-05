using ACME.Application.Roles.Create;
using ACME.Application.Roles.Get;
using ACME.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ACMEAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RolController : ControllerBase
    {

        private readonly IUnitOfWorkRepository _unitOfWork;
        public RolController(IUnitOfWorkRepository unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }


        [HttpPost("Create")]
        public async Task<ActionResult> Create(CreateRolRequest request)
        {
            var response = await new CreateRolCommand(_unitOfWork).Handle(request);
            if (response.Status == 201)
            {
                return Ok(response);
            }
            return BadRequest(response);
        }


        [HttpGet("GetAll")]
        public async Task<ActionResult> GetAll()
        {
            var response = await new GetRolQuery(_unitOfWork).Handle();
            if (response.Status == 200)
            {
                return Ok(response);
            }
            return BadRequest(response);
        }


        [HttpPost("Assign")]
        public async Task<ActionResult> Assign(CreateRolAssingRequest request)
        {
            var response = await new CreateRolCommand(_unitOfWork).Handle(request);
            if (response.Status == 201)
            {
                return Ok(response);
            }
            return BadRequest(response);
        }
    }
}
