using System;
namespace BuildingLib
{
    public class Building
    {
        private static uint _number = 0;
        public uint CurNum = 0;
        private float _heigh;
        private uint _floorsCount;
        private uint _apartmentsCount;
        private uint _entrancesCount;
        internal Building()
        {
            _number += 1;
            CurNum = _number;
        }
        internal Building(float heigh)
        {
            _number += 1;
            CurNum = _number;
            _heigh = heigh;
        }
        internal Building(uint floorsCount, uint apartmentsCount)
        {
            _number += 1;
            CurNum = _number;
            _floorsCount = floorsCount;
            _apartmentsCount = apartmentsCount;
        }
        internal Building (float heigh, uint floorsCount, uint apartmentsCount, uint entrancesCount)
        {
            _number += 1;
            CurNum = _number;
            _floorsCount = floorsCount;
            _apartmentsCount = apartmentsCount;
            _heigh = heigh;
            _entrancesCount = entrancesCount;
        }
        internal Building(uint floorsCount)
        {
            _number += 1;
            CurNum = _number;
            _floorsCount = floorsCount;
        }
        public void WriteValues()
        {
            Console.WriteLine($"высота {_heigh}, колво этажей {_floorsCount}, колво квартри{_apartmentsCount}, колва подъездов{_entrancesCount}, номер здания{CurNum}");
        }
    }
}
