using System;
using System.Globalization;

namespace HWLatypova.People
{
    internal class People
    {
        public string Name;
        public List<string> HobbyList;
        public People(string name, List<string> hobbyList) 
        {
            Name = name;
            HobbyList = hobbyList;
        }
        public event Action<People, string> OnEvent;
        public void Cheker(string hobby)
        {
            if (HobbyList.IndexOf(hobby) != -1)
            {
                OnEvent?.Invoke(this, hobby);
            }
        }
    }
}
