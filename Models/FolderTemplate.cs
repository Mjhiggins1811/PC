using PC.Models.Interfaces;
using PC.Utils;

namespace PC.Models
{
    public class FolderTemplate<T> where T: IFolder
    {
        private string _name;
        private int _id;
        private bool _isHidden;

        public string Name
        {
            get => _name;
            set => _name = value;
        }
        public int Id
        {
            get => _id;
        }
        public bool IsHidden
        {
            get => _isHidden;
            set => _isHidden = value;
        }

        public FolderTemplate(int id, string name, bool hidden)
        {
            _id = id;
            _name = name;
            _isHidden = hidden;
        }

        public T GetFolder(string databaseString)
        {
            DataReader dataAccessor = new DataReader(databaseString);
            return (T)dataAccessor.GetFolderById(Id);
        }
    }
}