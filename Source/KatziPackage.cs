using System.IO.Compression;
using System.Text;

namespace Katzi.Package;

public class KatziPackage : IDisposable
{
    public readonly Metadata Metadata;
    public readonly byte[] Logo;
    public DirectoryInfo Files;

    public readonly string? PreInstallScript;
    public readonly string? PostInstallScript;

    public readonly string TemporaryFilePath;

    /// <summary>
    /// Creating an instance of this class will extract the contents of the .kpg into /tmp 
    /// and provide access to it as long as the instance is alive
    /// </summary>
    public KatziPackage(string filePath) : this(File.OpenRead(filePath), Path.GetFileNameWithoutExtension(filePath))
    {
        if (!File.Exists(filePath))
            throw new FileNotFoundException($"KatziPackage at '{filePath}' could not be found");
    }


    /// <summary>
    /// Creating an instance of this class will extract the contents of the .kpg into /tmp 
    /// and provide access to it as long as the instance is alive
    /// </summary>
    public KatziPackage(Stream stream, string packageName)
    {
        TemporaryFilePath = Path.Combine("/tmp", $"kpm-temp-{packageName}");

        if (!Directory.Exists(TemporaryFilePath))
            Directory.CreateDirectory(TemporaryFilePath);

        using (stream)
        using (ZipArchive archive = new(stream))
        {
            archive.ExtractToDirectory(TemporaryFilePath);
        }

        Logo = GetLogo();
        Metadata = new(File.ReadAllText(Path.Combine(TemporaryFilePath, "metadata")));
        Files = new(Path.Combine(TemporaryFilePath, "files"));

        string preinstallPath = Path.Combine(TemporaryFilePath, "preinstall.sh");
        if (File.Exists(preinstallPath))
            PreInstallScript = File.ReadAllText(preinstallPath);

        string postinstallPath = Path.Combine(TemporaryFilePath, "postinstall.sh");
        if (File.Exists(postinstallPath))
            PostInstallScript = File.ReadAllText(postinstallPath);
    }

    private byte[] GetLogo()
    {
        string logoPath = "";
        foreach (string file in Directory.GetFiles(TemporaryFilePath))
        {
            if (Path.GetFileName(file).StartsWith("logo"))
            {
                logoPath = file;
                break;
            }
        }

        if (logoPath == string.Empty)
        {
            throw new FileNotFoundException("Failed to find logo in .kpg");
        }

        return File.ReadAllBytes(logoPath);
    }


    ~KatziPackage()
    {
        Dispose();
    }

    public void Dispose()
    {
        if (Directory.Exists(TemporaryFilePath))
            Directory.Delete(TemporaryFilePath, true);
    }
}
