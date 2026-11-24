using System;
using System.Collections.Generic;
using System.Text;

namespace Malaz.BLL.ViewModels.HospitalViewModel
{
    using System.ComponentModel.DataAnnotations;

    public class HospitalFormViewModel
    {
        public int? Id { get; set; } 

        [Required(ErrorMessage = "Hospital name is required")]
        [MaxLength(150)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Address is required")]
        public string Address { get; set; } = string.Empty;

        [Required(ErrorMessage = "Latitude is required")]
        public double Latitude { get; set; }

        [Required(ErrorMessage = "Longitude is required")]
        public double Longitude { get; set; }

        [Required(ErrorMessage = "Phone number is required")]
        [Phone(ErrorMessage = "Invalid phone number")]
        public string Phone { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;
    }
}
