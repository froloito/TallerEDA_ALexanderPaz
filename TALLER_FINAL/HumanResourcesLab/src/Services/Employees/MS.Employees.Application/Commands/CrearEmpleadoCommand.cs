using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MS.Employees.Application.Commands
{
    public record CrearEmpleadoCommand(string Nombre, string Cargo) : IRequest<Guid>;

}
