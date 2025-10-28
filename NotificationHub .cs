using Microsoft.AspNet.SignalR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace InternshipMonitoringProject
{
    public class NotificationHub : Hub
    {
        public void SendNotification(string message)
        {
            Clients.All.displayNotification(message);
        }
    }
}