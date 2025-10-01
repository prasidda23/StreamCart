using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StreamCart.Core.Interfaces.Kafka
{
    public interface IKafkaConsumer
    {
        void Consume<T>(Func<T, Task> onMessage, CancellationToken cancellationToken);
    }
}
