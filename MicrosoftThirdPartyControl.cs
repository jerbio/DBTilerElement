using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TilerElements;

namespace DBTilerElement
{
    public class MicrosoftThirdPartyControl : ThirdPartyCalendarControl
    {
        TilerUser _User;

        public MicrosoftThirdPartyControl(Dictionary<string, CalendarEvent> CalendarData, TilerUser user)
        {
            SelectedCalendarTool = ThirdPartyControl.CalendarTool.microsoft;
            IDToCalendarEvent = CalendarData;
            _User = user;
        }

        public MicrosoftThirdPartyControl(IEnumerable<CalendarEvent> CalendarData)
        {
            SelectedCalendarTool = ThirdPartyControl.CalendarTool.microsoft;
            IDToCalendarEvent = new Dictionary<string, CalendarEvent>();
            foreach (CalendarEvent calendarEvent in CalendarData)
            {
                if (!IDToCalendarEvent.ContainsKey(calendarEvent.getId))
                    IDToCalendarEvent.Add(calendarEvent.getId, calendarEvent);
            }
        }

        public override string AddAppointment(SubCalendarEvent ActiveSection, string NameOfParentCalendarEvent = "")
        {
            throw new NotImplementedException();
        }

        public override void DeleteAppointment(SubCalendarEvent ActiveSection, string NameOfParentCalendarEvent = "", string entryID = "")
        {
            throw new NotImplementedException();
        }

        public override CalendarEvent getThirdpartyCalendarEvent(ReferenceNow referenceNow)
        {
            if (ThirdpartyCalendarEventInfo == null)
            {
                ThirdpartyCalendarEventInfo = new MicrosoftCalendarEvent(IDToCalendarEvent.Values, _User, referenceNow);
            }
            var thirdPartyInfo = IDToCalendarEvent.Values
                .FirstOrDefault(o => o.ThirdPartyCalendarAuthentication != null)?
                .ThirdPartyCalendarAuthentication;
            ThirdpartyCalendarEventInfo.setThirdPartyAuthentication(thirdPartyInfo);
            if (thirdPartyInfo?.ThirdPartySchedule != null)
            {
                List<TilerEvent> allImports = new List<TilerEvent>(IDToCalendarEvent.Values);
                thirdPartyInfo.ThirdPartySchedule.AllTiles = allImports;
            }
            return ThirdpartyCalendarEventInfo;
        }

        public override TilerUser getUser()
        {
            return _User;
        }
    }
}
