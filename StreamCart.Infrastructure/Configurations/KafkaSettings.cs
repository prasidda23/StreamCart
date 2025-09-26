namespace StreamCart.Infrastructure.Configurations
{
    public class KafkaSettings
    {
        public string BootstrapServers { get; set; }
        public Dictionary<string, string> Topics { get; set; } = new Dictionary<string, string>();
    }
}
