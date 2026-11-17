namespace PC.Models.Interfaces
{
    public interface IMetaData
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Value { get; set; }
    }
}