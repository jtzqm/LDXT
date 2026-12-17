namespace WorkspaceManagement.Api.Dtos
{
    public class RoleMenuViewModel
    {
        public int MenuID { get; set; }
        public int MenuParentId { get; set; }
        public string MenuName { get; set; }
        public int RoleID { get; set; }
        public bool Chekced { get; set; }
    }
    public class RoleTreeNode
    {
        public int parentId { get; set; }
        public string icon { get; set; }
        public int id { get; set; }
        public string label { get; set; }
        public List<RoleTreeNode> children { get; set; }
    }
    public class RoleTreeViewModel
    {
        public List<RoleTreeNode> Nodes { get; set; }
        /// <summary>
        /// 已经存在的功能Id
        /// </summary>
        public List<int> ChedkedFuncs { get; set; }
    }
}
