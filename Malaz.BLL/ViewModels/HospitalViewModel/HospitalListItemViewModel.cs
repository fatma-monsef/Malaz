using System;
using System.Collections.Generic;
using System.Text;

namespace Malaz.BLL.ViewModels.HospitalViewModel
{
    public class HospitalListItemViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public bool IsActive { get; set; }

        public double? DistanceKm { get; set; }
        public int AvailableBedsCount { get; set; }
    }
}
