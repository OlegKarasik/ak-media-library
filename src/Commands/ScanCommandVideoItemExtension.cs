using MediaLibrary.Business.Items;

namespace MediaLibrary.Commands;

public abstract class ScanCommandVideoItemExtension : ScanCommandItemExtension
{
  public abstract Task<ScanCommandVideoItemExtensionPredicate?> InitialiseAsync(
    CancellationToken cancellationToken);

  public abstract Task<ScanCommandVideoItemExtendedInformation> GetExtendedInformationAsync(
    VideoItem item,
    CancellationToken cancellationToken);
}
