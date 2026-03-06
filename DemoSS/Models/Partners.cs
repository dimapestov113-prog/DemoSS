using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DemoSS.Models
{
    public class Partners
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [DisplayName("Id")]
        public int Id { get; set; }

        [DisplayName("Название")]
        public string Name { get; set; }

        [DisplayName("Тип")]
        public string Type { get; set; }

        [DisplayName("Директор")]
        public string Director { get; set; }

        [DisplayName("Телефон")]
        public string Phone { get; set; }

        [DisplayName("Рейтинг")]
        public int Rating { get; set; }

        [DisplayName("Всего потрачено")]
        public decimal TotalSpent { get; set; }

        [DisplayName("Скидка")]
        public int Discount { get; set; }
    }
}