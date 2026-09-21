using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TilerElements;

namespace DBTilerElement
{
    /// <summary>
    /// How a source actually resolved a search, reported per source in the response and in
    /// logs (calendar event search rollout). A native-capable provider that reports
    /// <see cref="CalendarSearchMode.DefaultFilter"/> at runtime is a degradation that callers can
    /// see (the "silent native-search degradation" failure category), not a normal outcome.
    /// </summary>
    public enum CalendarSearchMode
    {
        /// <summary>
        /// The provider's server-side query was used (Google: Calendar API <c>Events.List.Q</c>;
        /// Microsoft: the Microsoft Search API, once adopted past spike S2-6).
        /// </summary>
        NativeQuery,

        /// <summary>
        /// In-memory name filtering over the provider's windowed event fetch. A visible,
        /// declared fallback for providers without a usable native search API — never silent.
        /// </summary>
        DefaultFilter
    }

    /// <summary>
    /// Portable search-request contract (the <see cref="IUpdateSubEventData"/> precedent): the web
    /// request's search data crosses into <see cref="ThirdPartyCalendarControl"/> without dragging
    /// web DTOs into DBTilerElement. The web layer implements it from its normalized, validated
    /// query (TilerFront's SearchEventsData).
    /// </summary>
    public interface ISearchEventsData
    {
        /// <summary>Trimmed, non-empty normalized query text (validated upstream).</summary>
        string SearchQuery { get; }

        /// <summary>
        /// Bounded raw provider fetch ceiling for the search (candidate bounding): Google passes it
        /// to <c>Events.List.MaxResults</c>; the default-filter fallback bounds its candidate list
        /// to this many events in provider fetch order before filtering.
        /// </summary>
        int MaxResults { get; }
    }

    /// <summary>
    /// One provider source's search outcome: the matched events (in the provider's fetch order)
    /// plus the query mode actually used, so the search service can populate the per-source
    /// <c>queryMode</c> without inferring it.
    /// </summary>
    public sealed class CalendarSearchResult
    {
        public CalendarSearchResult()
        {
            Events = new List<CalendarEvent>();
        }

        /// <summary>Matched events in provider fetch order (the selection order the per-source cap uses).</summary>
        public List<CalendarEvent> Events { get; set; }

        /// <summary>The query mode the source actually ran (native or default-filter).</summary>
        public CalendarSearchMode Mode { get; set; }

        /// <summary>
        /// Per-calendar fetches that FAILED while sibling calendars succeeded (a partial source
        /// failure), one sanitized typed failure per failed calendar. Empty (or null) when no
        /// per-calendar fetch failed. The source still contributes its surviving events — a partial
        /// failure is reported to the client as a <c>partial</c> source status (category/retryable of
        /// the first recorded failure + the failure count), never as a total source failure, and
        /// never swallowed into an empty "no matches" result. Raw provider exceptions stay the inner
        /// exceptions of these typed failures (logs only — their bodies never reach the response).
        /// </summary>
        public List<ThirdPartySearchException> PartialFailures { get; set; }
    }

    /// <summary>
    /// A typed search-provider failure carrying a sanitized category and a retryable hint.
    /// Provider search overrides throw this (instead of the raw provider exception, or of
    /// swallowing the failure into an empty result) so the dispatch can isolate the failed
    /// source and the search service can report it (category + retryable) in the envelope.
    /// The raw provider exception is preserved as <see cref="Exception.InnerException"/> for logs
    /// only — its body never reaches the response.
    /// </summary>
    public sealed class ThirdPartySearchException : Exception
    {
        /// <summary>Failed because the credential could not be read (no usable token / refresh failed / 401/403).</summary>
        public const string CategoryAuthentication = "authentication";

        /// <summary>Failed on a non-credential provider error (quota, 5xx, network, conversion).</summary>
        public const string CategoryProvider = "provider";

        /// <summary>The source did not finish within its per-source timeout (set by the dispatch, not the provider).</summary>
        public const string CategoryTimeout = "timeout";

        public ThirdPartySearchException(string category, bool retryable, string message)
            : base(message)
        {
            Category = category;
            Retryable = retryable;
        }

        public ThirdPartySearchException(string category, bool retryable, string message, Exception innerException)
            : base(message, innerException)
        {
            Category = category;
            Retryable = retryable;
        }

        /// <summary>One of <see cref="CategoryAuthentication"/>, <see cref="CategoryProvider"/>, <see cref="CategoryTimeout"/>.</summary>
        public string Category { get; private set; }

        /// <summary>Whether the client may retry this source (a credential that could not be refreshed is not retryable).</summary>
        public bool Retryable { get; private set; }
    }
}