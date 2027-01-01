using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Ombi.Api.External.ExternalApis.Lidarr.Models;

namespace Ombi.Core.Helpers
{
    /// <summary>
    /// Builds Ombi image-proxy URLs for covers/images stored locally in Lidarr.
    /// Only local "/MediaCover/" URLs belonging to items present in Lidarr's database are used;
    /// remote URLs (Cover Art Archive, Lidarr metadata cache, etc.) are never used.
    /// </summary>
    public static class LidarrImageHelper
    {
        private const string ProxyPathPrefix = "api/v2/search/lidarr/image";

        private static readonly Regex SafeFileNameRegex = new Regex(
            @"^[a-zA-Z0-9_-]{1,100}\.(jpg|png|gif)$",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Compiled,
            TimeSpan.FromSeconds(1));

        public static bool IsValidEntityType(string entityType)
        {
            return string.Equals(entityType, "artist", StringComparison.OrdinalIgnoreCase)
                   || string.Equals(entityType, "album", StringComparison.OrdinalIgnoreCase);
        }

        public static bool IsValidFileName(string fileName)
        {
            return !string.IsNullOrEmpty(fileName) && SafeFileNameRegex.IsMatch(fileName);
        }

        public static bool TryGetLocalFileName(string url, out string fileName)
        {
            fileName = null;
            if (string.IsNullOrEmpty(url) || !url.StartsWith("/MediaCover/", StringComparison.Ordinal))
            {
                return false;
            }

            var path = url;
            var queryIndex = path.IndexOfAny(new[] { '?', '#' });
            if (queryIndex >= 0)
            {
                path = path.Substring(0, queryIndex);
            }

            var lastSlash = path.LastIndexOf('/');
            if (lastSlash < 0 || lastSlash == path.Length - 1)
            {
                return false;
            }

            var candidate = path.Substring(lastSlash + 1);
            if (!IsValidFileName(candidate))
            {
                return false;
            }

            fileName = candidate;
            return true;
        }

        public static bool TryGetRemoteImageUrl(string url, out string safeUrl)
        {
            safeUrl = null;
            if (string.IsNullOrEmpty(url))
            {
                return false;
            }

            if (!Uri.TryCreate(url, UriKind.Absolute, out var uri))
            {
                return false;
            }

            if (!string.Equals(uri.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            if (!string.Equals(uri.Host, "images.lidarr.audio", StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            safeUrl = uri.ToString();
            return true;
        }

        public static string GetImageUrl(string entityType, int lidarrEntityId, IEnumerable<Image> images, params string[] coverTypes)
        {
            if (!IsValidEntityType(entityType) || images == null)
            {
                return null;
            }

            var normalizedType = entityType.ToLowerInvariant();
            if (lidarrEntityId > 0)
            {
                foreach (var image in EnumerateCandidates(images, coverTypes))
                {
                    if (TryGetLocalFileName(image?.url, out var fileName))
                    {
                        return $"{ProxyPathPrefix}/{normalizedType}/{lidarrEntityId}/{fileName}";
                    }
                }
            }

            // Fallback: only allow public images.lidarr.audio remote URLs (no Lidarr API key, no CAA).
            foreach (var image in EnumerateCandidates(images, coverTypes))
            {
                if (TryGetRemoteImageUrl(image?.remoteUrl, out var safeUrl))
                {
                    return safeUrl;
                }
            }

            return null;
        }

        public static string GetAlbumCoverUrl(int lidarrAlbumId, IEnumerable<Image> images, string remoteCover = null)
        {
            var localOrRemote = GetImageUrl("album", lidarrAlbumId, images, "cover")
                   ?? GetImageUrl("album", lidarrAlbumId, images);
            if (!string.IsNullOrEmpty(localOrRemote))
            {
                return localOrRemote;
            }

            if (TryGetRemoteImageUrl(remoteCover, out var safeRemoteCover))
            {
                return safeRemoteCover;
            }

            return null;
        }

        private static IEnumerable<Image> EnumerateCandidates(IEnumerable<Image> images, string[] coverTypes)
        {
            if (coverTypes == null || coverTypes.Length == 0)
            {
                return images;
            }

            var ordered = new List<Image>();
            foreach (var coverType in coverTypes)
            {
                foreach (var image in images)
                {
                    if (image != null && string.Equals(image.coverType, coverType, StringComparison.OrdinalIgnoreCase))
                    {
                        ordered.Add(image);
                    }
                }
            }
            return ordered;
        }
    }
}
