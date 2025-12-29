using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Linq;
using System.Web;
using PowerstationsCountryWise.Models;

namespace PowerstationsCountryWise.Data
{
    public class DataContext
    {
        public DataContext()
        {

        }
        
        public List<PowerStation> GetAllPowerStations()
        {


            //return new List<PowerStation>
            //{
            //    new PowerStation {
            //        PowerStationKey=1,
            //        Location="WAPDA BHABAN, MOTIJHEEL, DHAKA-1000",
            //        Division="Dhaka",
            //        Latitude="23.763824",
            //        Longitude="90.415923"
            //    },
            //    new PowerStation {
            //        PowerStationKey=2,
            //        Location="Biddut Bhaban, 1 No. Abdul Gani Road, Dhaka-1000.",
            //        Division="Dhaka",
            //        Latitude="23.763824",
            //        Longitude="90.415923"
            //    },
            //    new PowerStation {
            //        PowerStationKey=3,
            //        Location="ENGINEERING ACADEMY, KAPTAI, Chittagong",
            //        Division="Chittagong",
            //        Latitude="22.356852",
            //        Longitude="91.78318"
            //    }
            //};
            return GetExcelData();
        }
        public List<PowerStation> GetExcelData()
        {
            List<PowerStation> powerStations = new List<PowerStation>();
            //while (powerStations.Count==0)
            //{                
                //your excel path after uploaded, here I hardcoded it for test only
                //string path = @"D:\home\site\wwwroot\Files\ddd.xls";
                string path = System.Web.HttpContext.Current.Server.MapPath("~/Data/data power station.xlsx");
                var excelData = new ExcelData(path);
                var pStations = excelData.GetData("PowerGridCompany");

                foreach (var ps in pStations)
                {
                    //for (int i = 0; i <= ps.ItemArray.GetUpperBound(0); i++)
                    //{
                    //    data += ps[i].ToString() + ",";
                    //}
                    //data += ";";
                    powerStations.Add(new PowerStation
                    {
                        PowerStationKey = ps.ItemArray[0] == null ? 0 : Int32.Parse(ps.ItemArray[0].ToString()),
                        Name =  String.IsNullOrEmpty(ps.ItemArray[1].ToString()) ? "" : (ps.ItemArray[1].ToString()),
                        Fuel = String.IsNullOrEmpty(ps.ItemArray[2].ToString()) ? "" : (ps.ItemArray[2].ToString()),
                        Producer = String.IsNullOrEmpty(ps.ItemArray[3].ToString()) ? "" : (ps.ItemArray[3].ToString()),
                        Location = String.IsNullOrEmpty(ps.ItemArray[4].ToString()) ? "" : (ps.ItemArray[4].ToString()),
                        Division = String.IsNullOrEmpty(ps.ItemArray[5].ToString()) ? "" : (ps.ItemArray[5].ToString()),
                        Latitude = String.IsNullOrEmpty(ps.ItemArray[6].ToString()) ? "" : (ps.ItemArray[6].ToString()),
                        Longitude = String.IsNullOrEmpty(ps.ItemArray[7].ToString()) ? "" : (ps.ItemArray[7].ToString()),
                        InstalledCapacity = String.IsNullOrEmpty(ps.ItemArray[8].ToString()) ? 0: float.Parse(ps.ItemArray[8].ToString()),
                        PresentCapacity = String.IsNullOrEmpty(ps.ItemArray[9].ToString()) ? 0 : float.Parse(ps.ItemArray[9].ToString()),
                        ActualGenerationDayPeak = String.IsNullOrEmpty(ps.ItemArray[10].ToString()) ? 0 : float.Parse(ps.ItemArray[10].ToString()),
                        ActualGenerationEvPeak = String.IsNullOrEmpty(ps.ItemArray[11].ToString()) ? 0 : float.Parse(ps.ItemArray[11].ToString()),
                        ForcastedAvailableGenDayPeak = String.IsNullOrEmpty(ps.ItemArray[12].ToString()) ? 0 : float.Parse(ps.ItemArray[12].ToString()),
                        ForcastedAvailableGenEvPeak = String.IsNullOrEmpty(ps.ItemArray[13].ToString()) ? 0 : float.Parse(ps.ItemArray[13].ToString()),
                        EvPeakGenShortageFuelLimit = String.IsNullOrEmpty(ps.ItemArray[14].ToString()) ? 0 : float.Parse(ps.ItemArray[14].ToString()),
                        EvPeakGenShortageSDMCProblem = String.IsNullOrEmpty(ps.ItemArray[15].ToString()) ? 0 : float.Parse(ps.ItemArray[15].ToString()),
                        TrendUrl = String.IsNullOrEmpty(ps.ItemArray[16].ToString()) ? "" : (ps.ItemArray[16].ToString())
                    });
                    //Do what you need to do with your data here
                }

            //}
            return powerStations;
        }

        //private DataTable GetDataTable(string sql, string connectionString)
        //{
        //    try
        //    {
        //        DataTable dt = new DataTable();

        //        using (OleDbConnection conn = new OleDbConnection(connectionString))
        //        {
        //            conn.Open();
        //            using (OleDbCommand cmd = new OleDbCommand(sql, conn))
        //            {
        //                using (OleDbDataReader rdr = cmd.ExecuteReader())
        //                {
        //                    dt.Load(rdr);
        //                    return dt;
        //                }
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {

        //        throw ex.InnerException;
        //    }

        //}
        //private List<PowerStation> GetExcel()
        //{
        //    try
        //    {
        //        string fullPathToExcel = System.Web.HttpContext.Current.Server.MapPath("~/Data/data power station.xlsx"); //ie C:\Temp\YourExcel.xls
        //        string connString = string.Format("Provider=Microsoft.ACE.OLEDB.12.0;Data Source={0};Extended Properties='Excel 12.0;HDR=yes'", fullPathToExcel);
        //        DataTable dt = GetDataTable("SELECT * from [PowerGridCompany$]", connString);

        //        List<PowerStation> powerStations = new List<PowerStation>();
        //        foreach (DataRow dr in dt.Rows)
        //        {
        //            powerStations.Add(new PowerStation
        //            {
        //                PowerStationKey = Int32.Parse(dr["ID"].ToString()),
        //                Location = (dr["Address"].ToString()),
        //                Division = (dr["Zone"].ToString()),
        //                Latitude = (dr["Latitude"].ToString()),
        //                Longitude = (dr["Longitude"].ToString())
        //            });
        //            //Do what you need to do with your data here
        //        }
        //        return powerStations;
        //    }
        //    catch (Exception ex)
        //    {

        //        throw ex.InnerException;
        //    }

        //}
    }
}