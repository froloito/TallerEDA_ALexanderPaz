using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MS.Employees.Domain.Entities
{
    public class Empleado
    {
        public Guid Id { get; private set; }
        public string Nombre { get; private set; }
        public string Cargo { get; private set; }

        public Empleado(string nombre, string cargo)
        {
            Id = Guid.NewGuid();
            Nombre = nombre;
            Cargo = cargo;
        }
    }
}
