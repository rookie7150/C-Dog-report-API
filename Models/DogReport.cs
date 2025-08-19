using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace FindDogApi.Models
{
    [Table("Dogs")]
    public class Dog
    {
        [Key] // 主鍵
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)] // 自動遞增
        public int Id { get; set; }
        public required string Name { get; set; }
        public required string Breed { get; set; }
        public required string Feature { get; set; }
        public required string Location { get; set; }
        public required DateTime Time { get; set; }
        public required string PhotoUrl { get; set; }
        public required string Note { get; set; }
    }
}
