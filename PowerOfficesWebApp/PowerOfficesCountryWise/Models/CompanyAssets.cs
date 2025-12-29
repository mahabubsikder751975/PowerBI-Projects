using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PowerOfficesCountryWise.Models
{
    public class CompanyAssets
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string AssetType { get; set; }     
        public float Quantity { get; set; }        
    }
}