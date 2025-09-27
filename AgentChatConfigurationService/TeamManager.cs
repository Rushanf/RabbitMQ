using AgentChatConfigurationService.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace AgentChatConfigurationService
{
    class TeamManager
    {
        public class TeamsManager
        {
            public List<Agent> teamA = new List<Agent>();
            public List<Agent> teamB = new List<Agent>();
            public List<Agent> teamC = new List<Agent>();
            public List<Agent> overFlow = new List<Agent>();

            public TeamsManager()
            {
                TeamA();
                TeamB();
                TeamC();
                OverfloeTeam();

            }
            private void TeamA()
            {
                teamA.Add(new Agent() { Seniority = "junior", Capacity = 0.4, AgentCode = "AJ1" });
                teamA.Add(new Agent() { Seniority = "midLevel", Capacity = 0.6, AgentCode = "AML1" });
                teamA.Add(new Agent() { Seniority = "midLevel", Capacity = 0.6, AgentCode = "AML2" });
                teamA.Add(new Agent() { Seniority = "teamLead", Capacity = 0.5, AgentCode = "ATL1" });
            }

            private void TeamB()
            {
                teamB.Add(new Agent() { Seniority = "junior", Capacity = 0.4, AgentCode = "AJ2" });
                teamB.Add(new Agent() { Seniority = "junior", Capacity = 0.4, AgentCode = "AJ3" });
                teamB.Add(new Agent() { Seniority = "midLevel", Capacity = 0.6, AgentCode = "AML3" });
                teamB.Add(new Agent() { Seniority = "senior", Capacity = 0.8, AgentCode = "ASR1" });
            }

            private void TeamC()
            {
                teamC.Add(new Agent() { Seniority = "midLevel", Capacity = 0.6, AgentCode = "AML4" });
                teamC.Add(new Agent() { Seniority = "midLevel", Capacity = 0.6, AgentCode = "AML5" });
            }

            private void OverfloeTeam()
            {
                overFlow.Add(new Agent() { Seniority = "junior", Capacity = 0.4, AgentCode = "AJ4" });
                overFlow.Add(new Agent() { Seniority = "junior", Capacity = 0.4, AgentCode = "AJ5" });
                overFlow.Add(new Agent() { Seniority = "junior", Capacity = 0.4, AgentCode = "AJ6" });
                overFlow.Add(new Agent() { Seniority = "junior", Capacity = 0.4, AgentCode = "AJ7" });
                overFlow.Add(new Agent() { Seniority = "junior", Capacity = 0.4, AgentCode = "AJ8" });
                overFlow.Add(new Agent() { Seniority = "junior", Capacity = 0.4, AgentCode = "AJ9" });
            }

            public List<Agent> GetTeam(int shift)
            {
                if (shift == (int)Shifts.dayShift)
                    return teamA;//teamB;
                else if (shift == (int)Shifts.nightShift)
                    return teamC;
                else
                    return overFlow;
            }
        }
    }
}
