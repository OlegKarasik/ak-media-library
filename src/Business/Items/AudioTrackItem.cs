using System.Diagnostics;

namespace MediaLibrary.Business.Items;

[DebuggerDisplay($"{{{nameof(Title)}}}")]
public class AudioTrackItem : Item, IComparable<AudioTrackItem>
{
  public required string Title
  {
    get; init;
  }

  public int CompareTo(AudioTrackItem? other)
  {
    if (other is null)
    {
      return 1;
    }
    return StringComparer.OrdinalIgnoreCase.Compare(this.Title, other.Title);
  }
}

