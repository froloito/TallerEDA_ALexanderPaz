using MS.Employees.Domain.Entities;
using MS.Employees.Domain.Interfaces;
using MS.Employees.Infrastructure.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MS.Employees.Infrastructure.Repositories
{
    public class EmpleadoRepository : IEmpleadoRepository
    {
        private readonly EmployeeDbContext _context;
        public EmpleadoRepository(EmployeeDbContext context) => _context = context;

        public async Task AddAsync(Empleado empleado)
        {
            await _context.Empleados.AddAsync(empleado);
        }

        public async Task<Empleado?> GetByIdAsync(Guid id)
        {
            return await _context.Empleados.FindAsync(id);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
