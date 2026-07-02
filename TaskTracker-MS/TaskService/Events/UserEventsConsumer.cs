using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Hosting;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using TaskService.Data;
using TaskService.Events;
using TaskService.Models;

namespace TaskService.Messaging;

public class UserEventsConsumer : BackgroundService
{
    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var factory = new ConnectionFactory
        {
            HostName = "localhost",
            UserName = "guest",
            Password = "guest"
        };

        var connection = factory.CreateConnection();
        var channel = connection.CreateModel();

        channel.ExchangeDeclare(
            exchange: "user.events",
            type: ExchangeType.Fanout,
            durable: true);

        channel.QueueDeclare(
            queue: "taskservice-user-created",
            durable: true,
            exclusive: false,
            autoDelete: false);

        channel.QueueBind(
            queue: "taskservice-user-created",
            exchange: "user.events",
            routingKey: "");

        var consumer = new EventingBasicConsumer(channel);

        consumer.Received += (sender, args) =>
        {
            var json = Encoding.UTF8.GetString(args.Body.ToArray());

            var evt = JsonSerializer.Deserialize<UserCreatedEvent>(json);

            if (evt != null)
            {
                var nextId = TaskStore.Tasks.Count + 1;

                TaskStore.Tasks.Add(
                    new TaskItem(
                        nextId,
                        $"Welcome {evt.Name}! Complete onboarding",
                        false));

                Console.WriteLine(
                    $"Welcome task created for {evt.Name}");
            }
        };

        channel.BasicConsume(
            queue: "taskservice-user-created",
            autoAck: true,
            consumer: consumer);

        return Task.CompletedTask;
    }
}