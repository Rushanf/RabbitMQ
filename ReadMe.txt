Current Project setup

Selected Team => TeamA
Selected Shift => Day

Chat Application => Api project
		    Receive Post request to 'http://localhost:#####/api/chat'
		    Actual code commented
		    Test code will create 50 messsage at once
	     	    Messages will be added to rabbitmq Queue
		    AgentChatConfigurationService will Receive messages and publish for 		    agents 

AgentChatConfigurationService => Receive Queued messages and redirect to Agennt based on 				 given criterias.

[JuniorAgent,MidLevelAgent,SeniorAgent,TeamLeadAgent] => Receive messages belongs to them.
							 Configured to keep connsuming for 8hrs							 			 (Not tested)
							 

ToDo:

Run all applications at once (Senior Agent not required for current setup => TeamA don't have Senior agents)
Send one Post message and the test code will create 50 requests.
The actual code is commented on for testing.
Open multiple agents. Then can see message distribution.
