using System.ComponentModel.DataAnnotations.Schema;

namespace TransformersWebApp.Data
{
    [Table("Tech Specs")]
    public class TechSpec
    {
        public int ID { get; set; }
        public string Image { get; set; }
        public string Crop { get; set; }
        public float Strength { get; set; }
        public float Intelligence { get; set; }
        public float Speed { get; set; }
        public float Endurance { get; set; }
        public float Rank { get; set; }
        public float Courage { get; set; }
        public float Firepower { get; set; }
        public float Skill { get; set; }
    }
}
