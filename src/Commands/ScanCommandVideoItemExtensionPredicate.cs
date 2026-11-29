using MediaLibrary.Business.Items;

namespace MediaLibrary.Commands;

public abstract class ScanCommandVideoItemExtensionPredicate
{
  public abstract bool Match(
    VideoItem item);
}
