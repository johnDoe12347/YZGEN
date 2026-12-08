using CsvHelper.Configuration;

namespace MS_WEB.Shared
{
    public interface ICsvFile<T>
    {
        public string Name { get; }
        public T[] Body { get; }
        public ClassMap<T> ClassMap { get; }
        public bool HasHeader { get; }
    }
}
