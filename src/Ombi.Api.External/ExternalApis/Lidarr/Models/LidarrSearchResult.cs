namespace Ombi.Api.External.ExternalApis.Lidarr.Models
{
    /// <summary>
    /// Represents an item returned by Lidarr's unified search endpoint (/api/v1/search).
    /// Either <see cref="artist"/> or <see cref="album"/> will be populated.
    /// </summary>
    public class LidarrSearchResult
    {
        /// <summary>
        /// Sequential result index assigned by Lidarr. Do not use as the artist/album database id.
        /// </summary>
        public int id { get; set; }
        public string foreignId { get; set; }
        public ArtistResult artist { get; set; }
        public AlbumLookup album { get; set; }
    }
}
