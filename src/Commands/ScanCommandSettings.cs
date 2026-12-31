using System.ComponentModel;
using MediaLibrary.Business;
using Spectre.Console;
using Spectre.Console.Cli;

namespace MediaLibrary.Commands;

public class ScanCommandSettings : CommandSettings
{
  [CommandOption("-l|--library")]
  public required DirectoryPath Library
  {
    get; set; 
  }

  [CommandOption("--dry-run")]
  [Description("Scan the library and show the results without writing the index.")]
  [DefaultValue(false)]
  public bool DryRun
  {
    get; set;
  }

  public override ValidationResult Validate()
  {
    this.Library ??= new DirectoryPath(Environment.CurrentDirectory);

    if (!Directory.Exists(this.Library.Value))
    {
      return ValidationResult.Error(
        $"Directory \"{this.Library}\" doesn't exist, please ensure directory exists");
    }

    return base.Validate();
  }
}
