
namespace JARVIS.Domain.Entities
{
   
    public class Employee 
    {

        public int EmployeeId { get; set; }
        /// <summary>
        /// Username: se extra la parte izquierda del email, ej: del email nombre.apellido@server.com, el username es nombre.apellido
        /// </summary>
        public string Username { get; set; }

        /// <summary>
        /// Email
        /// </summary>
        public string Email { get; set; }
        public string EmployeeName { get; set; }
        public string Surname { get; set; }
        public string Position { get; set; }
        public int RoleId { get; set; }
        public DateTime? DeletedAt { get; set; }

	}
}
