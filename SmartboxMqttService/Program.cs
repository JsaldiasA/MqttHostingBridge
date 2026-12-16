using Microsoft.Extensions.Configuration;
using MQTTnet;
using System.Data;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using SmartboxMqttService;

class Program
{
    static async Task Main(string[] args)
    {
        var builder = new ConfigurationBuilder();

        IConfiguration configuration = builder.SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json")
            .Build();

        var SmartboxService = new SmartboxService(configuration);    

        string broker = configuration.GetSection("MqttSettings:URL").Value;
        int port = Int32.Parse(configuration.GetSection("MqttSettings:Port").Value);
        string clientId = Guid.NewGuid().ToString();
        string topic = configuration.GetSection("MqttSettings:Topic").Value;
        string username = configuration.GetSection("MqttSettings:Username").Value;
        string password = configuration.GetSection("MqttSettings:Password").Value; 

    // Create a MQTT client factory.
    var mqttFactory = new MqttClientFactory();
        // Create a MQTT client instance.
        var caChain = new X509Certificate2Collection();
        // caChain.ImportFromPem(mosquitto_org);

        using var mqttClient = mqttFactory.CreateMqttClient();
        var mqttClientOptions = new MqttClientOptionsBuilder().WithTcpServer(broker, port)
            .WithCredentials(username, password)
            // .WithTlsOptions(new MqttClientTlsOptionsBuilder().WithTrustChain(caChain).Build())
            .WithClientId(clientId)
            .WithCleanSession()
            .Build();

        var connAck = await mqttClient.ConnectAsync(mqttClientOptions);
        Console.WriteLine("Connected OK" + connAck.ResultCode);

        // Connect to MQTT broker.
        if (connAck.ResultCode == MqttClientConnectResultCode.Success)
        {
            Console.WriteLine("Connected to MQTT broker successfully.");
            await mqttClient.SubscribeAsync(topic);

            mqttClient.ApplicationMessageReceivedAsync += e =>
            {
                String UplinkData = Encoding.UTF8.GetString(e.ApplicationMessage.Payload);
                Console.WriteLine(UplinkData);
                try
                {
                    SmartboxService.PostDataToSmartbox(UplinkData);
                }
                catch (Exception ex)
                { Console.WriteLine(ex.Message); }

                return Task.CompletedTask;
            };

            while (true)
            {
                try
                {
                    await Task.Delay(5000); 
                    SmartboxService.NotifyActivity();
                }
                catch (Exception ax)
                { Console.WriteLine(ax.Message); }

                while (!mqttClient.IsConnected)
                {
                    try
                    {
                        var ReconnAck = await mqttClient.ConnectAsync(mqttClientOptions);
                        Console.WriteLine("Connected OK" + ReconnAck.ResultCode);

                        // Connect to MQTT broker.
                        if (ReconnAck.ResultCode == MqttClientConnectResultCode.Success)
                        {
                            Console.WriteLine("Connected to MQTT broker successfully.");
                            await mqttClient.SubscribeAsync(topic);
                        }
                    }
                    catch (Exception ex)
                    { Console.WriteLine(ex.Message); }
                }

            }
            // Unsubscribe and disconnect.
            await mqttClient.UnsubscribeAsync(topic);
            await mqttClient.DisconnectAsync();
        }
        else
        {
            Console.WriteLine($"Failed to connect to MQTT broker: {connAck.ResultCode}");
        }
    }
}