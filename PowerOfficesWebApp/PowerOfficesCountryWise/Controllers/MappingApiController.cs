using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using Newtonsoft.Json.Linq;
using PowerOfficesCountryWise.Data;
using PowerOfficesCountryWise.Models;

namespace PowerOfficesCountryWise.WebApi
{
    [RoutePrefix("api/mapping")]
    public class MappingApiController : ApiController
    {

        const int _pageSize = 100;
        // private string _azureStorageConnectioString;
        private DataContext _dataContext;
        private const string DIVI = "division";
        private const string COMP = "company";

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
                string[] company = { }; 


                //if (String.IsNullOrEmpty(filterString) || filterString== "{\"division\":[]}")
                //{

                //    HttpResponseMessage res = GetQueryParameters();
                //    filterString = ((System.Net.Http.ObjectContent)res.Content).Value.ToString();
                //}

                division = GetArray<string>(this.GetParmsJson(filterString).division);
                company = GetArray<string>(this.GetParmsJson(filterString).company);

                //var prOffices = _dataContext.GetCompanies().AsQueryable();

                var prOffices = (from pd in _dataContext.GetCompanies()
                                 join od in _dataContext.GetAllPowerOfficeData() 
                                 on pd.Name equals od.Name
                                 into t 
                                 orderby pd.Id
                                 select new { pd.Id,pd.Name,pd.Latitude,pd.Longitude,pd.Location,pd.TrendUrl, fixedassets=t })
                                 .AsQueryable();

                //if (String.(filterString) || filterString == "{\"company\":[],\"division\":[]}") 
                if (company.Count() == 0)
                {
                    prOffices= prOffices.OrderByDescending(c => c.Id);
                }
                else 
                    prOffices = prOffices.Where(c => company.Contains(c.Location)).OrderByDescending(c => c.Id);              


                // Get total number of records
                totalRecord = prOffices.Count();
                
                var ret = new JArray() { };

                if (totalRecord > 0)
                {
                    foreach (var item in prOffices)
                    {
                        JObject dy = new JObject();
                        dy["lat"] = item.Latitude;
                        dy["long"] = item.Longitude;
                        dy["addr"] = item.Location;                       
                        dy["name"] = item.Name;
                        dy["trendurl"] = item.TrendUrl;
                        //var  fixedAssets = (from p in _dataContext.GetAllPowerOfficeData()
                        //                    .Where(x=>x.Name==item.Name) select p).AsQueryable() ;                       
                        totalRecord = item.fixedassets.Count();
                        if (totalRecord > 0)
                        {
                            var cnt = "<div id='iw-container'>" +
                              "<div class='iw-title text-center'>Company Name-" + item.Name + "</div>";
                            bool isNonZeroAsset = false;

                            foreach (var itm in item.fixedassets)
                            {
                                cnt += "<div class='iw-subTitle' >" + itm.AssetType + " :" +
                                        "<p class='iw-subTitle-content' >" + itm.Quantity + "</p></div>";

                                if (division.Count() > 0)
                                {
                                    if (division.Contains(itm.AssetType))
                                    {
                                        if (itm.Quantity <= 0)
                                        {
                                            isNonZeroAsset = true;

                                        }
                                    }
                                }

                                //if (division.Count() > 0)
                                //{
                                //    if (division.Contains(itm.AssetType))
                                //    {
                                //        cnt += "<div class='iw-subTitle' >" + itm.AssetType + " :" +
                                //      "<p class='iw-subTitle-content' >" + itm.Quantity + "</p></div>";
                                //    }
                                //}
                                //else
                                //{
                                //    cnt += "<div class='iw-subTitle' >" + itm.AssetType + " :" +
                                //  "<p class='iw-subTitle-content' >" + itm.Quantity + "</p></div>";
                                //}
                                }

                            cnt +=
                                 "<div class='iw-bottom-gradient'>" +
                              "<a href=" + item.TrendUrl + " id=link>Fixed Assets Analysis</a>"
                              + "</div>"
                              + "</div>";

                            if (!isNonZeroAsset)
                                dy["contents"] = cnt;
                        }
                        //if (((company.Count() > 0) || (division.Count() > 0)))
                        if (((division.Count() > 0)))
                        {
                            if ((dy.GetValue("contents") != null))
                                ret.Add(dy);
                            
                        }
                        else
                        {
                            ret.Add(dy);
                        }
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

                //ret[DIVI] = GetArray<DivisionDTO>((from p in _dataContext.GetAllPowerOffices().AsQueryable() select new DivisionDTO { PowerStationKey = p.PowerStationKey, Division = p.Division }), "PowerStationKey", "Division");
                var qry = (from p in _dataContext.GetAllPowerOfficeData() select new AssetType { Id = p.Id, Name = p.AssetType }).GroupBy(x => x.Name);

                //ret[DIVI] = GetArray<DivisionDTO>(qry.AsQueryable(), "PowerStationKey", "Division");
                IEnumerable<IGrouping<string, AssetType>> groups = qry;
                IEnumerable<AssetType> divisions = groups.Select(group => group.FirstOrDefault());
                List<AssetType> newList = divisions.ToList();

                ret[DIVI] = GetArray<AssetType>(newList.AsQueryable(), "Id", "Name");

                var qry2 = (from p in _dataContext.GetCompanies() select new CompanyDTO { Id = p.Id, Name = p.Location }).OrderBy(x=>x.Name).GroupBy(x => x.Name);

                
                IEnumerable<IGrouping<string, CompanyDTO>> groups2 = qry2;
                IEnumerable<CompanyDTO> divisions2 = groups2.Select(group => group.FirstOrDefault());
                List<CompanyDTO> newList2 = divisions2.ToList();

                ret[COMP] = GetArray<CompanyDTO>(newList2.AsQueryable(), "Id", "Name");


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