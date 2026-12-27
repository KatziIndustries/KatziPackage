# KatziPackage

A simple library for creating and verifying and stuff .kpg (KatziPackage) files

# Usage
```csharp
using Katzi.Package;

// To extract information out of a package
KatziPackage katziPackage = new(file path or stream);

// Don't forget to dispose of the katzipackage
katziPackage.Dispose();

// To create a package
KatziPackager.Create("source directory", "output path");

// Verifying package integrity
PackageVerificationReport report = KatziPackager.Verify("package path");
```

# Including in your project
```
dotnet add package KatziPackage
```
