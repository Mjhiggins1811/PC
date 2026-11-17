using System.Collections.Generic;

namespace PC.Models.Interfaces
{
    public interface IFolder
    {
        public int Id { get; }
        public string Name { get; set; }
        public List<IMetaData> MetaData { get; set; }
        public Resources.ResourceList Files { get; set; }
        public List<FolderTemplate<IFolder>> Folders { get; set; }
        public ISecurityInfo SecurityInfo { get; set; }
        public bool IsDrive { get; set; }
        public bool IsHidden { get; set; }
    }
}
