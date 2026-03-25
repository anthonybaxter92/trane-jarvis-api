using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JARVIS.Infrastructure.LDAP.Exceptions
{
    public class LdapException : Exception
    {
        public LdapException(string message) : base(message) { }
        public LdapException(string message, Exception inner) : base(message, inner) { }
    }
}
