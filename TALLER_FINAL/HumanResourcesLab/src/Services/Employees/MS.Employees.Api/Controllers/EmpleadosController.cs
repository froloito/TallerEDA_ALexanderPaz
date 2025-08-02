using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MS.Employees.Application.Commands;
using MS.Employees.Application.Queries;

namespace MS.Employees.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmpleadosController : ControllerBase
    {
        private readonly IMediator _mediator;

        public EmpleadosController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var empleado = await _mediator.Send(new GetEmpleadoByIdQuery(id));

            if (empleado is null)
                return NotFound();

            return Ok(empleado);
        }

        [HttpPost]
        public async Task<IActionResult> CrearEmpleado([FromBody] CrearEmpleadoCommand command)
        {
            var id = await _mediator.Send(command);
            return Ok(new { Id = id });
        }
    }
}
