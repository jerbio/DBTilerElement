using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TilerElements;




namespace DBTilerElement
{
    /// <summary>
    /// Base class for all third-party calendar controls (Google, Outlook, ...).
    ///
    /// Consolidated from the former <c>DBTilerElement.ThirdPartyCalendarControl</c>
    /// (push: create/delete appointments against a third-party calendar) and the former
    /// <c>TilerFront.ThirdPartyTilerEventControl</c> (pull: read/update tiler sub-events
    /// from a third-party calendar), so a single control hierarchy can be reused outside
    /// the web project (e.g. TilerIntegrations).
    ///
    /// Providers that do not support a given capability keep the safe default
    /// (NotImplementedException / null / empty), so push-only providers (Outlook local
    /// tooling, Google push control) and pull-only providers (Google/Microsoft tiler
    /// event controls) can both derive from this class.
    /// </summary>
    public class ThirdPartyCalendarControl
    {
        protected ThirdPartyControl.CalendarTool SelectedCalendarTool;
        protected Dictionary<string, CalendarEvent> IDToCalendarEvent = new Dictionary<string, CalendarEvent>();
        protected ThirdPartyCalendarEvent ThirdpartyCalendarEventInfo;

        protected ThirdPartyCalendarControl()
        {}

        // ---------- push: create / delete appointments on the third-party calendar ----------
        public virtual void DeleteAppointment(SubCalendarEvent ActiveSection, string NameOfParentCalendarEvent="", string entryID="")
        {
            throw new NotImplementedException();
        }
        public virtual string AddAppointment(SubCalendarEvent ActiveSection, string NameOfParentCalendarEvent = "")
        {
            throw new NotImplementedException();
        }

        public virtual Dictionary<string, CalendarEvent> getAllCalendarEvents()
        {
            return IDToCalendarEvent.ToDictionary(obj => obj.Key, obj => obj.Value);
        }

        public virtual CalendarEvent getThirdpartyCalendarEvent(ReferenceNow referenceNow)
        {
            return null;
        }

        public virtual TilerUser getUser()
        {
            return null;
        }

        // ---------- pull: tiler sub-event operations against the third-party calendar ----------
        public virtual Task<CalendarEvent> GetSubEvent(string eventId, ReferenceNow referenceNow, string UserID, EventID AuthenticationID)
        {
            throw new NotImplementedException();
        }

        public virtual Task<bool> UpdateSubEvent(IUpdateSubEventData editSubEventData)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Creates a new event on the third-party calendar for a new tiler tile and returns
        /// the created event's third-party ID (the value the caller later passes as
        /// ThirdPartyEventID for update/delete). Google implements this via Calendar
        /// Events.Insert (P5-4); providers that do not support create keep the safe
        /// default (Microsoft is P5-8).
        /// </summary>
        public virtual Task<string> CreateSubEvent(IUpdateSubEventData createEventData)
        {
            throw new NotImplementedException();
        }

        public virtual Task DeleteSubEvents(IEnumerable<string> eventIds)
        {
            throw new NotImplementedException();
        }

        public virtual Task<List<CalendarEvent>> GetCalendarEvents(TimeLine calculationTimeLine, bool retrieveGoogleLocation, ReferenceNow referenceNow, HashSet<string> excludedIds = null, uint calIndex = 0, bool onlyConfirmedAndAcceptedEvents = true)
        {
            throw new NotImplementedException();
        }
    }
}
