namespace MS_WEB.Shared
{
    public interface ICsvFile
    {
        public string Name { get; }
        public ICsvRow Header { get; }
        public ICsvRow[] Body { get; }
        public bool HasHeader { get; }
    }

    public interface ICsvRow
    {
        public string[] Data => GetType().GetProperties()
            .Select(p => p.GetValue(this)?.ToString() ?? "")
            .ToArray();
    }
}
