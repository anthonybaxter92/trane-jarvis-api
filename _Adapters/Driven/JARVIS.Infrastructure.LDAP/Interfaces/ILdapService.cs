using JARVIS.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JARVIS.Infrastructure.LDAP.Interfaces
{
    public interface ILdapService
    {
        LdapEmployeeDTO? SearchUser(string username);
    }
}
