using ChatApplication.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;


namespace ChatApplication.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChatController : ControllerBase
    {

        // POST api/<ChatController>
        [HttpPost]
        public IActionResult Post([FromBody] string message)
        {
            MessagePublisher messagePublisher = new MessagePublisher();

            var queueName = "chat_queue";
            var shift = (int)Shifts.dayShift;//Set Day Shift
            TeamsManager teamManager = new TeamsManager();
            var team = teamManager.GetTeam(shift);
            var teamCapacity = TeamCapacity(team) * 1.5;

           

            //This Code segment is for testing
            teamCapacity = 50;// Test for overflow Team
            for (int x = 0; x < teamCapacity; x++)
            {
                messagePublisher.AddToQueue(queueName, message + " " + x, 0);
            }


            //*******Following Code segment for getting data from API**********///

            //var queSize = messagePublisher.GetMessageCount(queueName);//get the queue size

            //if (queSize >= teamCapacity && (int)Shifts.dayShift == shift)//Kick in overflow team
            //{
            //    var overflow = teamManager.GetTeam((int)Shifts.overflow);
            //    team.AddRange(overflow);
            //    teamCapacity += TeamCapacity(overflow) * 1.5;
            //}

            //if (queSize < teamCapacity)
            //{
            //    messagePublisher.AddToQueue(queueName, message, 0);
            //}
            //else
            //{
            //    return StatusCode(StatusCodes.Status406NotAcceptable);
            //}


            return StatusCode(StatusCodes.Status200OK, message);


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
