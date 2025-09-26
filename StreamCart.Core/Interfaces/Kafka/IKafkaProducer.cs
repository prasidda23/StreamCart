using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StreamCart.Core.Interfaces.Kafka
{
    public interface IKafkaProducer
    {
        Task PublishAsync<T>(string topic, string key, T message);
    }
}
