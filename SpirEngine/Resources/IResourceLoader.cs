namespace SpirEngine.Resources;

internal interface IResourceLoader<T>
{
    IEnumerable<T> Load(IEnumerable<string> paths);
}
