namespace MediaLibrary.Business.Items;

public abstract class VideoItem : Item<FilePath>
{
  public required AudioTrackItem[] AudioTracks
  {
    get; init;
  }
}

