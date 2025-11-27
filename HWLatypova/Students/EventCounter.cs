namespace HWLatypova.Students
{
    internal class EventCounter
    {
        public Events Type;
        public uint Membercount;
        public List<Students> Members;
        public EventCounter(Events type, uint memberCount)
        {
            Type = type;
            Membercount = memberCount;
        }
    }
}
