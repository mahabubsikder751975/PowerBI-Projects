using PowerstationsCountryWise.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace PowerstationsCountryWise.Data
{
    public class PowerDBContext : DbContext
    {
        public PowerDBContext():base("Server=DESKTOP-7MQ8MVN\\NAVDEMO;Database=navdbdemo;Trusted_Connection=True;")
        {

        }
        public DbSet<PowerStation> powerStations { get; set; }
    }
}