namespace HWLatypova.Students
{
    internal class Students
    {
        public string Name;
        public Guid Id;
        public List<Events> FavouriteEvents { get; }
        public uint Counter;
    }
}
