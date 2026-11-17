using PC.Models.Interfaces;

namespace PC.Models
{
    public class Content<T> : IContent<T>
    {
        private int _id;
        private T _value;

        public int Id
        {
            get => _id;
            set => _id = value;
        }

        public T Value
        {
            get => _value;
            set => _value = value;
        }

        public Content(int id, T value)
        {
            _id = id;
            _value = value;
        }
    }
}