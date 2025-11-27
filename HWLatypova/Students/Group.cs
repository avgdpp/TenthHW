namespace HWLatypova.Students
{
    internal class Group
    {
        public string Name;
        public Guid Id;
        public List<Students> group;
        public Students students { set { group.Add(value); } }
        public Group(string name)
        {
            Name = name;
            group = new List<Students>();
            Id = Guid.NewGuid();
        }
    }
}
