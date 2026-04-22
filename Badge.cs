using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventHub.Models;

public class Badge
{
    public int Id { get; set; }
    public string BadgeNumber { get; set; }
    public DateTime IssuedAt { get; set; }
    public string Tier { get; set; } // Standard / VIP

    public int AttendeeId { get; set; }
    public Attendee Attendee { get; set; }
}