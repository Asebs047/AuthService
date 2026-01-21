namespace AuthService2024047.Application.Interfaces;

public interface IFileData
{
    byte [] data { get; }
    string ContentType { get; }
    string FileName { get; }
    long Size { get; }
}