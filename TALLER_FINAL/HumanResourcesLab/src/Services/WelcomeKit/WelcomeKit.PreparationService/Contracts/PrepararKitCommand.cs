using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WelcomeKit.PreparationService.Contracts
{
    public record PrepararKitCommand(Guid CorrelationId, Guid EmpleadoId);

}
