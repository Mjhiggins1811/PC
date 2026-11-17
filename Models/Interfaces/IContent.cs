namespace PC.Models.Interfaces
{

    public interface IContent<T>
    {
        public int Id { get; set; }
        public T Value { get; set; }
    }

}