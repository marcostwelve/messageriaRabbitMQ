using RabbitMQ.Client;
using System.Text;
using System.Text.Json;

var factory = new ConnectionFactory { HostName = "localhost" };

using var connection = await factory.CreateConnectionAsync();
using var channel = await connection.CreateChannelAsync();

await channel.QueueDeclareAsync(queue: "hello",
                            durable: true,
                            exclusive: false,
                            autoDelete: false,
                            arguments: null);

Console.WriteLine("Digite sua mensagem e aperte <ENTER>");

while (true)
{
    string mensagem = Console.ReadLine();

    if (mensagem == "")
    {
        break;
    }

    var aluno = new Aluno() { Id = 1, Nome = "Marcos" };
    mensagem = JsonSerializer.Serialize(aluno);

    var body = Encoding.UTF8.GetBytes(mensagem);

    await channel.BasicPublishAsync(exchange: string.Empty,
                                    routingKey: "hello",
                                    mandatory: false,
                                    body: body,
                                    cancellationToken: default);

    Console.WriteLine($"[x] Enviado {mensagem}");
}

class Aluno
{
    public int Id { get; set; }
    public string Nome { get; set; }
}
