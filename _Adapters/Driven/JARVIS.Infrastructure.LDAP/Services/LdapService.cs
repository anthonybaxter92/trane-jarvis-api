using JARVIS.Infrastructure.LDAP.Config;
using JARVIS.Infrastructure.LDAP.Interfaces;
using JARVIS.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.DirectoryServices.AccountManagement;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JARVIS.Infrastructure.LDAP.Services
{
    public class LdapService : ILdapService
    {
        private readonly LdapSettings _settings;

        public LdapService(LdapSettings settings)
        {
            _settings = settings;
        }

        public LdapEmployeeDTO? SearchUser(string username)
        {
            using (var context = new PrincipalContext(ContextType.Domain, _settings.Domain))
            {
                using (var user = UserPrincipal.FindByIdentity(context, username))
                {
                    if (user == null) return null;

                    return new LdapEmployeeDTO
                    {
                        Username = user.SamAccountName,
                        Email = user.EmailAddress,
                        DisplayName = user.DisplayName
                    };
                }
            }
        }
    }
}
