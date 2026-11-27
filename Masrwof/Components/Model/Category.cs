using Masrwof.Components.Model;
using Masrwof.Components.interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Masrwof.Components.Model
{
    public class Category :InterfaceId
    {
        [Key]
        public Guid Id { get; set; }
        [Required]
        public string Name { get; set; }
    }

}
