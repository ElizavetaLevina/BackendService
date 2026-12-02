using Confluent.Kafka;

namespace BackendService.API.Options
{
    /// <summary>
    /// Конфигурация Kafka
    /// </summary>
    public class KafkaOptions
    {
        /// <summary>
        /// Адреса брокеров Kafka при локальном запуске
        /// </summary>
        public string BootstrapServersLocal { get; set; } = string.Empty;

        /// <summary>
        /// Адреса брокеров Kafka при запуске в Docker
        /// </summary>
        public string BootstrapServersDocker { get; set; } = string.Empty;

        /// <summary>
        /// Адреса брокеров Kafka, выбранные при регистрации (Local или Docker). В конфиге не задаётся.
        /// </summary>
        public string BootstrapServers { get; set; } = string.Empty;

        /// <summary>
        /// Конфигурация консьюмера
        /// </summary>
        public ConsumerOptions Consumer { get; set; } = new();

        /// <summary>
        /// Конфигурация продюсера
        /// </summary>
        public ProducerOptions Producer { get; set; } = new();

        /// <summary>
        /// Конфигурация консьюмера Kafka
        /// </summary>
        public class ConsumerOptions : ConsumerConfig;

        /// <summary>
        /// Конфигурация продюсера Kafka
        /// </summary>
        public class ProducerOptions : ProducerConfig;
    }
}