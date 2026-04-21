using Nursing_Homes.CRMWebService;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Hosting;
using System.Web.Mvc;

namespace Nursing_Homes.Repository
{
    public static class DataAccess
    {

        public static string LogDirectory { get; set; }

        public static string SearchWithFieldList(string entity, string filter, string FieldList)
        {
            crmrecord[] myRecordList;
            queryrecordresult CRMEntityResult = default(queryrecordresult);
            string returnValue = null;
            try
            {
                returnValue = "";
                CRMEntityResult = MvcApplication.CRMWebService.queryrecord(FieldList, filter, entity, "");
                myRecordList = CRMEntityResult.records;

                if (myRecordList != null)
                {
                    if (myRecordList.Length > 0)
                    {
                        recordfield[] myFieldList = myRecordList[0].records;
                        recordfield myField = (recordfield)myFieldList[0];
                        returnValue = myField.value;
                    }
                }

            }
            catch (Exception Ex)
            {
                //TODO log MessageBox.Show(Ex.Message)
            }
            return returnValue;
        }

        public static DataSet getDataWithFieldList(string entity, string filter, string FieldList, string Orderby)
        {

            crmrecord[] myRecordList;
            queryrecordresult CRMEntityResult;
            DataTable oTable = new DataTable();
            DataSet oTableSet = new DataSet();
            try
            {
                CRMEntityResult = MvcApplication.CRMWebService.queryrecord(FieldList, filter, entity, Orderby);
                myRecordList = CRMEntityResult.records;
                if (myRecordList != null)
                {
                    if (myRecordList.Length > 0)
                    {
                        recordfield[] myFieldList = myRecordList[0].records;
                        int intCount = 0;
                        int intCount2 = 0;

                        while ((intCount2 < myFieldList.Length))
                        {
                            recordfield myField = (recordfield)myFieldList[intCount2];
                            oTable.Columns.Add(myField.name);
                            intCount2 = intCount2 + 1;
                        }

                        intCount2 = 0;
                        DataRow dr = default(DataRow);
                        while ((intCount < myRecordList.Length))
                        {
                            myFieldList = myRecordList[intCount].records;
                            intCount2 = 0;
                            dr = oTable.NewRow();
                            while ((intCount2 < myFieldList.Length))
                            {
                                recordfield myField = (recordfield)myFieldList[intCount2];
                                dr[myField.name] = myField.value;
                                intCount2 = (intCount2 + 1);
                            }
                            oTable.Rows.Add(dr);
                            intCount = (intCount + 1);
                        }
                        oTableSet.Tables.Add(oTable);
                    }
                }
            }
            catch (Exception Ex)
            {
                DataAccess.Generatelog("Error in getDataWithFieldList: Entity Name: " + entity + " // filter : " + filter + " // FieldList : " + FieldList);
                DataAccess.Generatelog("Error Details in getDataWithFieldList : " + Ex.StackTrace.ToString());
                //TODO log MessageBox.Show(Ex.Message)
            }
            return oTableSet;
        }

        public static DataSet Search(string entity, string filter)
        {
            crmrecord[] myRecordList;
            queryrecordresult CRMEntityResult = default(queryrecordresult);
            DataTable oTable = new DataTable();
            DataSet oTableSet = new DataSet();
            try
            {
                CRMEntityResult = MvcApplication.CRMWebService.queryrecord("", filter, entity, "");
                myRecordList = CRMEntityResult.records;

                if (myRecordList != null)
                {
                    if (myRecordList.Length > 0)
                    {
                        recordfield[] myFieldList = myRecordList[0].records;
                        int intCount = 0;
                        int intCount2 = 0;

                        while ((intCount2 < myFieldList.Length))
                        {
                            recordfield myField = (recordfield)myFieldList[intCount2];
                            oTable.Columns.Add(myField.name);
                            intCount2 = intCount2 + 1;
                        }
                        intCount2 = 0;
                        DataRow dr = default(DataRow);


                        while ((intCount < myRecordList.Length))
                        {
                            myFieldList = myRecordList[intCount].records;

                            intCount2 = 0;
                            dr = oTable.NewRow();
                            while ((intCount2 < myFieldList.Length))
                            {
                                recordfield myField = (recordfield)myFieldList[intCount2];
                                try
                                {
                                    dr[myField.name] = myField.value;
                                }
                                catch (Exception ex)
                                {

                                }

                                intCount2 = (intCount2 + 1);
                            }
                            oTable.Rows.Add(dr);
                            intCount = (intCount + 1);

                        }
                        oTableSet.Tables.Add(oTable);
                    }
                }
            }
            catch (Exception Ex)
            {
                DataAccess.Generatelog("Error in Search: Entity Name: " + entity + " // filter : " + filter);
                DataAccess.Generatelog("Error Details in Search : " + Ex.StackTrace.ToString());
                //TODO log MessageBox.Show(Ex.Message)
            }
            return oTableSet;
        }

