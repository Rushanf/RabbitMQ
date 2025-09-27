using AgentChatConfigurationService.Models;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using static AgentChatConfigurationService.TeamManager;

namespace AgentChatConfigurationService
{
    class Program
    {
        Queue<string> chatQueue = new Queue<string>();
        DateTime timeToOff;
        static void Main(string[] args)
        {            
            var program = new Program();
            program.timeToOff = DateTime.Now.AddHours(8);//logout time           
            program.ReceiveAllChats("chat_queue");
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
                    chatQueue.Enqueue(message);
                    Console.WriteLine(" chatQueue Length. " + chatQueue.Count);
                    Console.WriteLine(" [x] Received {0}", message);
                    Console.WriteLine(" [x] Done");

                    channel.BasicAck(deliveryTag: ea.DeliveryTag, multiple: false);

                    if(closingTag != "" && DateTime.Now > timeToOff)
                        channel.BasicCancel(closingTag);//Cancel the consume of the queue
                };
                Dictionary<String, Object> args = new Dictionary<String, Object>();
                args.Add("x-priority", 10);
                closingTag = channel.BasicConsume(queue: queueName,
                                     autoAck: false,
                                     consumerTag: "",
                                     arguments: args,
                                     consumer: consumer);


                Console.WriteLine(" chatQueue Length." + chatQueue.Count);
                Console.WriteLine(" Press [enter] to exit.");

                while (true)
                {
                    TriggerTimely();
                    Thread.Sleep(1000 * 2);
                }

                Console.ReadLine();
            }
        }

        private void TriggerTimely()
        {
            var shift = (int)Shifts.dayShift;//Set Day Shift
            TeamsManager teamManager = new TeamsManager();
            var team = teamManager.GetTeam(shift);
            var teamCapacity = TeamCapacity(team) * 1.5;

            var queSize = chatQueue.Count;

            if (queSize >= teamCapacity && (int)Shifts.dayShift == shift)//Kick in overflow team
            {
                Console.WriteLine("========== Kick in overflow team ===============");
                var overflow = teamManager.GetTeam((int)Shifts.overflow);
                team.AddRange(overflow);
                //teamCapacity += TeamCapacity(overflow) * 1.5;
            }

            ScheduleForAgents(team);
        }

        private void ScheduleForAgents(List<Agent> team)
        {
            double juniorCapacity = 0;
            double midLevelCapacity = 0;
            double seniorCapacity = 0;
            double teamLeadCapacity = 0;

            //get juniors
            foreach (var agent in team)
            {
                if (agent.Seniority == "junior")
                {
                    juniorCapacity += (agent.Capacity * 10);
                }
                if (agent.Seniority == "midLevel")
                {
                    midLevelCapacity += (agent.Capacity * 10);
                }
                if (agent.Seniority == "senior")
                {
                    seniorCapacity += (agent.Capacity * 10);
                }
                if (agent.Seniority == "teamLead")
                {
                    teamLeadCapacity += (agent.Capacity * 10);
                }
            }

            if (chatQueue.Count > 0 && juniorCapacity > 0)
                PublishToAgents(juniorCapacity, "junior", 0);
            if (chatQueue.Count > 0 && midLevelCapacity > 0)
                PublishToAgents(midLevelCapacity, "midLevel", 0);
            if (chatQueue.Count > 0 && seniorCapacity > 0)
                PublishToAgents(seniorCapacity, "senior", 1);
            if (chatQueue.Count > 0 && teamLeadCapacity > 0)
                PublishToAgents(teamLeadCapacity, "teamLead",0);


        }

        private void PublishToAgents(double Capacity, string seniority, int priority)
        {
            MessagePublisher messagePublisher = new MessagePublisher();
            for (int x = 0; x < Capacity; x++)
            {
                if (chatQueue.Count == 0)
                    return;

                messagePublisher.AddToQueue(seniority + "_queue", chatQueue.Dequeue() + " " + seniority  , priority);                
            }
        }


        private double TeamCapacity(List<Agent> team)
        {
            double capacity = 0.0;
            team.ForEach(x =>
            {
                capacity += x.Capacity * 10;
            });
            return capacity;
        }
    }
}
