using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CleanSyncPro.Frontend.ViewModels.IntelligentBooking
{
    public class BookingRequestViewModel
    {
        public string CustomerName { get; set; }
        public string Email { get; set; }
        public string ServiceType { get; set; }
        public DateTime PreferredDate { get; set; }
        public TimeSpan PreferredTime { get; set; }
        public string Address { get; set; }
        public string Notes { get; set; }

        public List<SelectListItem> AvailableServices { get; set; } = new();
    }


}
