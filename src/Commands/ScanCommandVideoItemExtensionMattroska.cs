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

        [JsonPropertyName("number")]
        public ulong Position { get; set; }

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
            .Where(i => string.Equals(i.Type, "audio", StringComparison.OrdinalIgnoreCase))
            .Select(
              i => new AudioTrackItem
              {
                Id = i.Properties.Id,
                Position = i.Properties.Position,
                Title = i.Properties.Name,
                Language = i.Properties.Language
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
      if (string.IsNullOrWhiteSpace(track.Properties.Name))
      {
        track.Properties.Name = "Undefined";
      }
      if (string.IsNullOrWhiteSpace(track.Properties.Language))
      {
        track.Properties.Language = "und";
      }
    }
  }
}
