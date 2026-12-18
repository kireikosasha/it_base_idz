namespace Idz.Core.Files;

public interface ITextFileReader
{
    TextDocument Read(string path);
}
