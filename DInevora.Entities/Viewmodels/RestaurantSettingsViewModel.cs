using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DInevora.Entities.Viewmodels
{
    public class RestaurantSettingsViewModel
    {
        [Required, MaxLength(150)]
        public string Name { get; set; } = string.Empty;

        [Required, MaxLength(80)]
        public string Slug { get; set; } = string.Empty;

        [MaxLength(300)]
        public string? Address { get; set; }

        [Required, MaxLength(3)]
        public string Currency { get; set; } = "Pkr";

        [Range(-90, 90)]
        public double Latitude { get; set; }

        [Range(-180, 180)]
        public double Longitude { get; set; }

        [Range(10, 500)]
        public int RadiusMeters { get; set; }

        public int AllowedRadiusMeters { get; set; }
    }
}
