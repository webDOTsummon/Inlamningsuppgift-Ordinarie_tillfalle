namespace Infrastructure.Interfaces;

public interface IFileService
{
    T? LoadFromFile<T>();
    bool SaveToFile<T>(T content);
}
