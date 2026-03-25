using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JARVIS.Application.UseCases.Notification.Behaviours
{
    public interface INotificationFormattingBehaviour
    {
        Task<string> Execute(string data);
    }
}
