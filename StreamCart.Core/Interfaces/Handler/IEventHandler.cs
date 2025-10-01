using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StreamCart.Core.Interfaces.Handler
{
    public interface IEventHandler<T>
    {
        Task HandleAsync(T @event, CancellationToken token);
    }
}
