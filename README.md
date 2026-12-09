# KatziPackage

A simple library for creating and verifying and stuff .kpg (KatziPackage) files

# Usage
```
using Katzi.Package;

// To extract information out of a package
KatziPackage katziPackage = new(file path or stream);

// Don't forget to dispose of the katzipackage
katziPackage.Dispose();

// To create a package
KatziPackager.Create("source directory", "output path");

// Verifying package integrity
// Get all unrecognized files
KatziPackager.GetUnknownFiles("directory");

// Get missing required files lol
KatziPackager.GetMissingRequiredFiles("directory");

// Get missing optional files
KatziPackager.GetMissingOptionalFiles("directory");
```

# Including in your project
```
dotnet add package KatziPackage
```
