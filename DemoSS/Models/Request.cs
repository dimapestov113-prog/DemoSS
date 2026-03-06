using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DemoSS.Models
{
    public class Request
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [DisplayName("Id")]
        public int Id { get; set; }

        [DisplayName("ID Менеджера")]
        public int ManagerId { get; set; }

        [DisplayName("ID Партнера")]
        public int PartnerId { get; set; }

        [DisplayName("ID Продукта")]
        public int ProductId { get; set; }

        [DisplayName("Кол-во")]
        public int Quantity { get; set; }

        [DisplayName("Дата")]
        public DateTime Date { get; set; }
    }
}