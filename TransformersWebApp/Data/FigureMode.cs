using System.ComponentModel.DataAnnotations.Schema;

namespace TransformersWebApp.Data
{
    [Table("Figure Modes")]
    public class FigureMode
    {
        public int ID { get; set; }
        public int Figure { get; set; }
        public int Mode { get; set; }
    }
}
