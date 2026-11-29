using System.Diagnostics;
using MediaLibrary.Business.Items;

namespace MediaLibrary.Commands;

public class ScanCommandVideoItemExtensionMattroska : ScanCommandVideoItemExtension
{
  public override async Task<ScanCommandVideoItemExtensionPredicate?> InitialiseAsync(
    CancellationToken cancellationToken)
  {
    var status = await Process.RunAndCaptureTextAsync("mkvmerge", ["--version"]);
    if (status.ExitStatus.ExitCode == 0)
    {
      return new ScanCommandVideoItemExtensionPredicateMattroska();
    }
    return null;
  }

  public override Task<ScanCommandVideoItemExtendedInformation> GetExtendedInformation(
    VideoItem item, 
    CancellationToken cancellationToken)
  {
    throw new NotImplementedException();
  }
}
