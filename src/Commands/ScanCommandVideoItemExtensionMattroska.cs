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
      [JsonPropertyName("id")]
      public int Id { get; set; }

      [JsonPropertyName("type")]
      public string Type { get; set; }
    }

    [JsonPropertyName("tracks")]
    public Track[] Tracks { get; set; }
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
    }
    return new ScanCommandVideoItemExtendedInformation
    {
      AudioTracks = []
    };
  }
}
