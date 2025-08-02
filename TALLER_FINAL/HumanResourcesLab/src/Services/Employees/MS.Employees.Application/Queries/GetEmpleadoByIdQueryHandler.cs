using MediatR;
using MS.Employees.Domain.Entities;
using MS.Employees.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MS.Employees.Application.Queries
{
    public class GetEmpleadoByIdQueryHandler : IRequestHandler<GetEmpleadoByIdQuery, Empleado?>
    {
        private readonly IEmpleadoRepository _repo;

        public GetEmpleadoByIdQueryHandler(IEmpleadoRepository repo)
        {
            _repo = repo;
        }

        public async Task<Empleado?> Handle(GetEmpleadoByIdQuery request, CancellationToken cancellationToken)
        {
            return await _repo.GetByIdAsync(request.Id);
        }
    }
}