        public static void Generatelog(string Logcontent)
        {
            string sInstallDirName = "";
            sInstallDirName = HostingEnvironment.MapPath(@"~/");
            string Logspath = null;
            try
            {
                #region New code
                //Create Log Folder
                //LogDirectory = System.Web.Hosting.HostingEnvironment.MapPath("~/Logs");
                LogDirectory = "C:\\Logs";
                if (!Directory.Exists(LogDirectory))
                    Directory.CreateDirectory(LogDirectory);

                DateTime theDate = DateTime.Now;
                string sFileName = theDate.ToString("yyyyMMdd") + "_Portal.txt";
                sFileName = LogDirectory + "\\" + sFileName;

                if (!File.Exists(sFileName))
                {
                    File.Create(sFileName).Close();
                    using (StreamWriter stream = new StreamWriter(sFileName, true))
                    {
                        stream.WriteLine(DateTime.Now + ": " + Logcontent);
                        stream.Flush();
                        stream.Close();
                    }
                }
                else
                {
                    using (StreamWriter stream = new StreamWriter(sFileName, true))
                    {
                        stream.WriteLine(DateTime.Now + ": " + Logcontent);
                        stream.Flush();
                        stream.Close();
                    }
                }
                #endregion

                #region old Code
                /*
             
            //    string currentPath = Directory.GetCurrentDirectory();
                string currentPath = sInstallDirName;
                if (!Directory.Exists(Path.Combine(currentPath, "Logs")))
                    Directory.CreateDirectory(Path.Combine(currentPath, "Logs"));

                DateTime theDate = DateTime.Now;
                string ymd = theDate.ToString("yyyyMMdd") + "_Portal.txt";
                Logspath = sInstallDirName + "\\Logs\\" + ymd;


                if (!File.Exists(Logspath))
                {
                    File.Create(Logspath).Close();
                    using (StreamWriter stream = new StreamWriter(Logspath, true))
                    {
                        stream.WriteLine(DateTime.Now + ": " + " Start Log");
                        stream.WriteLine(DateTime.Now + ": " + Logcontent);
                        stream.Flush();
                        stream.Close();
                    }
                }
                else
                {
                    using (StreamWriter stream = new StreamWriter(Logspath, true))
                    {
                        stream.WriteLine(DateTime.Now + ": " + " New Log");
                        stream.WriteLine(DateTime.Now + ": " + Logcontent);
                        stream.Flush();
                        stream.Close();
                    }
                }
             */
                #endregion


                //if (!File.Exists(Logspath))
                //{
                //    File.Create(Logspath).Close();
                //    using (StreamWriter stream = new StreamWriter(Logspath, true))
                //    {
                //        stream.WriteLine(Logcontent);
                //        stream.Flush();
                //        stream.Close();
                //    }
                //}
                //else
                //{
                //    using (StreamWriter stream = new StreamWriter(Logspath, true))
                //    {
                //        stream.WriteLine(Logcontent);
                //        stream.Flush();
                //        stream.Close();
                //    }
                //}
            }

            catch (Exception ex)
            {
                try
                {
                    using (StreamWriter stream = new StreamWriter(Logspath, true))
                    {
                        stream.WriteLine("error occurred =" + Logcontent + "Description= " + ex.Message);
                        stream.Flush();
                        stream.Close();
                    }
                }
                catch (Exception)
                {

                }
            }
        }

        public static int GetIDValue(string sEntityName, string sFilter, string sfieldList, string sIDField)
        {
            int iRecordID = 0;

            DataSet ds = getDataWithFieldList(sEntityName, sFilter, sfieldList, "");
            if (ds.Tables.Count > 0)
            {
                iRecordID = Convert.ToInt32(ds.Tables[0].Rows[0][sIDField].ToString());
            }

            return iRecordID;
        }

        public static string GetFieldValue(string sEntityName, string sFilter, string sfieldList, string sIDField)
        {
            string iRecordvalue = "";

            DataSet ds = getDataWithFieldList(sEntityName, sFilter, sfieldList, "");
            if (ds.Tables.Count > 0)
            {
                iRecordvalue = Convert.ToString(ds.Tables[0].Rows[0][sIDField].ToString());
            }

            return iRecordvalue;
        }

        public static Double GetListPrice(string sProductID, string sUOMID, string sPriceListID, string sCurrencyID)
        {
            double dblPrice = 0.00;

            DataSet ds = getDataWithFieldList("pricing", "pric_ProductID ='" + sProductID + "' and pric_uomid='" + sUOMID + "' and pric_pricinglistid ='" + sPriceListID + "' and pric_price_CID ='" + sCurrencyID + "'", "pric_price,Pric_PricingID", "");
            if (ds.Tables.Count > 0)
            {
                if (!String.IsNullOrEmpty(ds.Tables[0].Rows[0]["price"].ToString()))
                {
                    dblPrice = Convert.ToDouble(ds.Tables[0].Rows[0]["price"].ToString());
                }
            }
            return dblPrice;
        }

        public static string GetCaptCode(string captUS, string captFamily)
        {
            string CaptCode = "";

            try
            {
                CaptCode = GetFieldValue("Custom_Captions", "capt_deleted is null and Capt_US='" + captUS + "' and Capt_Family='" + captFamily + "'", "Capt_CaptionId,capt_Code", "Code");
            }
            catch (Exception ex)
            {
                throw;
            }

            return CaptCode;
        }

    }
}