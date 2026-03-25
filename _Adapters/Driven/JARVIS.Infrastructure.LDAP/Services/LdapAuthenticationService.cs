using JARVIS.Infrastructure.LDAP.Config;
using JARVIS.Infrastructure.LDAP.Interfaces;
using System;
using System.Collections.Generic;
using System.DirectoryServices.AccountManagement;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JARVIS.Infrastructure.LDAP.Services
{
    public class LdapAuthenticationService : ILdapAuthenticationService
    {
        private readonly LdapSettings _settings;

        public LdapAuthenticationService(LdapSettings settings)
        {
            _settings = settings;
        }

        public bool Authenticate(string username, string password)
        {
            using (var context = new PrincipalContext(ContextType.Domain, _settings.Domain))
            {
                return context.ValidateCredentials(username, password);
            }
        }
    }
}
