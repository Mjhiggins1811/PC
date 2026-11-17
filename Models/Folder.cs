using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using PC.Models.Interfaces;
using PC.Utils;

namespace PC.Models
{
    public class Folder : IFolder
    {
        private int _id;
        private string _name;
        private List<IMetaData> _metaData = new List<IMetaData>();
        private Resources.ResourceList _files = new Resources.ResourceList();
        private List<FolderTemplate<IFolder>> _folders = new List<FolderTemplate<IFolder>>();
        private ISecurityInfo _securityInfo;
        private bool _isDrive = false;
        private bool _isHidden = false;

        public int Id
        {
            get => _id;
        }

        public string Name
        {
            get => _name;
            set => _name = value;
        }

        public List<IMetaData> MetaData
        {
            get => _metaData;
            set => _metaData = value;
        }

        public Resources.ResourceList Files
        {
            get => _files;
            set => _files = value;
        }
        
        public List<FolderTemplate<IFolder>> Folders
        {
            get => _folders;
            set => _folders = value;
        }

        public ISecurityInfo SecurityInfo
        {
            get => _securityInfo;
            set => _securityInfo = value;
        }

        public bool IsDrive
        {
            get => _isDrive;
            set => _isDrive = value;
        }
        
        public bool IsHidden
        {
            get => _isHidden;
            set => _isHidden = value;
        }

        public Folder(int id, string name)
        {
            _id = id;
            _name = name;
        }
    }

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
            DataAccessor dataAccessor = new DataAccessor(databaseString);
            return (T)dataAccessor.GetFolderById(Id);
        }
    }
}