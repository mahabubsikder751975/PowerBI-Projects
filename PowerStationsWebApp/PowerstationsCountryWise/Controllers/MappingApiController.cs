using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using Newtonsoft.Json.Linq;
using PowerstationsCountryWise.Data;
using PowerstationsCountryWise.Models;

namespace PowerstationsCountryWise.WebApi
{
    [RoutePrefix("api/mapping")]
    public class MappingApiController : ApiController
    {

        const int _pageSize = 100;
        // private string _azureStorageConnectioString;
        private DataContext _dataContext;
        private const string DIVI = "division";

        public MappingApiController()
        {
            _dataContext = new DataContext();
        }

        [System.Web.Http.AcceptVerbs("GET", "POST")]
        [Route("search", Name = "Search")]
        [HttpGet]        
        public HttpResponseMessage Get(string filterString)
        {
            HttpResponseMessage response = null;
            int totalRecord;
 
            try
            {
                string[] division = { };

                
                //if (String.IsNullOrEmpty(filterString) || filterString== "{\"division\":[]}")
                //{

                //    HttpResponseMessage res = GetQueryParameters();
                //    filterString = ((System.Net.Http.ObjectContent)res.Content).Value.ToString();
                //}

                division = GetArray<string>(this.GetParmsJson(filterString).division);
                
                var prStations = _dataContext.GetAllPowerStations().AsQueryable();

                if (String.IsNullOrEmpty(filterString) || filterString == "{\"division\":[]}")
                {
                    prStations=_dataContext.GetAllPowerStations().AsQueryable().OrderByDescending(c => c.PowerStationKey);
                }
                else {
                    prStations= _dataContext.GetAllPowerStations().AsQueryable().Where(c => division.Contains(c.Fuel)).OrderByDescending(c => c.PowerStationKey);
                }
                  


                // Get total number of records
                totalRecord = prStations.Count();

                var ret = new JArray() { };
                if (totalRecord > 0)
                {
                    foreach (var item in prStations)
                    {
                        JObject dy = new JObject();
                        dy["lat"] = item.Latitude;
                        dy["long"] = item.Longitude;
                        dy["addr"] = item.Location;
                        dy["division"] = item.Division;
                        dy["name"] = item.Name;
                        dy["fuel"] = item.Fuel;
                        dy["producer"] = item.Producer;
                        dy["installedcapacity"] = item.InstalledCapacity;
                        dy["presentcapacity"] = item.PresentCapacity;
                        dy["actualgenerationdaypeak"] = item.ActualGenerationDayPeak;
                        dy["actualgenerationevpeak"] = item.ActualGenerationEvPeak;
                        dy["forcastedavailablegendaypeak"] = item.ForcastedAvailableGenDayPeak;
                        dy["forcastedavailablegenevpeak"] = item.ForcastedAvailableGenEvPeak;
                        dy["evpeakgenshortagefuellimit"] = item.EvPeakGenShortageFuelLimit;
                        dy["evpeakgenshortagesdmcproblem"] = item.EvPeakGenShortageSDMCProblem;
                        dy["trendurl"] = item.TrendUrl; 

                        ret.Add(dy);
                    }
                }
                else
                {
                    ret = new JArray() { };
                }
                

 
               
                response = Request.CreateResponse(HttpStatusCode.OK, ret);

                return response;      
            }

            catch(Exception ex)
            {
                return null;//Json(new {Message=ex.Message, Result = ex.StackTrace });
            }
           // return ret;
        }


        [System.Web.Http.AcceptVerbs("GET", "POST")]
        [Route("searchdef")]
        [HttpPost]
        public HttpResponseMessage GetQueryParameters()
        {
            HttpResponseMessage response = null;
            try
            {
                JObject ret = new JObject();

                //ret[DIVI] = GetArray<DivisionDTO>((from p in _dataContext.GetAllPowerStations().AsQueryable() select new DivisionDTO { PowerStationKey = p.PowerStationKey, Division = p.Division }), "PowerStationKey", "Division");
                var qry = (from p in _dataContext.GetAllPowerStations() select new DivisionDTO { PowerStationKey = p.PowerStationKey, Division = p.Fuel }).GroupBy(x => x.Division);

                //ret[DIVI] = GetArray<DivisionDTO>(qry.AsQueryable(), "PowerStationKey", "Division");
                IEnumerable<IGrouping<string, DivisionDTO>> groups = qry;
                IEnumerable<DivisionDTO> divisions = groups.Select(group => group.FirstOrDefault());
                List<DivisionDTO> newList = divisions.ToList();

                ret[DIVI] = GetArray<DivisionDTO>(newList.AsQueryable(), "PowerStationKey", "Division");

                response = Request.CreateResponse(HttpStatusCode.OK, ret);

                return response;
            }
            catch (Exception ex)
            {
                throw ex.InnerException;
            }
           

            
        }

        //private JArray GetArray<T>(IEnumerable<IGrouping<string, T>> qry, string keyProp, string descProp)
        //{

        //    Type t = typeof(T);
        //    var propKey = t.GetProperty(keyProp);
        //    var propDesc = t.GetProperty(descProp);
        //    JArray ret = new JArray();
        //    foreach (var item in qry)
        //    {
        //        JObject obj = new JObject();
        //        obj["id"] = JToken.FromObject(propKey.GetValue(item));
        //        obj["name"] = JToken.FromObject(propDesc.GetValue(item));
        //        ret.Add(obj);
        //    }
        //    return ret;
        //}

        private T[] GetArray<T>(JArray array)
        {
            List<T> tList = new List<T>();
            foreach (JToken jt in array)
            {
                T t = jt.ToObject<T>();
                tList.Add(t);
            }
            return tList.ToArray();
        }


        public JArray GetArray<T>(IQueryable<T> col, string keyProp, string descProp)
        {
            Type t = typeof (T);
            var propKey = t.GetProperty(keyProp);
            var propDesc = t.GetProperty(descProp);
            JArray ret = new JArray();
            foreach (var item in col)
            {
                JObject obj = new JObject();
                obj["id"] = JToken.FromObject(propKey.GetValue(item));
                obj["name"] = JToken.FromObject(propDesc.GetValue(item));
                ret.Add(obj);
            }
            return ret;
        }


        private dynamic GetParmsJson(string filterString)
        {
            string body = filterString;//Request.Content.ReadAsStringAsync().Result;            
            dynamic ret = Newtonsoft.Json.Linq.JObject.Parse(body);
            return ret;
        }

    }
}