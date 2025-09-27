using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System;
using System.Collections.Generic;
using System.Text;

namespace JuniorAgent
{
    class Program
    {
        DateTime timeToOff;
        static void Main(string[] args)
        {
            Console.WriteLine("Junior Agent Started!");
            var program = new Program();
            program.timeToOff = DateTime.Now.AddHours(8);//logout time
            program.ReceiveAllChats("junior_queue");
        }

        public void ReceiveAllChats(string queueName)
        {
            var factory = new ConnectionFactory() { HostName = "localhost" };
            using (var connection = factory.CreateConnection())
            using (var channel = connection.CreateModel())
            {
                string closingTag = ""; //Declare closing tag
                channel.QueueDeclare(queue: queueName,
                                     durable: true,
                                     exclusive: false,
                                     autoDelete: false,
                                     arguments: null);

                channel.BasicQos(prefetchSize: 0, prefetchCount: 1, global: false);

                Console.WriteLine(" [*] Waiting for messages.");

                var consumer = new EventingBasicConsumer(channel);
                consumer.Received += (sender, ea) =>
                {
                    var body = ea.Body.ToArray();
                    var message = Encoding.UTF8.GetString(body);
                    Console.WriteLine(" [x] Received {0}", message);
                    Console.WriteLine(" [x] Done");

                    channel.BasicAck(deliveryTag: ea.DeliveryTag, multiple: false);

                    if (closingTag != "" && DateTime.Now > timeToOff)
                        channel.BasicCancel(closingTag);//Cancel the consume of the queue
                };
                var args = new Dictionary<String, Object>();
                args.Add("x-priority", 10);
                closingTag = channel.BasicConsume(queue: queueName,
                                     autoAck: false,
                                     consumerTag: "",
                                     arguments: args,
                                     consumer: consumer);


                Console.WriteLine(" Press [enter] to exit.");

               
                Console.WriteLine("Junior Agent on alert!");

                Console.ReadLine();
            }
        }
    }
}
