using System;

namespace Organizer
{
    public class EventItem
    {
        public DateTime Date { get; set; }        
        public TimeSpan StartTime { get; set; }  
        public TimeSpan EndTime { get; set; }    

        public string Title { get; set; }
        public string Description { get; set; }
    }
}
