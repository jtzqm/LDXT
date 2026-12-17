namespace WorkspaceManagement.Api.Dtos
{
    public class RuoYiMenus
    {
        public int MenuId { get; set; }
        public string Name { get; set; }
        // public bool AlawyShow { get; set; }
        public string Component { get; set; }
        // public bool  Hidden { get; set; }
        public MetaData Meta { get; set; }
        public string Path { get; set; }
        public string Redirect { get; set; }
        public List<RuoYiMenus> Children { get; set; }
    }
    public class MetaData
    {
        public string Title { get; set; }
        public string Icon { get; set; }
        public string Link { get; set; }
        public bool NoCache { get; set; }
    }
}
