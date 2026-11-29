using MediaLibrary.Business.Items;

namespace MediaLibrary.Commands;

public class ScanCommandVideoItemExtendedInformation
{
  public required AudioTrackItem[] AudioTracks { get; init; }
}
