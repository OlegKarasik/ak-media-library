using MediaLibrary.Business.Items;

namespace MediaLibrary.Commands;

public class ScanCommandVideoItemExtensionPredicateMattroska : ScanCommandVideoItemExtensionPredicate
{
  public override bool Match(
    VideoItem item)
  {
    return string.Equals(item.Path.Extension, ".mkv", StringComparison.OrdinalIgnoreCase);
  }
}

