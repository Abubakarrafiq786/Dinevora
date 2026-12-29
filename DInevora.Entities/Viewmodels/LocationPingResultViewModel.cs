using System;
using System.Collections.Generic;
using System.Text;

namespace DInevora.Entities.Viewmodels
{
    public class LocationPingResultViewModel
    {
        public bool InsideRadius { get; set; }
        public double DistanceMeters { get; set; }
        public int RadiusMeters { get; set; }
        public bool OrderingAllowed => InsideRadius;
    }
}
