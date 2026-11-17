using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data.Common;
using System.Diagnostics.Metrics;
using PC.Models.Interfaces;

namespace PC.Models
{
    public class File<T> : IFile<T>
    {
        private int _id;
        private string _name;
        private string _extension;
        private int _typeId;
        private string _typeName;
        private IContent<T> _content = null;
        private ISecurityInfo _securityInfo = null;
        private List<IMetaData> _metaData = null;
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

        public string Extension
        {
            get => _extension;
            set => _extension = value;
        }

        public int TypeId
        {
            get => _typeId;
            set => _typeId = value;
        }

        public string TypeName
        {
            get => _typeName;
            set => _typeName = value;
        }

        public IContent<T> Content
        {
            get => _content;
            set => _content = value;
        }

        public ISecurityInfo SecurityInfo
        {
            get => _securityInfo;
            set => _securityInfo = value;
        }

        public List<IMetaData> MetaData
        {
            get => _metaData;
            set => _metaData = value;
        }
        public bool IsHidden
        {
            get => _isHidden;
            set => _isHidden = value;
        }

        public File(int id, string name, string extension, int typeId, string typeName)
        {
            _id = id;
            _typeId = typeId;
            _name = name;
            _extension = extension;
            _typeName = typeName;
        }
    }
}