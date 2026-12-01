using System.Diagnostics;
using System.Text.Json;
using System.Text.Json.Serialization;
using MediaLibrary.Business.Items;

namespace MediaLibrary.Commands;

public class ScanCommandVideoItemExtensionMattroska : ScanCommandVideoItemExtension
{
  public class MattroskaInformation
  {
    public class Track
    {
      public class TrackProperties
      {
        [JsonPropertyName("uid")]
        public ulong Id { get; set; }

        [JsonPropertyName("track_name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("language")]
        public string Language { get; set; } = string.Empty;
      }

      [JsonPropertyName("properties")]
      public required TrackProperties Properties { get; set; } = new();

      [JsonPropertyName("type")]
      public required string Type { get; set; }
    }

    [JsonPropertyName("tracks")]
    public Track[] Tracks { get; set; } = [];
  }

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

  public override async Task<ScanCommandVideoItemExtendedInformation> GetExtendedInformationAsync(
    VideoItem item, 
    CancellationToken cancellationToken)
  {
    var status = await Process.RunAndCaptureTextAsync("mkvmerge", ["-J", item.Path.Value]);
    if (status.ExitStatus.ExitCode == 0)
    {
      var information = JsonSerializer.Deserialize<MattroskaInformation>(status.StandardOutput);
      if (information is not null)
      {
        this.ComplimentInformation(information);
        return new ScanCommandVideoItemExtendedInformation
        {
          AudioTracks = information.Tracks
            .Select(
              i => new AudioTrackItem
              {
                Title = i.Properties.Name
              })
            .ToArray()
        };
      }
    }
    return new ScanCommandVideoItemExtendedInformation
    {
      AudioTracks = []
    };
  }

  private void ComplimentInformation(
    MattroskaInformation information)
  {
    foreach (var track in information.Tracks)
    {
      if (string.Equals(track.Type, "video", StringComparison.OrdinalIgnoreCase))
      {
        track.Properties.Name = "Video";
      }
      if (track.Properties.Name is null)
      {
        track.Properties.Name = "Undefined";
      }
      if (track.Properties.Language is null)
      {
        track.Properties.Language = "und";
      }
    }
  }
}
