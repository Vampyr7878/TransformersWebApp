using System;

namespace TransformersWebApp.Data
{
    public enum FigureType
    {
        Normal = 0,
        Combienr = 1,
        Headmaster = 2
    }

    public class Figure
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public string Subname { get; set; }
        public int Faction { get; set; }
        public int Toyline { get; set; }
        public int Year { get; set; }
        public FigureType Type { get; set; }
    }
}
