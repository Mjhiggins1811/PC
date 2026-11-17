using System.Collections.Generic;

namespace PC.Models.Interfaces
{
    public interface ISecurityInfo
    {
        public bool HasSecurity { get; set; }
        public int SecurityLevel { get; set; }
        public int UserId { get; set; }
    }
}