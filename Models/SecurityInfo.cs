using Godot;
using PC.Models.Interfaces;

namespace PC.Models
{
    public class SecurityInfo : ISecurityInfo
    {
        private bool _hasSecurity;
        private int _securityLevel;
        private int _userId;

        public bool HasSecurity
        {
            get => _hasSecurity;
            set => _hasSecurity = value;
        }

        public int SecurityLevel
        {
            get => _securityLevel;
            set => _securityLevel = value;
        }
        public int UserId 
        { 
            get => _userId; 
            set => _userId = value; 
        }
    }
}