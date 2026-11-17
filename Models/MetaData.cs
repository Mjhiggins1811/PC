using PC.Models.Interfaces;

namespace PC.Models
{
    public class MetaData : IMetaData
    {
        private int _id;
        private string _name;
        private string _value;

        public int Id
        {
            get => _id;
            set => _id = value;
        }

        public string Name
        {
            get => _name;
            set => _name = value;
        }

        public string Value
        {
            get => _value;
            set => _value = value;
        }

    }
}