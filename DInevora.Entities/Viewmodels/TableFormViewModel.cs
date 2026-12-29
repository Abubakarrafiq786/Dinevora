using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DInevora.Entities.Viewmodels
{
    public class TableFormViewModel
    {
        public int? Id { get; set; }

        [Required, MaxLength(20)]
        public string TableNumber { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;
    }
}
