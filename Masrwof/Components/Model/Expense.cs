using Masrwof.Components.interfaces;
using System;
using System.ComponentModel.DataAnnotations;

namespace Masrwof.Components.Model
{
    public class Expense : InterfaceId
    {
        [Key]
        public Guid Id { get; set; }

        public string Name { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public DateTime Date { get; set; } = DateTime.Now;
        public Guid CategoryId { get; set; }
        public Category? Category { get; set; }
    }
}