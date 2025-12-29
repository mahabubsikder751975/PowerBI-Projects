using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PowerstationsCountryWise.Models
{
    public class PowerStation
    {
        public int PowerStationKey { get; set; }
        public string Name { get; set; }
        public string Fuel { get; set; }
        public string Producer { get; set; }
        public string Location { get; set; }
        public string Division { get; set; }        
        public string Longitude { get; set; }
        public string Latitude { get; set; }
        public float InstalledCapacity { get; set; }
        public float PresentCapacity { get; set; }
        public float ActualGenerationDayPeak { get; set; }
        public float ActualGenerationEvPeak { get; set; }
        public float ForcastedAvailableGenDayPeak { get; set; }
        public float ForcastedAvailableGenEvPeak { get; set; }
        public float EvPeakGenShortageFuelLimit { get; set; }
        public float EvPeakGenShortageSDMCProblem { get; set; }
        public string TrendUrl { get; set; }
        


    }
}