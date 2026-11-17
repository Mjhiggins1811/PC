using System.Collections.Generic;

namespace PC.Models.Interfaces
{
    public interface IUser
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public int AccessLevel { get; set; } 
    }
}