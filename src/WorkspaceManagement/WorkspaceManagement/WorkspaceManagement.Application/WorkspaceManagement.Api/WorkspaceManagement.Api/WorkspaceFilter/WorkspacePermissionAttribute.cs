namespace WorkspaceManagement.Api.WorkspaceFilter
{
    public class WorkspacePermissionAttribute : Attribute
    {
        public WorkspacePermissionAttribute(int permission)
        {
            PermissionId=permission;    
        }
        public WorkspacePermissionAttribute()
        {

        }
        public int PermissionId { get; set; }
    }
}
