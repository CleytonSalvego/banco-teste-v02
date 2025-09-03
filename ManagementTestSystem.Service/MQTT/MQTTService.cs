using ManagementTestSystem.Domain.Modelos;
using MQTTnet;
using MQTTnet.Client;
using Newtonsoft.Json;
using System;
using System.Threading.Tasks;

namespace ManagementTestSystem.Service.MQTT
{
    public static class MQTTService
    {
        const string TOPIC = "testplan";
        private static IMqttClient _client;
        private static MqttClientOptions _options;

        public static async void InitMQTT()
        {
            var factory = new MqttFactory();
            _client = factory.CreateMqttClient();

            _options = new MqttClientOptionsBuilder()
                .WithClientId("BancoTeste")
                .WithTcpServer("mqtt-server.studiomoves.com.br", 7000) // Endreço MQTT Server
                .WithCleanSession()
                .Build();
        }

        public static async Task ConnectAsync()
        {
            if (!_client.IsConnected)
            {
                var result = await _client.ConnectAsync(_options);
                Console.WriteLine($"Conectado ao broker: {result.ResultCode}");
            }
        }

        public static async Task PublishMessageAsync(TestPlanDTO payload)
        {
            if (!_client.IsConnected)
                await ConnectAsync();

            var input = JsonConvert.SerializeObject(payload);
            
            var message = new MqttApplicationMessageBuilder()
                .WithTopic(TOPIC)
                .WithPayload(input)
                .WithRetainFlag(false)
                .Build();

            await _client.PublishAsync(message);
            Console.WriteLine($"Mensagem publicada em '{TOPIC}': {payload}");
        }

        public static async Task DisconnectAsync()
        {
            if (_client.IsConnected)
            {
                await _client.DisconnectAsync();
                Console.WriteLine("Desconectado do broker.");
            }
        }
    }


    
}
