using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WelcomeKit.SagaService.Contracts
{
    public record EmpleadoCreado(Guid EmpleadoId, string Nombre, string Cargo);

}
