using MediaLibrary.Business.Items;

namespace MediaLibrary.Commands;

public abstract class ScanCommandVideoItemExtension
{
  public abstract Task<ScanCommandVideoItemExtensionPredicate?> InitialiseAsync(
    CancellationToken cancellationToken);

  public abstract Task<ScanCommandVideoItemExtendedInformation> GetExtendedInformation(
    VideoItem item,
    CancellationToken cancellationToken);
}
