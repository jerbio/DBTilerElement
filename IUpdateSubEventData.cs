using System;
using TilerElements;

namespace DBTilerElement
{
    /// <summary>
    /// Portable contract for the data needed to update a third-party (e.g. Google/Outlook) sub-event.
    /// Implemented by the web request DTO <c>EditCalEventModel</c> (TilerFront/Models) and, going forward,
    /// by provider-side update data in TilerIntegrations. Keeping this contract in DBTilerElement (instead
    /// of the web-only EditCalEventModel hierarchy) lets the consolidated
    /// <see cref="ThirdPartyCalendarControl"/> base class stay outside the web project.
    /// </summary>
    public interface IUpdateSubEventData
    {
        /// <summary>New name for the third-party event, if any change is requested.</summary>
        string EventName { get; }
        /// <summary>ID of the event on the third-party service.</summary>
        string ThirdPartyEventID { get; }
        /// <summary>New start time for the event, if provided.</summary>
        DateTimeOffset? getStart();
        /// <summary>New end time for the event, if provided.</summary>
        DateTimeOffset? getEnd();
        /// <summary>Requested RSVP update; <see cref="RsvpStatus.None"/> when no RSVP update is requested.</summary>
        RsvpStatus GetRsvpStatus();
    }
}