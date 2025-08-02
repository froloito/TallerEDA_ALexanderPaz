using MediatR;
using MS.Employees.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MS.Employees.Application.Queries
{
    public record GetEmpleadoByIdQuery(Guid Id) : IRequest<Empleado?>;

}
