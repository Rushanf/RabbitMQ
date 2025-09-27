using RabbitMQ.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgentChatConfigurationService
{
    public class MessagePublisher
    {
        ConnectionFactory factory = new ConnectionFactory() { HostName = "localhost" };
        public void AddToQueue(string queueName,string chatMessage, int priority)
        {            
            using (var connection = factory.CreateConnection())
            using (var channel = connection.CreateModel())
            {

                var args = new Dictionary<String, Object>();
                //args.Add("x-max-priority", 10);//Priority not working due to some reason

                channel.QueueDeclare(queue: queueName,
                                     durable: true,
                                     exclusive: false,
                                     autoDelete: false,
                                     arguments: args);

                var message = chatMessage;
                var body = Encoding.UTF8.GetBytes(message);

                var properties = channel.CreateBasicProperties();
                properties.Persistent = true;
                properties.Priority = Convert.ToByte(priority);

                channel.BasicPublish(exchange: "",
                                     routingKey: queueName,
                                     basicProperties: properties,
                                     body: body);


                Console.WriteLine(" [x] Sent {0}", message);
            }
        }

        public uint GetMessageCount(string queueName)
        {
            using (IConnection connection = factory.CreateConnection())
            using (IModel channel = connection.CreateModel())
            {
                try
                {
                    return channel.MessageCount(queueName);
                }
                catch
                {
                    return 0;
                }
            }
        }


    }
}
