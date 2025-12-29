using ExcelDataReader;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;

namespace PowerstationsCountryWise.Data
{
    public class ExcelData
    {
        string _path;
        public ExcelData(string path)
        {
            _path = path;
        }

        public IExcelDataReader GetExcelReader()
        {
            IExcelDataReader reader = null;
            try
            {  
                if (reader!=null)
                    if (!reader.IsClosed)
                        reader.Close();

                if (File.Exists(_path))
                {
                    // using (FileStream fs = File.Open(_path, FileMode.Open, FileAccess.Read))
                    //{
                    // do your work here
                    FileStream fs = File.Open(_path, FileMode.Open, FileAccess.Read);
                        if (_path.EndsWith(".xls"))
                        {
                            reader = ExcelReaderFactory.CreateBinaryReader(fs);
                        }
                        if (_path.EndsWith(".xlsx"))
                        {
                            reader = ExcelReaderFactory.CreateOpenXmlReader(fs);
                        }
                   // }
                }
                return reader;
            }
            catch (Exception ex)
            {
                if (reader != null)
                    if (!reader.IsClosed)
                        reader.Close();
                throw ex.InnerException;
            }
           

            // FileStream stream = File.Open(_path, FileMode.Open, FileAccess.Read);
            //IExcelDataReader reader = null;
            //try
            //{
            //    if (_path.EndsWith(".xls"))
            //    {
            //        reader = ExcelReaderFactory.CreateBinaryReader(stream);
            //    }
            //    if (_path.EndsWith(".xlsx"))
            //    {
            //        reader = ExcelReaderFactory.CreateOpenXmlReader(stream);
            //    }                
            //    return reader;
            //}
            //catch (Exception)
            //{

            //    throw;
            //}
        }

        //read the sheets name if you need
        public IEnumerable<string> GetWorksheetNames()
        {
            var reader = this.GetExcelReader();
            try
            {
               
                var workbook = reader.AsDataSet();
                var sheets = from DataTable sheet in workbook.Tables select sheet.TableName;
                if (reader != null)
                    if (!reader.IsClosed)
                        reader.Close();
                return sheets;
            }
            catch (Exception ex)
            {
                if (reader != null)
                    if (!reader.IsClosed)
                        reader.Close();
                throw ex.InnerException;
            }
           
        }

        //read data in a specified sheet
        public IEnumerable<DataRow> GetData(string sheet)
        {
            var reader = this.GetExcelReader();
            try
            {
               
                var workSheet = reader.AsDataSet(new ExcelDataSetConfiguration()
                {
                    ConfigureDataTable = (_) => new ExcelDataTableConfiguration()
                    {
                        //indicates if use the header values
                        UseHeaderRow = true
                    }

                }).Tables[sheet];

                var rows = from DataRow a in workSheet.Rows select a;
                if (reader != null)
                    if (!reader.IsClosed)
                        reader.Close();

                return rows;
            }
            catch (Exception ex)
            {
                if (reader != null)
                    if (!reader.IsClosed)
                        reader.Close();

                throw ex.InnerException;
            }

            
        }

    }
}