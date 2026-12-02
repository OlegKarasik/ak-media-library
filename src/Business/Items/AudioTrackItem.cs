using System.Diagnostics;

namespace MediaLibrary.Business.Items;

[DebuggerDisplay($"{{{nameof(Title)}}}")]
public class AudioTrackItem : Item, IComparable<AudioTrackItem>
{
  public required ulong Id
  {
    get; init;
  }

  public required ulong Position
  {
    get; init;
  }

  public required string Title
  {
    get; init;
  }

  public required string Language
  {
    get; init;
  }

  public int CompareTo(AudioTrackItem? other)
  {
    if (other is null)
    {
      return 1;
    }

    var result = this.Position.CompareTo(other.Position);
    if (result == 0)
    {
      result = StringComparer.OrdinalIgnoreCase.Compare(this.Title, other.Title);
    }

    return result;
  }
}

