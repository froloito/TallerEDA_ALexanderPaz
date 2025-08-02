using MS.Employees.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MS.Employees.Domain.Interfaces
{
    public interface IEmpleadoRepository
    {
        Task<Empleado?> GetByIdAsync(Guid id);
        Task AddAsync(Empleado empleado);
        Task SaveChangesAsync();

    }
}
