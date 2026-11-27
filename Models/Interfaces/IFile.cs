using System;
using System.Collections.Generic;

namespace PC.Models.Interfaces
{   
    public interface IFileTemplate
    {
        public int Id { get; }
        public string Name { get; set; }
        public string Extension { get; set; }
        public int TypeId { get; set; }
        public string TypeName { get; set; }
        public bool IsHidden { get; set; }
    }

    public interface IFile<T> : IFileTemplate
    {
        public IContent<T> Content { get; set; }
        public ISecurityInfo SecurityInfo { get; set; }
        public List<IMetaData> MetaData { get; set; }
    }
}