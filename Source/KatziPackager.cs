using System.IO.Compression;
using System.Runtime.Versioning;
using System.Security.Authentication;

namespace Katzi.Package;

public static class KatziPackager
{
    public static readonly string[] RequiredFiles = [
        "metadata",
        "files/"
    ];

    public static readonly string[] OptionalFiles = [
        "preinstall.sh",
        "postinstall.sh",
    ];

    public static KatziPackage Parse(string filePath)
    {
        return new(filePath);
    }

    /// <summary>
    /// Tries to create a .kpg from a directory.
    /// This fails if any unknown files are present or any required files are missing.
    /// Returns the path where the resulting .kpg got put or null on failure.
    /// </summary>
    public static string? Create(string directoryPath, string? outputPath = null)
    {
        if (!Directory.Exists(directoryPath))
            throw new DirectoryNotFoundException($"Couldn't find directory at '{directoryPath}'");

        if (GetUnknownFiles(directoryPath).Length > 0 ||
            GetMissingRequiredFiles(directoryPath).Length > 0)
            return null;


        string destination;

        if (outputPath != null)
        {
            if (outputPath.EndsWith(".kpg"))
                destination = outputPath;
            else
                destination = Path.Combine(outputPath, GetDirectoryName(directoryPath) + ".kpg");
        }
        else
        {
            destination = Path.Combine(Directory.GetParent(directoryPath)!.FullName, GetDirectoryName(directoryPath) + ".kpg");
        }

        ZipFile.CreateFromDirectory(directoryPath, destination);

        return destination;
    }

    public static PackageVerificationReport Verify(string directoryPath)
    {
        if (!(OperatingSystem.IsLinux() || OperatingSystem.IsFreeBSD()))
            throw new PlatformNotSupportedException("ANYTHING ELSE THAN LINUX OR BSD IS NOT SUPPORTED");

        string[] unknownFiles = GetUnknownFiles(directoryPath);
        string[] missingRequired = GetMissingRequiredFiles(directoryPath);
        string[] missingOptional = GetMissingOptionalFiles(directoryPath);

        List<string> criticalErrors = [];
        List<string> nonCriticalErrors = [];

        {
            string binFolderPath = Path.Combine(directoryPath, "files", "bin");
            if (Directory.Exists(binFolderPath))
            {
                criticalErrors.Add("Do not put files in /bin, use /usr/bin instead.");
            }
        }

        {
            string licenseFolderPath = Path.Combine(directoryPath, "files", "usr", "share", "licenses");
            if (!Directory.Exists(licenseFolderPath))
            {
                nonCriticalErrors.Add("No license file found in /usr/share/licenses.");
            }
            else
            {
                string[] entries = Directory.GetFileSystemEntries(licenseFolderPath);
                if (entries.Length > 1)
                {
                    criticalErrors.Add("There should only be one entry in /usr/share/licenses, being the directory containing the license for your application.");
                }

                foreach (string entry in entries)
                {
                    if (File.Exists(entry))
                    {
                        criticalErrors.Add("/usr/share/licenses should not contain any files. It should only contain the directory for your app containing the license");
                    }
                }
            }
        }

        {
            string binariesPath = Path.Combine(directoryPath, "usr", "bin");

            if (Directory.Exists(binariesPath))
            {
                const UnixFileMode anyExecute = UnixFileMode.UserExecute | UnixFileMode.GroupExecute | UnixFileMode.OtherExecute;

                foreach (string entry in Directory.GetFileSystemEntries(binariesPath))
                {
                    if (Directory.Exists(entry))
                    {
                        criticalErrors.Add("/usr/bin should not contain directories");
                        continue;
                    }

                    if ((File.GetUnixFileMode(entry) & anyExecute) == 0)
                    {
                        criticalErrors.Add($"/usr/bin/{entry} is not executable");
                    }
                }
            }
        }

        bool verified = (unknownFiles.Length == 0) && (missingRequired.Length == 0) && (criticalErrors.Count == 0);

        return new()
        {
            Verified = verified,

            UnknownFiles = unknownFiles,
            MissingRequired = missingRequired,
            MissingOptional = missingOptional,

            CriticalErrors = criticalErrors.ToArray(),
            NonCriticalErrors = nonCriticalErrors.ToArray(),
        };
    }

    /// <summary>
    /// Returns all unknown files
    /// </summary>
    private static string[] GetUnknownFiles(string directoryPath)
    {
        string[] entries = FormatEntries(directoryPath);

        string[] unknownFiles = [.. entries.Except(RequiredFiles.Concat(OptionalFiles))];

        if (unknownFiles.Length > 0)
            return unknownFiles;

        return [];
    }

    /// <summary>
    /// Returns all missing required files
    /// </summary>
    private static string[] GetMissingRequiredFiles(string directoryPath)
    {
        if (!Directory.Exists(directoryPath))
            throw new DirectoryNotFoundException($"Couldn't find directory at '{directoryPath}'");

        string[] entries = FormatEntries(directoryPath);

        string[] missingRequiredFiles = [.. RequiredFiles.Except(entries)];

        if (missingRequiredFiles.Length > 0)
            return missingRequiredFiles;

        return [];
    }

    /// <summary>
    /// Returns all missing optional files
    /// </summary>
    private static string[] GetMissingOptionalFiles(string directoryPath)
    {
        if (!Directory.Exists(directoryPath))
            throw new DirectoryNotFoundException($"Couldn't find directory at '{directoryPath}'");

        string[] entries = FormatEntries(directoryPath);

        string[] missingOptionalFiles = [.. OptionalFiles.Except(entries)];

        if (missingOptionalFiles.Length > 0)
            return missingOptionalFiles;

        return [];
    }

    private static string[] FormatEntries(string directoryPath)
    {
        return [.. Directory.GetFileSystemEntries(directoryPath).Select((s) =>
            {
                if (Directory.Exists(s))
                    return GetDirectoryName(s) + "/";

                return Path.GetFileName(s);
            })];
    }

    private static string GetDirectoryName(string directoryPath)
    {
        return directoryPath.TrimEnd('/')[(directoryPath.LastIndexOf("/") + 1)..directoryPath.Length];
    }
}
