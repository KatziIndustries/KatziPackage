using Katzi.Package;

internal static class Program
{
    public static void Main(string[] args)
    {
        //string katzipackage =
        //"""
        //Name: Aaron
        //Version: 1.0
        //""";

        PackageVerificationReport report = KatziPackager.Verify("/home/katzi/KatziPackage2-1.0.0:noarch");

        foreach (string error in report.CriticalErrors)
        {
            Console.WriteLine(error);
        }

        foreach (string error in report.NonCriticalErrors)
        {
            Console.WriteLine(error);
        }


        //FileStream fileStream = new("/home/katzi/KatziPackage.kpg", FileMode.Open);
        //KatziPackage katziPackage = new(fileStream, "KatziPackage");

        //Console.WriteLine($"Name: {katziPackage.Metadata.Name}");
        //Console.WriteLine($"Description: {katziPackage.Metadata.Description}");
        //Console.WriteLine($"Version: {katziPackage.Metadata.Version}");
        //Console.WriteLine($"Type: {katziPackage.Metadata.Type}");
        //Console.WriteLine($"Url: {katziPackage.Metadata.Url}");

        //if (katziPackage.Metadata.Dependencies.Length > 0)
        //{
        //Console.WriteLine("Dependencies:");
        //foreach (string dependency in katziPackage.Metadata.Dependencies)
        //Console.WriteLine($"- {dependency}");
        //}
        //else Console.WriteLine("Package has no dependencies");

        //Console.WriteLine("Files:");
        //foreach (var file in katziPackage.Files.EnumerateFileSystemInfos())
        //{
        //Console.WriteLine($"- {file.FullName}");
        //}
    }
}
