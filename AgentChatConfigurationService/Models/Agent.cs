using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AgentChatConfigurationService.Models
{
    public class Agent
    {
        public string AgentCode { get; set; }
        public string Seniority { get; set; }
        public double Capacity { get; set; }
    }
}
