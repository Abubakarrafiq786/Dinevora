using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DInevora.Entities.Viewmodels
{
    public class CategoryFormViewModel
    {
        public int? Id { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Range(0, 999)]
        public int SortOrder { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
