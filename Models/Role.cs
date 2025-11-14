using System.ComponentModel.DataAnnotations;

namespace ToDoApp.Api.Models
{
    public class Role
    {
        [Key] 
        public int RoleID { get; set; }

        public string RoleName { get; set; }
    }
}