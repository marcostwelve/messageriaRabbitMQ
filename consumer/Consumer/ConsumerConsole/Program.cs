using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
using System.Text.Json;

var factory = new ConnectionFactory() { HostName = "localhost" };

using var connection = await factory.CreateConnectionAsync();

using var channel = await connection.CreateChannelAsync();

await channel.QueueDeclareAsync(queue: "hello",
                                durable: true,
                                exclusive: false,
                                autoDelete: false,
                                arguments: null);

Console.WriteLine("[*] Aguardano mensagens.");


var consumer = new AsyncEventingBasicConsumer(channel);

consumer.ReceivedAsync += (model, ea) =>
{
    var body = ea.Body.ToArray();
    var message = Encoding.UTF8.GetString(body);

    var aluno = JsonSerializer.Deserialize<Aluno>(message);

    Console.WriteLine($"[x] Recebido {message}");

    return Task.CompletedTask;
};

await channel.BasicConsumeAsync(queue: "hello",
                     autoAck: true,
                     consumer: consumer);

Console.WriteLine(" Pressione [enter] para sair.");
Console.ReadLine();

class Aluno
{
    public int Id { get; set; }
    public string Nome { get; set; }
}