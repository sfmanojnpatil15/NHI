using Nursing_Homes.Properties;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Http;
using System.Web.Mvc;
using System.Web.Routing;
using Nursing_Homes.CRMWebService;
using System.IO;
using System.Data;
using System.Data.SqlClient;
using Nursing_Homes.Repository;
using Password.Generation;

namespace Nursing_Homes
{
    // Note: For instructions on enabling IIS6 or IIS7 classic mode, 
    // visit http://go.microsoft.com/?LinkId=9394801

    public class MvcApplication : System.Web.HttpApplication
    {
        public static WebService CRMWebService = new WebService();
        public static string WebServiceURL { get; set; }
        public static string UserName { get; set; }
        public static string Password { get; set; }
        public static string Passwords { get; set; }
        public static string LogDirectory { get; set; }
        public static string LogFilePath { get; set; }
        public static string sSessionID { get; set; }
        public static string DecryptPwd;

         //public static string sCon = ConfigurationManager.ConnectionStrings["ConStr"].ToString();
        //VS -Encrypted pass
        public static string sCon = GetConnectionstring();
        //VS -Encrypted pass
        public static string GetConnectionstring()
        {
            string ConStr = "";
            try
            {
                string SQLServer = System.Configuration.ConfigurationManager.AppSettings["SQLServer"];
                string database = System.Configuration.ConfigurationManager.AppSettings["database"];
                string UserID = System.Configuration.ConfigurationManager.AppSettings["UserID"];
                string Pwd = System.Configuration.ConfigurationManager.AppSettings["Pwd"];

                EncodeDecodePass objEncodeDecodePass = new EncodeDecodePass();
                string DecryptPwd = objEncodeDecodePass.DecryptData(Pwd);

                SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder();

                builder["Data Source"] = SQLServer;
                builder["Database"] = database;
                builder["integrated security"] = "false";
                builder["MultipleActiveResultSets"] = true;
                builder["User id"] = UserID;
                builder["password"] = DecryptPwd;
                builder["Application Name"] = "EntityFramework";

                ConStr = builder.ConnectionString;
            }
            catch (Exception ex)
            {
                //For Handle EventLog  : VS
               // EventLog("Error: GetConnectionstring, " + ex.Message + Environment.NewLine + ex.InnerException, "NHI");
                return null;
            }

            return ConStr;
        }
        //VS -Encrypted pass
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            WebApiConfig.Register(GlobalConfiguration.Configuration);
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);

            CreateLogFile("");
            //Get Webservice Credentials from Web.config and login
            //RK:12Feb2018:
           // GetWebServiceDetails();
            //LogonWebService();

        }

        public void CreateLogFile(string sLogMessage)
        {
            //Create Log Folder
            LogDirectory = Server.MapPath("~/Logs");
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
                    stream.WriteLine(DateTime.Now + ": " + sLogMessage);
                    stream.Flush();
                    stream.Close();
                }
            }
            else
            {
                using (StreamWriter stream = new StreamWriter(sFileName, true))
                {
                    stream.WriteLine(DateTime.Now + ": " + sLogMessage);
                    stream.Flush();
                    stream.Close();
                }
            }
        }

        public void GetWebServiceDetails()
        {
            WebServiceURL = ConfigurationManager.AppSettings["WebServiceURL"];
            UserName = ConfigurationManager.AppSettings["UserName"];
            Passwords = ConfigurationManager.AppSettings["Password"];
            //VS For Encrypted password
            if (Passwords != "")
            {
                EncodeDecodePass objEncodeDecodePass = new EncodeDecodePass();
                Password = objEncodeDecodePass.DecryptData(Passwords);
            }
            //VS For Encrypted password
            CRMWebService.Url = WebServiceURL;

            
        }

        public static string LogonWebService()
        {
            #region Web Service Login
            string sSessionID = "";
            CRMWebService.SessionHeaderValue = new SessionHeader();
            string OldSession = CheckSessionExist();

            if (OldSession == "")
            {
                logonresult CRMlogon = CRMWebService.logon(UserName, Password);
                CRMWebService.SessionHeaderValue.sessionId = CRMlogon.sessionid;
                sSessionID = CRMlogon.sessionid;
            }
            else
            {
                DataSet ds = DataAccess.getDataWithFieldList("company", "comp_companyid in (select top 1 comp_companyid from company where comp_deleted is null)", "comp_companyid", "");
                if (ds.Tables.Count > 0)
                {
                    CRMWebService.SessionHeaderValue.sessionId = OldSession;
                    sSessionID = OldSession;
                }
                else
                {
                    logonresult CRMlogon = CRMWebService.logon(UserName, Password);
                    CRMWebService.SessionHeaderValue.sessionId = CRMlogon.sessionid;
                    sSessionID = CRMlogon.sessionid;
                }
            }
            //CRMService.RequestEncoding = System.Text.Encoding.UTF8;

            return sSessionID;
            #endregion
        }

        public static string CheckSessionExist()
        {
            string sSessionID = "";

            string sSQL = "select top 1 * from Activity (nolock) where  acty_logout is null and acty_method like '%Webservice%'";

            DataTable dtSession = GetDataTable(sSQL);
            if (dtSession.Rows.Count > 0)
            {
                sSessionID = dtSession.Rows[0]["acty_SID"].ToString();
            }

            return sSessionID;
        }

        public static void LogOffWebService()
        {
            #region WebService Logof
            CRMWebService.logoff(CRMWebService.SessionHeaderValue.sessionId);
            #endregion
        }

        
        /* S: Created By RK */
        /*Stanard Query*/
        public static DataTable GetDataTable(string sSQl, params SqlParameter[] parameters)
        {
           
            SqlConnection connection = new SqlConnection(sCon);
            DataTable datatable;
            try
            {
                SqlDataAdapter da = new SqlDataAdapter(sSQl, connection);
                if (parameters != null && parameters.Length > 0) da.SelectCommand.Parameters.AddRange(parameters);
                datatable = new DataTable();
                da.Fill(datatable);

            }
            catch (Exception ex)
            {
                datatable = new DataTable();
            }
            finally
            {
                if (connection.State == ConnectionState.Open) connection.Close();
            }

            return datatable;

        }

        /// <summary>
        /// Get Record Id 
        /// </summary>
        /// <param name="sSQl">Sql Query.</param>
        /// <returns></returns>
        public static string GetColumnValue(string sSQl, params SqlParameter[] parameters)
        {
            string _columnValue = "";
            SqlConnection connection = new SqlConnection(sCon);
            DataTable dt;

            try
            {
                SqlDataAdapter da = new SqlDataAdapter(sSQl, connection);
                if (parameters != null && parameters.Length > 0) da.SelectCommand.Parameters.AddRange(parameters);
                dt = new DataTable();
                da.Fill(dt);

                if (dt.Rows.Count > 0)
                    _columnValue = dt.Rows[0][0].ToString();
            }
            catch (Exception ex)
            {
                dt = new DataTable();
               // File.Create("//log.txt");
            }
            finally
            {
                if (connection.State == ConnectionState.Open) connection.Close();
            }

            return _columnValue;

        }

        #region Address
        /// <summary>
        /// Create Address Link
        /// </summary>
        /// <param name="_CompId"></param>
        /// <param name="_AddressId"></param>
        /// <param name="_AddressType"></param>
        /// <returns></returns>
        public static int AddAddressLink(int _CompId, int _AddressId, string _AddressType)
        {
            int ReturnMsg = 0;
            SqlConnection connection = new SqlConnection(sCon);

            try
            {
                SqlCommand cmd = new SqlCommand("Sp_AddAddressLinkRecord", connection);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CmpId", _CompId);
                cmd.Parameters.AddWithValue("@AddressType", _AddressType);
                cmd.Parameters.AddWithValue("@AddressId", _AddressId);
                connection.Open();
                cmd.ExecuteNonQuery();
                //SqlDataAdapter da = new SqlDataAdapter(sql, connection);

            }
            catch (Exception ex)
            {
                string ErrorMsg = ex.Message;
            }
            finally
            {
                if (connection.State == ConnectionState.Open) connection.Close();
            }

            return ReturnMsg;
        }
        #endregion
        
        #region Sales Order
        /// <summary>
        /// Create Order Items for garda vetting
        /// </summary>
        /// <param name="OrderQuoteId"></param>
        /// <param name="ListPrice"></param>
        /// <param name="prodId"></param>
        /// <param name="lineNumber"></param>
        /// <param name="UOMid"></param>
        /// <param name="ProdFamilyId"></param>
        /// <param name="Desc"></param>
        /// <param name="taxCode"></param>
        /// <param name="AmountTax"></param>
        /// <param name="RateTax"></param>
        /// <param name="Curr"></param>
        /// <returns></returns>
        public static int CreateOrderItem(int OrderQuoteId, decimal ListPrice, int prodId, int lineNumber, string UOMid, int ProdFamilyId,
            string Desc, string taxCode, decimal AmountTax, decimal RateTax, int Curr, int VettingId, string PaymDetails)
        {
            int ReturnMsg = 0;
            SqlConnection connection = new SqlConnection(sCon);

            try
            {

                SqlCommand cmd = new SqlCommand("Sp_CreateSalesOrderItem", connection);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@orderquoteid", OrderQuoteId);
                cmd.Parameters.AddWithValue("@ListPrice", ListPrice);
                cmd.Parameters.AddWithValue("@productid", prodId);
                cmd.Parameters.AddWithValue("@linenumber", lineNumber);
                cmd.Parameters.AddWithValue("@UOMID", UOMid);
                cmd.Parameters.AddWithValue("@productfamilyid", ProdFamilyId);
                cmd.Parameters.AddWithValue("@description", Desc);
                cmd.Parameters.AddWithValue("@taxcode", taxCode);
                cmd.Parameters.AddWithValue("@amounttax", AmountTax);
                cmd.Parameters.AddWithValue("@ratetax", RateTax);
                cmd.Parameters.AddWithValue("@Currency", Curr);
                cmd.Parameters.AddWithValue("@VettingId", VettingId);
                cmd.Parameters.AddWithValue("@Paymentdetails", PaymDetails);

                connection.Open();
                cmd.ExecuteNonQuery();
                //SqlDataAdapter da = new SqlDataAdapter(sql, connection);
                ReturnMsg = 1;
            }
            catch (Exception ex)
            {
                string ErrorMsg = ex.Message;
                DataAccess.Generatelog("Order Items: " + ErrorMsg);
            }
            finally
            {
                if (connection.State == ConnectionState.Open) connection.Close();
            }

            return ReturnMsg;
        }

        /// <summary>
        /// Sales Order
        /// </summary>
        /// <param name="oppoId"></param>
        /// <param name="OrdeRef"></param>
        /// <param name="Description"></param>
        /// <param name="ShipAddrId"></param>
        /// <param name="BillAddrId"></param>
        /// <param name="ShipName"></param>
        /// <param name="BillName"></param>
        /// <param name="CurId"></param>
        /// <param name="PricListId"></param>
        /// <param name="PersonId"></param>
        /// <param name="OrderStatus"></param>
        /// <returns></returns>
        public static int CreateSalesOrder(int oppoId, string OrdeRef, string Description, int ShipAddrId, int BillAddrId, string ShipName, string BillName,
            int CurId, int PricListId, int PersonId, string OrderStatus)
        {
            int SalesOrderId = 0;
            SqlConnection connection = new SqlConnection(sCon);

            try
            {
                SqlCommand cmd = new SqlCommand("Sp_CreateSalesOrder", connection);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@opportunityid", oppoId);
                cmd.Parameters.AddWithValue("@reference", OrdeRef);
                cmd.Parameters.AddWithValue("@Description ", Description);
                cmd.Parameters.AddWithValue("@BillAddrId", BillAddrId);
                cmd.Parameters.AddWithValue("@ShipAddrId", ShipAddrId);
                cmd.Parameters.AddWithValue("@ShipName", ShipName);
                cmd.Parameters.AddWithValue("@BillName", BillName);
                cmd.Parameters.AddWithValue("@currency", CurId);
                cmd.Parameters.AddWithValue("@pricinglistid", PricListId);
                cmd.Parameters.AddWithValue("@personId", PersonId);
                cmd.Parameters.AddWithValue("@OrderStatus", OrderStatus);
                cmd.Parameters.AddWithValue("@SalesOrderId", SqlDbType.Int).Direction = ParameterDirection.Output;

                connection.Open();
                cmd.ExecuteNonQuery();

                SalesOrderId = Convert.ToInt32(cmd.Parameters["@SalesOrderId"].Value);
            }
            catch (Exception ex)
            {
                DataAccess.Generatelog("Order : " + ex.Message);
            }
            finally
            {
                if (connection.State == ConnectionState.Open) connection.Close();
            }

            return SalesOrderId;
        }
        #endregion
        
        #region Company
        /// <summary>
        /// Caclculate Company beds based on registered beds.
        /// </summary>
        /// <param name="CompId"></param>
        /// <returns></returns>
        public static int GetCompanyRegBedsLevel(int CompId)
        {
            int _CompLevel = 0;
            SqlConnection connection = new SqlConnection(sCon);

            try
            {
                SqlCommand cmd = new SqlCommand("spGetCompanyLevel", connection);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CompId", CompId);
                connection.Open();
                _CompLevel = Convert.ToInt32(cmd.ExecuteScalar());
            }
            catch (Exception ex)
            {
                DataAccess.Generatelog("Error in GetCompanyCount : " + ex.Message);
            }
            finally
            {
                if (connection.State == ConnectionState.Open) connection.Close();
            }

            return _CompLevel;
        }

        /// <summary>
        /// Create Company related data(Email Address and Phone Number)
        /// </summary>
        /// <param name="compId"></param>
        /// <param name="EmailAddress"></param>
        /// <param name="PhoneNumber"></param>
        /// <returns></returns>
        public static int CreateCompanyData(int compId, string EmailAddress, string PhoneNumber,
            string AddrType, string Addr1, string Addr2, string Addr3, string City, string State, string Country)
        {

            int returnStatus = 0;
            SqlConnection connection = new SqlConnection(sCon);

            try
            {


                if (string.IsNullOrEmpty(AddrType))
                    AddrType = "";

                if (string.IsNullOrEmpty(Addr1))
                    Addr1 = "";

                if (string.IsNullOrEmpty(Addr2))
                    Addr2 = "";

                if (string.IsNullOrEmpty(Addr3))
                    Addr3 = "";

                if (string.IsNullOrEmpty(City))
                    City = "";

                if (string.IsNullOrEmpty(State))
                    State = "";

                if (string.IsNullOrEmpty(Country))
                    Country = "";


                if (string.IsNullOrEmpty(PhoneNumber))
                    PhoneNumber = "";

                if (string.IsNullOrEmpty(EmailAddress))
                    EmailAddress = "";



                SqlCommand cmd = new SqlCommand("spCreateCompanyData", connection);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Compid", compId);
                cmd.Parameters.AddWithValue("@EmailAddress", EmailAddress);
                cmd.Parameters.AddWithValue("@PhoneNumber", PhoneNumber);
                cmd.Parameters.AddWithValue("@AddrType", AddrType);
                cmd.Parameters.AddWithValue("@Address1", Addr1);
                cmd.Parameters.AddWithValue("@Address2", Addr2);
                cmd.Parameters.AddWithValue("@Address3", Addr3);
                cmd.Parameters.AddWithValue("@City", City);
                cmd.Parameters.AddWithValue("@County", State);
                cmd.Parameters.AddWithValue("@Country", Country);
                connection.Open();
                returnStatus = Convert.ToInt32(cmd.ExecuteScalar());

            }
            catch (Exception ex)
            {
                DataAccess.Generatelog("Error in UpdateOppoTotals : " + ex.Message);
            }
            finally
            {
                if (connection.State == ConnectionState.Open) connection.Close();
            }
            return returnStatus;
        }


        public static int CreateGroup(int CompId, string CompName, string InvoiceBygroup, string TradingName, string Acceptpolicycharter,
            int AddrId, string Addr1, string Addr2, string Addr3, string Country, string State, string City, string Title, int PersId, string FirstName, string LastName,
            int MobileId, string MobileNo, int EmailAddressId, string EmailAddress, int AdminPersId, string AdminFirstName, string AdminLastName, int AdminPhoneId,
            string AdminPhone, int AdminEmailId, string AdminEmail, string UserName, string Pass)
        {
            int Comp_Id = 0;
            SqlConnection connection = new SqlConnection(sCon);

            try
            {
                SqlCommand cmd = new SqlCommand("Sp_CreateGroupCompany", connection);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CompID", CompId);
                cmd.Parameters.AddWithValue("@CompName", CompName);
                cmd.Parameters.AddWithValue("@InvoicingByGroup", InvoiceBygroup);
                cmd.Parameters.AddWithValue("@TradingName", TradingName);
                cmd.Parameters.AddWithValue("@Acceptpolicycharter", Acceptpolicycharter);

                cmd.Parameters.AddWithValue("@AddrId", AddrId);
                cmd.Parameters.AddWithValue("@Address1", Addr1);
                cmd.Parameters.AddWithValue("@Address2", Addr2);
                cmd.Parameters.AddWithValue("@Address3", Addr3);
                cmd.Parameters.AddWithValue("@State", State);
                cmd.Parameters.AddWithValue("@Town", City);
                cmd.Parameters.AddWithValue("@Country", Country);

                cmd.Parameters.AddWithValue("@Title", Title);
                cmd.Parameters.AddWithValue("@PersId", PersId);
                cmd.Parameters.AddWithValue("@FirstName", FirstName);
                cmd.Parameters.AddWithValue("@LastName", LastName);
                cmd.Parameters.AddWithValue("@MobileId", MobileId);
                cmd.Parameters.AddWithValue("@MobileNo", MobileNo);
                cmd.Parameters.AddWithValue("@EmailAddressId", EmailAddressId);
                cmd.Parameters.AddWithValue("@EmailAddress", EmailAddress);

                cmd.Parameters.AddWithValue("@AdminPersId", AdminPersId);
                cmd.Parameters.AddWithValue("@AdminFirstName", AdminFirstName);
                cmd.Parameters.AddWithValue("@AdminlastName", AdminLastName);
                cmd.Parameters.AddWithValue("@AdminPhoneId", AdminPhoneId);
                cmd.Parameters.AddWithValue("@AdminPhone", AdminPhone);
                cmd.Parameters.AddWithValue("@AdminEmailId", AdminEmailId);
                cmd.Parameters.AddWithValue("@AdminEmail", AdminEmail);

                cmd.Parameters.AddWithValue("@UserName", UserName);
                cmd.Parameters.AddWithValue("@Password", Pass);

                connection.Open();
                Comp_Id = Convert.ToInt32(cmd.ExecuteScalar());
            }
            catch (Exception ex)
            {
                DataAccess.Generatelog("Error in Sp_CreateGroupCompany: " + ex.Message);
            }
            finally
            {
                if (connection.State == ConnectionState.Open) connection.Close();
            }
            return Comp_Id;
        }



        //Group With NHI
        public static int CreateGroupNHI(int CompId, string GroupName, string CompName, string NHIDesc, string vacancies, string NHIWebSite, string Hsecho, string NHIRegion,
            int NumberOfBeds, string TradingName, string InvoiceBygroup, string Acceptpolicycharter,
            int NHITelphoneID, string NHITelphoneNo, int NHIEmailAddressId, string NHIEmailAddress,
            int CompAddrId, string CompAddr1, string CompAddr2, string CompAddr3, string CompCity, string CompState, string CompCountry,
            int NHIAddrId, string NHIAddr1, string NHIAddr2, string NHIAddr3, string NHICity, string NHIState,
            int CompPersId, string CompFirstName, string CompLastName, string CompTitle, int CompMobileId, string CompPhone, int CompEmailAddressId, string CompEmailAddress,
            int AdmPersId, string AdmFirstName, string AdmLastName, int AdmMobileId, string AdmPhone, int AdmEmailAddressId, string AdmEmailAddress, string AdmUserName, string AdmPassword,
            int RegPersId, string RegFirstName, string RegLastName, int RegMobileId, string RegMobileNo, int RegEmailAddressId, string RegEmailAddress,
            int DirPersId, string DirFirstName, string DirLastName, int DirMobileId, string DirMobileNo, int DirEmailAddressId, string DirEmailAddress,
            int AccPersId, string AccFirstName, string AccLastName, int AccMobileId, string AccMobileNo, int AccEmailAddressId, string AccEmailAddress,
            int AccAddrId, string AccAddr1, string AccAddr2, string AccAddr3, string AccCity, string AccState)
        {
            int compId = 0;
            SqlConnection connection = new SqlConnection(sCon);

            try
            {
                SqlCommand cmd = new SqlCommand("Sp_CreateGroupNHI", connection);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CompID", CompId);
                cmd.Parameters.AddWithValue("@GroupName", GroupName);
                cmd.Parameters.AddWithValue("@CompName", CompName);
                cmd.Parameters.AddWithValue("@NHIDesc", NHIDesc);
                cmd.Parameters.AddWithValue("@Vacancies", vacancies);
                cmd.Parameters.AddWithValue("@NHIWebSite", NHIWebSite);
                cmd.Parameters.AddWithValue("@Hsecho", Hsecho);
                cmd.Parameters.AddWithValue("@NHIregion", NHIRegion);
                cmd.Parameters.AddWithValue("@NumberOfBeds", NumberOfBeds);
                cmd.Parameters.AddWithValue("@TradingName", TradingName);
                cmd.Parameters.AddWithValue("@InvoicingByGroup", InvoiceBygroup);
                cmd.Parameters.AddWithValue("@Acceptpolicycharter", Acceptpolicycharter);

                cmd.Parameters.AddWithValue("@NHITelphoneID", NHITelphoneID);
                cmd.Parameters.AddWithValue("@NHITelphoneNo", NHITelphoneNo);

                //Company Phone and Email Address 
                cmd.Parameters.AddWithValue("@NHIEmailAddressId", NHIEmailAddressId);
                cmd.Parameters.AddWithValue("@NHIEmailAddress", NHIEmailAddress);

                //Company Address 
                cmd.Parameters.AddWithValue("@CompAddrId", CompAddrId);
                cmd.Parameters.AddWithValue("@CompAddr1", CompAddr1);
                cmd.Parameters.AddWithValue("@CompAddr2", CompAddr2);
                cmd.Parameters.AddWithValue("@CompAddr3", CompAddr3);
                cmd.Parameters.AddWithValue("@CompCity", CompCity);
                cmd.Parameters.AddWithValue("@CompState", CompState);
                cmd.Parameters.AddWithValue("@CompCountry", CompCountry);

                //NHI Address 
                cmd.Parameters.AddWithValue("@NHIAddrId", NHIAddrId);
                cmd.Parameters.AddWithValue("@NHIAddr1", NHIAddr1);
                cmd.Parameters.AddWithValue("@NHIAddr2", NHIAddr2);
                cmd.Parameters.AddWithValue("@NHIAddr3", NHIAddr3);
                cmd.Parameters.AddWithValue("@NHICity", NHICity);
                cmd.Parameters.AddWithValue("@NHIState", NHIState);
                //cmd.Parameters.AddWithValue("@NHICountry", NHICountry);

                //Company Details 
                cmd.Parameters.AddWithValue("@CompPersId", CompPersId);
                cmd.Parameters.AddWithValue("@CompFirstName", CompFirstName);
                cmd.Parameters.AddWithValue("@CompLastName", CompLastName);
                cmd.Parameters.AddWithValue("@CompTitle", CompTitle);
                cmd.Parameters.AddWithValue("@CompMobileId", CompMobileId);
                cmd.Parameters.AddWithValue("@CompMobileNo", CompPhone);
                cmd.Parameters.AddWithValue("@CompEmailAddressId", CompEmailAddressId);
                cmd.Parameters.AddWithValue("@CompEmailAddress", CompEmailAddress);

                //Administrator Person
                cmd.Parameters.AddWithValue("@AdmPersId", AdmPersId);
                cmd.Parameters.AddWithValue("@AdmFirstName", AdmFirstName);
                cmd.Parameters.AddWithValue("@AdmLastName", AdmLastName);
                //cmd.Parameters.AddWithValue("@AdmTitle", AdmTitle);
                cmd.Parameters.AddWithValue("@AdmMobileId", AdmMobileId);
                cmd.Parameters.AddWithValue("@AdmMobileNo", AdmPhone);
                cmd.Parameters.AddWithValue("@AdmEmailAddressId", AdmEmailAddressId);
                cmd.Parameters.AddWithValue("@AdmEmailAddress", AdmEmailAddress);
                cmd.Parameters.AddWithValue("@AdmUserName", AdmUserName);
                cmd.Parameters.AddWithValue("@AdmPassword", AdmPassword);

                //Register Person
                cmd.Parameters.AddWithValue("@RegPersId", RegPersId);
                cmd.Parameters.AddWithValue("@RegFirstName", RegFirstName);
                cmd.Parameters.AddWithValue("@RegLastName", RegLastName);
                cmd.Parameters.AddWithValue("@RegMobileId", RegMobileId);
                cmd.Parameters.AddWithValue("@RegMobileNo", RegMobileNo);
                cmd.Parameters.AddWithValue("@RegEmailAddressId", RegEmailAddressId);
                cmd.Parameters.AddWithValue("@RegEmailAddress", RegEmailAddress);

                //Director Person
                cmd.Parameters.AddWithValue("@DirPersId", DirPersId);
                cmd.Parameters.AddWithValue("@DirFirstName", DirFirstName);
                cmd.Parameters.AddWithValue("@DirLastName", DirLastName);
                cmd.Parameters.AddWithValue("@DirMobileId", DirMobileId);
                cmd.Parameters.AddWithValue("@DirMobileNo", DirMobileNo);
                cmd.Parameters.AddWithValue("@DirEmailAddressId", DirEmailAddressId);
                cmd.Parameters.AddWithValue("@DirEmailAddress", DirEmailAddress);

                //Account Person
                cmd.Parameters.AddWithValue("@AccPersId", AccPersId);
                cmd.Parameters.AddWithValue("@AccFirstName", AccFirstName);
                cmd.Parameters.AddWithValue("@AccLastName", AccLastName);
                cmd.Parameters.AddWithValue("@AccMobileId", AccMobileId);
                cmd.Parameters.AddWithValue("@AccMobileNo", AccMobileNo);
                cmd.Parameters.AddWithValue("@AccEmailAddressId", AccEmailAddressId);
                cmd.Parameters.AddWithValue("@AccEmailAddress", AccEmailAddress);
                //Account Address
                cmd.Parameters.AddWithValue("@AccAddrId", AccAddrId);
                cmd.Parameters.AddWithValue("@AccAddr1", AccAddr1);
                cmd.Parameters.AddWithValue("@AccAddr2", AccAddr2);
                cmd.Parameters.AddWithValue("@AccAddr3", AccAddr3);
                cmd.Parameters.AddWithValue("@AccCity", AccCity);
                cmd.Parameters.AddWithValue("@AccState", AccState);
                //cmd.Parameters.AddWithValue("@AccCountry", AccCountry);

                connection.Open();
                compId = Convert.ToInt32(cmd.ExecuteScalar());
            }
            catch (Exception ex)
            {
                DataAccess.Generatelog("Error in Sp_CreateGroupCompany: " + ex.Message);
            }
            finally
            {
                if (connection.State == ConnectionState.Open) connection.Close();
            }
            return compId;
        }


        //Group With NHI
        public static int CreateNHI(int CompId, int GroupId, string CompName, string NHIDesc, string vacancies, string NHIWebSite, string Hsecho, string NHIRegion,
            int NumberOfBeds, string Acceptpolicycharter,
            int NHITelphoneID, string NHITelphoneNo, int NHIEmailAddressId, string NHIEmailAddress,
            int NHIAddrId, string NHIAddr1, string NHIAddr2, string NHIAddr3, string NHICity, string NHIState,
            int AdmPersId, string AdmFirstName, string AdmLastName, int AdmMobileId, string AdmPhone, int AdmEmailAddressId, string AdmEmailAddress, string AdmUserName, string AdmPassword,
            int RegPersId, string RegFirstName, string RegLastName, int RegMobileId, string RegMobileNo, int RegEmailAddressId, string RegEmailAddress,
            int DirPersId, string DirFirstName, string DirLastName, int DirMobileId, string DirMobileNo, int DirEmailAddressId, string DirEmailAddress,
            int AccPersId, string AccFirstName, string AccLastName, int AccMobileId, string AccMobileNo, int AccEmailAddressId, string AccEmailAddress,
            int AccAddrId, string AccAddr1, string AccAddr2, string AccAddr3, string AccCity, string AccState)
        {
            int compId = 0;
            SqlConnection connection = new SqlConnection(sCon);

            try
            {
                SqlCommand cmd = new SqlCommand("Sp_CreateNHI", connection);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@CompID", CompId);
                cmd.Parameters.AddWithValue("@GroupCompId", GroupId);
                cmd.Parameters.AddWithValue("@CompName", CompName);
                cmd.Parameters.AddWithValue("@NHIDesc", NHIDesc);
                cmd.Parameters.AddWithValue("@Vacancies", vacancies);
                cmd.Parameters.AddWithValue("@NHIWebSite", NHIWebSite);
                cmd.Parameters.AddWithValue("@Hsecho", Hsecho);
                cmd.Parameters.AddWithValue("@NHIregion", NHIRegion);
                cmd.Parameters.AddWithValue("@NumberOfBeds", NumberOfBeds);
                cmd.Parameters.AddWithValue("@Acceptpolicycharter", Acceptpolicycharter);
                cmd.Parameters.AddWithValue("@NHITelphoneID", NHITelphoneID);
                cmd.Parameters.AddWithValue("@NHITelphoneNo", NHITelphoneNo);
                cmd.Parameters.AddWithValue("@NHIEmailAddressId", NHIEmailAddressId);
                cmd.Parameters.AddWithValue("@NHIEmailAddress", NHIEmailAddress);
                //NHI Address 
                cmd.Parameters.AddWithValue("@NHIAddrId", NHIAddrId);
                cmd.Parameters.AddWithValue("@NHIAddr1", NHIAddr1);
                cmd.Parameters.AddWithValue("@NHIAddr2", NHIAddr2);
                cmd.Parameters.AddWithValue("@NHIAddr3", NHIAddr3);
                cmd.Parameters.AddWithValue("@NHICity", NHICity);
                cmd.Parameters.AddWithValue("@NHIState", NHIState);
                //Company Details 
                cmd.Parameters.AddWithValue("@AdmPersId", AdmPersId);
                cmd.Parameters.AddWithValue("@AdmFirstName", AdmFirstName);
                cmd.Parameters.AddWithValue("@AdmLastName", AdmLastName);
                cmd.Parameters.AddWithValue("@AdmMobileId", AdmMobileId);
                cmd.Parameters.AddWithValue("@AdmMobileNo", AdmPhone);
                cmd.Parameters.AddWithValue("@AdmEmailAddressId", AdmEmailAddressId);
                cmd.Parameters.AddWithValue("@AdmEmailAddress", AdmEmailAddress);
                cmd.Parameters.AddWithValue("@AdmUserName", AdmUserName);
                cmd.Parameters.AddWithValue("@AdmPassword", AdmPassword);
                //Register Person
                cmd.Parameters.AddWithValue("@RegPersId", RegPersId);
                cmd.Parameters.AddWithValue("@RegFirstName", RegFirstName);
                cmd.Parameters.AddWithValue("@RegLastName", RegLastName);
                cmd.Parameters.AddWithValue("@RegMobileId", RegMobileId);
                cmd.Parameters.AddWithValue("@RegMobileNo", RegMobileNo);
                cmd.Parameters.AddWithValue("@RegEmailAddressId", RegEmailAddressId);
                cmd.Parameters.AddWithValue("@RegEmailAddress", RegEmailAddress);
                //Director Person
                cmd.Parameters.AddWithValue("@DirPersId", DirPersId);
                cmd.Parameters.AddWithValue("@DirFirstName", DirFirstName);
                cmd.Parameters.AddWithValue("@DirLastName", DirLastName);
                cmd.Parameters.AddWithValue("@DirMobileId", DirMobileId);
                cmd.Parameters.AddWithValue("@DirMobileNo", DirMobileNo);
                cmd.Parameters.AddWithValue("@DirEmailAddressId", DirEmailAddressId);
                cmd.Parameters.AddWithValue("@DirEmailAddress", DirEmailAddress);
                //Account Person
                cmd.Parameters.AddWithValue("@AccPersId", AccPersId);
                cmd.Parameters.AddWithValue("@AccFirstName", AccFirstName);
                cmd.Parameters.AddWithValue("@AccLastName", AccLastName);
                cmd.Parameters.AddWithValue("@AccMobileId", AccMobileId);
                cmd.Parameters.AddWithValue("@AccMobileNo", AccMobileNo);
                cmd.Parameters.AddWithValue("@AccEmailAddressId", AccEmailAddressId);
                cmd.Parameters.AddWithValue("@AccEmailAddress", AccEmailAddress);
                //Account Address
                cmd.Parameters.AddWithValue("@AccAddrId", AccAddrId);
                cmd.Parameters.AddWithValue("@AccAddr1", AccAddr1);
                cmd.Parameters.AddWithValue("@AccAddr2", AccAddr2);
                cmd.Parameters.AddWithValue("@AccAddr3", AccAddr3);
                cmd.Parameters.AddWithValue("@AccCity", AccCity);
                cmd.Parameters.AddWithValue("@AccState", AccState);

                connection.Open();
                compId = Convert.ToInt32(cmd.ExecuteScalar());
            }
            catch (Exception ex)
            {
                DataAccess.Generatelog("Error in Sp_CreateNHI: " + ex.Message);
            }
            finally
            {
                if (connection.State == ConnectionState.Open) connection.Close();
            }
            return compId;
        }


        //Get Group with Nusing Home Details 
        public static DataSet Sp_GetNursingHomeSummary(int compId)
        {

            DataSet ds = new DataSet();
            SqlDataAdapter da = new SqlDataAdapter();
            SqlConnection connection = new SqlConnection(sCon);

            try
            {
                SqlCommand cmd = new SqlCommand("Sp_GetNursingHomeSummary", connection);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CompId", compId);

                connection.Open();
                da.SelectCommand = cmd;
                da.Fill(ds);
            }
            catch (Exception ex)
            {
                DataAccess.Generatelog("Error in Sp_GetNursingHomeSummary: " + ex.Message);
            }
            finally
            {
                if (connection.State == ConnectionState.Open) connection.Close();
            }
            return ds;

        }


        #endregion

        #region Person and LogIn
        /// <summary>
        /// 
        /// </summary>
        /// <param name="_userName">user name</param>
        /// <param name="_password">password</param>
        /// <returns>Person and company data</returns>
        public static DataSet Sp_ValidatePortalUser(string _userName, string _password)
        {

            DataSet ds = new DataSet();
            SqlDataAdapter da = new SqlDataAdapter();
            SqlConnection connection = new SqlConnection(sCon);

            try
            {
                SqlCommand cmd = new SqlCommand("Sp_ValidatePortalUser", connection);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@UserName", _userName);
                cmd.Parameters.AddWithValue("@Password", _password);
                connection.Open();
                da.SelectCommand = cmd;
                da.Fill(ds);
            }
            catch (Exception ex)
            {
                DataAccess.Generatelog("Error in Sp_ValidatePortalUser: " + ex.Message);
            }
            finally
            {
                if (connection.State == ConnectionState.Open) connection.Close();
            }
            return ds;

        }

        public static DataTable ForgotPassword(string UserName, string EmailAddress)
        {
            SqlConnection connection = new SqlConnection(sCon);
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter();

            try
            {
                SqlCommand cmd = new SqlCommand("Sp_ForgotPassword", connection);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@UserName", UserName);
                cmd.Parameters.AddWithValue("@EmailAddress", EmailAddress);

                da.SelectCommand = cmd;
                da.Fill(dt);
            }
            catch (Exception ex)
            {
                dt = new DataTable();
                DataAccess.Generatelog("Error in Sp_ForgotPassword: " + ex.Message);
            }
            finally
            {
                if (connection.State == ConnectionState.Open) connection.Close();
            }

            return dt;
        }

        public static int ChangePassword(int PersonId, string Password)
        {
            int returnStatus = 0;
            SqlConnection connection = new SqlConnection(sCon);

            try
            {
                SqlCommand cmd = new SqlCommand("Sp_ChangePassword", connection);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@PersonId", PersonId);
                cmd.Parameters.AddWithValue("@Password", Password);
                connection.Open();
                returnStatus = Convert.ToInt32(cmd.ExecuteScalar());

            }
            catch (Exception ex)
            {
                DataAccess.Generatelog("Error in UpdateOppoTotals : " + ex.Message);
            }
            finally
            {
                if (connection.State == ConnectionState.Open) connection.Close();
            }
            return returnStatus;
        }

        /// <summary>
        /// Create Person ,address ,phone number nad email address records.
        /// </summary>
        /// <param name="compId"></param>
        /// <param name="FirstName"></param>
        /// <param name="LastName"></param>
        /// <param name="Role"></param>
        /// <param name="EmailAddress"></param>
        /// <param name="PhoneNumber"></param>
        /// <param name="Addr1"></param>
        /// <param name="Addr2"></param>
        /// <param name="Addr3"></param>
        /// <param name="City"></param>
        /// <param name="Country"></param>
        /// <returns></returns>
        public static int CreatePersonData(int compId, int PersonId, string FirstName, string LastName, string Role, string EmailAddress, string PhoneNumber,
            string AddrType, string Addr1, string Addr2, string Addr3, string City, string State, string Country)
        {
            int returnStatus = 0;
            SqlConnection connection = new SqlConnection(sCon);

            try
            {
                if (string.IsNullOrEmpty(PhoneNumber))
                    PhoneNumber = "";

                if (string.IsNullOrEmpty(Addr1))
                    Addr1 = "";
                if (string.IsNullOrEmpty(Addr2))
                    Addr2 = "";

                if (string.IsNullOrEmpty(Addr3))
                    Addr3 = "";

                if (string.IsNullOrEmpty(City))
                    City = "";

                if (string.IsNullOrEmpty(State))
                    State = "";

                if (string.IsNullOrEmpty(Country))
                    Country = "";

                SqlCommand cmd = new SqlCommand("spCreatePersonPhoneEmail", connection);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Compid", compId);
                cmd.Parameters.AddWithValue("@PersonId", PersonId);
                cmd.Parameters.AddWithValue("@FirsName", FirstName);
                cmd.Parameters.AddWithValue("@LastName", LastName);
                cmd.Parameters.AddWithValue("@Role", Role);
                cmd.Parameters.AddWithValue("@EmailAddress", EmailAddress);
                cmd.Parameters.AddWithValue("@PhoneNumber", PhoneNumber);
                cmd.Parameters.AddWithValue("@AddrType", AddrType);
                cmd.Parameters.AddWithValue("@Address1", Addr1);
                cmd.Parameters.AddWithValue("@Address2", Addr2);
                cmd.Parameters.AddWithValue("@Address3", Addr3);
                cmd.Parameters.AddWithValue("@City", City);
                cmd.Parameters.AddWithValue("@County", State);
                cmd.Parameters.AddWithValue("@Country", Country);
                connection.Open();
                returnStatus = Convert.ToInt32(cmd.ExecuteScalar());

            }
            catch (Exception ex)
            {
                DataAccess.Generatelog("Error in UpdateOppoTotals : " + ex.Message);
            }
            finally
            {
                if (connection.State == ConnectionState.Open) connection.Close();
            }
            return returnStatus;
        }

        /// <summary>
        /// Created by RK on 21st Dec,2017: To Set default Portal access for Portal admin and default peron of company.
        /// </summary>
        /// <param name="compId">Company Id</param>
        /// <returns></returns>
        public static int SetDefaultPersonPolicy(int compId)
        {
            int returnStatus = 0;
            SqlConnection connection = new SqlConnection(sCon);

            try
            {
                SqlCommand cmd = new SqlCommand("SP_SetDefaultPersonPolicy", connection);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CompId", compId);
                connection.Open();
                returnStatus = cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                DataAccess.Generatelog("Error in SetDefaultPersonPolicy: " + ex.Message);
            }
            finally
            {
                if (connection.State == ConnectionState.Open) connection.Close();
            }
            return returnStatus;
        }


        public static int PortalAccessPerson(int compId, int PersonId, string FirstName, string LastName, string Role, string Title, int EmailId, string EmailAddress, int PhoneId, string PhoneNumber,
            char Regulation, char Funding, char Financial, char Representation, char Training, char Recruitment, char Gardavetting, char Clinical,
            char Marketing, char Hr, char Business, char Procurement, char Accounts, char NHIMeetings, char NHIEvents,char NHITraining)
        {
            int _persId = 0;
            SqlConnection connection = new SqlConnection(sCon);

            try
            {
                SqlCommand cmd = new SqlCommand("Sp_PortalAccessPerson", connection);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@PersId", PersonId);
                cmd.Parameters.AddWithValue("@CompId", compId);
                cmd.Parameters.AddWithValue("@FirstName", FirstName);
                cmd.Parameters.AddWithValue("@LastName", LastName);
                cmd.Parameters.AddWithValue("@Title", Title);
                cmd.Parameters.AddWithValue("@Role", Role);
                cmd.Parameters.AddWithValue("@PhoneId", PhoneId);
                cmd.Parameters.AddWithValue("@PhoneNumber", PhoneNumber);
                cmd.Parameters.AddWithValue("@EmailId", EmailId);
                cmd.Parameters.AddWithValue("@EmailAddress", EmailAddress);

                cmd.Parameters.AddWithValue("@Regulation", Regulation);
                cmd.Parameters.AddWithValue("@Funding", Funding);
                cmd.Parameters.AddWithValue("@Financial", Financial);
                cmd.Parameters.AddWithValue("@Representation", Representation);
                cmd.Parameters.AddWithValue("@Training", Training);
                cmd.Parameters.AddWithValue("@Recruitment", Recruitment);
                cmd.Parameters.AddWithValue("@Gardavetting", Gardavetting);
                cmd.Parameters.AddWithValue("@Clinical", Clinical);
                cmd.Parameters.AddWithValue("@Marketing", Marketing);
                cmd.Parameters.AddWithValue("@Hr", Hr);
                cmd.Parameters.AddWithValue("@Business", Business);
                cmd.Parameters.AddWithValue("@Procurement", Procurement);
                cmd.Parameters.AddWithValue("@Accounts", Accounts);
                cmd.Parameters.AddWithValue("@NHIMeetings", NHIMeetings);
                cmd.Parameters.AddWithValue("@NHIEvents", NHIEvents);
                cmd.Parameters.AddWithValue("@nhitraining", NHITraining);
                connection.Open();
                //_persId = cmd.ExecuteNonQuery();
                _persId = (int)cmd.ExecuteScalar();

            }
            catch (Exception ex)
            {
                DataAccess.Generatelog("Error in Sp_PortalAccessPerson : " + ex.Message);
            }
            finally
            {
                if (connection.State == ConnectionState.Open) connection.Close();
            }
            return _persId;
        }

        public static int PortalAccessPerson(int compId, int PersonId, string FirstName, string LastName, string Role, string Title, int EmailId, string EmailAddress, int PhoneId, string PhoneNumber,
          char Regulation, char Funding, char Financial, char Representation, char Training, char Recruitment, char Gardavetting, char Clinical,
          char Marketing, char Hr, char Business, char Procurement, char Accounts, char NHIMeetings, char NHIEvents, char NHITraining, char NHIActCordinator)
        {
            int _persId = 0;
            SqlConnection connection = new SqlConnection(sCon);

            try
            {
                SqlCommand cmd = new SqlCommand("Sp_PortalAccessPersonNew", connection);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@PersId", PersonId);
                cmd.Parameters.AddWithValue("@CompId", compId);
                cmd.Parameters.AddWithValue("@FirstName", FirstName);
                cmd.Parameters.AddWithValue("@LastName", LastName);
                cmd.Parameters.AddWithValue("@Title", Title);
                cmd.Parameters.AddWithValue("@Role", Role);
                cmd.Parameters.AddWithValue("@PhoneId", PhoneId);
                cmd.Parameters.AddWithValue("@PhoneNumber", PhoneNumber);
                cmd.Parameters.AddWithValue("@EmailId", EmailId);
                cmd.Parameters.AddWithValue("@EmailAddress", EmailAddress);

                cmd.Parameters.AddWithValue("@Regulation", Regulation);
                cmd.Parameters.AddWithValue("@Funding", Funding);
                cmd.Parameters.AddWithValue("@Financial", Financial);
                cmd.Parameters.AddWithValue("@Representation", Representation);
                cmd.Parameters.AddWithValue("@Training", Training);
                cmd.Parameters.AddWithValue("@Recruitment", Recruitment);
                cmd.Parameters.AddWithValue("@Gardavetting", Gardavetting);
                cmd.Parameters.AddWithValue("@Clinical", Clinical);
                cmd.Parameters.AddWithValue("@Marketing", Marketing);
                cmd.Parameters.AddWithValue("@Hr", Hr);
                cmd.Parameters.AddWithValue("@Business", Business);
                cmd.Parameters.AddWithValue("@Procurement", Procurement);
                cmd.Parameters.AddWithValue("@Accounts", Accounts);
                cmd.Parameters.AddWithValue("@NHIMeetings", NHIMeetings);
                cmd.Parameters.AddWithValue("@NHIEvents", NHIEvents);
                cmd.Parameters.AddWithValue("@nhitraining", NHITraining);
                cmd.Parameters.AddWithValue("@NHIActCordinator", NHIActCordinator);
                connection.Open();
                //_persId = cmd.ExecuteNonQuery();
                _persId = (int)cmd.ExecuteScalar();

            }
            catch (Exception ex)
            {
                DataAccess.Generatelog("Error in Sp_PortalAccessPerson : " + ex.Message);
            }
            finally
            {
                if (connection.State == ConnectionState.Open) connection.Close();
            }
            return _persId;
        }


        public static DataTable GetPortalAccessPerson(int compId, int PersId)
        {
            SqlConnection connection = new SqlConnection(sCon);
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter();

            try
            {
                SqlCommand cmd = new SqlCommand("Sp_GetPortalAccessPerson", connection);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@compId", compId);
                cmd.Parameters.AddWithValue("@PersId", PersId);
                da.SelectCommand = cmd;
                da.Fill(dt);
            }
            catch (Exception ex)
            {
                dt = new DataTable();
                DataAccess.Generatelog("Error in GetPortalAccessPerson: " + ex.Message);
            }
            finally
            {
                if (connection.State == ConnectionState.Open) connection.Close();
            }

            return dt;
        }

        public static string UpdatePortalAccessPerson(int PersId, string UserName, string Password,string Status, char IsEnable,char GroupDetails, char MyNursingHome, char MyPeopleAdmin,
            char MyVetting, char MyPayment, char MyRecruitment, char MyEvents, char MyTraining, char MyQueries, char DownloadVettingDisclosure)
        {
            string sReturn = "";
            SqlConnection connection = new SqlConnection(sCon);

            try
            {
                SqlCommand cmd = new SqlCommand("Sp_UpdtPortalAccessPerson", connection);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@PersId", PersId);
                cmd.Parameters.AddWithValue("@UserName", UserName);
                cmd.Parameters.AddWithValue("@Password", Password);
                cmd.Parameters.AddWithValue("@Status", Status);
                cmd.Parameters.AddWithValue("@IsEnable", IsEnable);
                
                cmd.Parameters.AddWithValue("@GroupDetails", GroupDetails);
                cmd.Parameters.AddWithValue("@MyNursingHome", MyNursingHome);
                cmd.Parameters.AddWithValue("@MyPeopleAdmin", MyPeopleAdmin);
                cmd.Parameters.AddWithValue("@MyVetting", MyVetting);
                cmd.Parameters.AddWithValue("@MyPayment", MyPayment);
                cmd.Parameters.AddWithValue("@MyRecruitment", MyRecruitment);
                cmd.Parameters.AddWithValue("@MyEvents", MyEvents);
                cmd.Parameters.AddWithValue("@MyTraining", MyTraining);
                cmd.Parameters.AddWithValue("@MyQueries", MyQueries);
                //--MNP
                cmd.Parameters.AddWithValue("@DownloadVettingDisclosure", DownloadVettingDisclosure);
                //--MNP

                connection.Open();
                //_persId = cmd.ExecuteNonQuery();
                sReturn = (string)cmd.ExecuteScalar();
            }
            catch (Exception ex)
            {
                DataAccess.Generatelog("Error in Sp_PortalAccessPerson : " + ex.Message);
            }
            finally
            {
                if (connection.State == ConnectionState.Open) connection.Close();
            }
            return sReturn;
        }
    
        //VS
        public static string UpdatePortalAndPerson(int PersId, string UserName, string Password, string Status, char IsEnable, char GroupDetails, char MyNursingHome, char MyPeopleAdmin,
           char MyVetting, char MyPayment, char MyRecruitment, char MyEvents, char MyTraining, char MyQueries, char DownloadVettingDisclosure, int compId,string FirstName, string LastName, string Role, string Title, int EmailId, string EmailAddress, int PhoneId, string PhoneNumber,
            char Regulation, char Funding, char Financial, char Representation, char Training, char Recruitment, char Gardavetting, char Clinical,
            char Marketing, char Hr, char Business, char Procurement, char Accounts, char NHIMeetings, char NHIEvents,char NHITraining)
        {
            string sReturn = "";
            SqlConnection connection = new SqlConnection(sCon);

            try
            {
                SqlCommand cmd = new SqlCommand("Sp_UpdtPortalAndPerson", connection);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@PersId", PersId);
                cmd.Parameters.AddWithValue("@UserName", UserName);
                cmd.Parameters.AddWithValue("@Password", Password);
                cmd.Parameters.AddWithValue("@Status", Status);
                cmd.Parameters.AddWithValue("@IsEnable", IsEnable);

                cmd.Parameters.AddWithValue("@GroupDetails", GroupDetails);
                cmd.Parameters.AddWithValue("@MyNursingHome", MyNursingHome);
                cmd.Parameters.AddWithValue("@MyPeopleAdmin", MyPeopleAdmin);
                cmd.Parameters.AddWithValue("@MyVetting", MyVetting);
                cmd.Parameters.AddWithValue("@MyPayment", MyPayment);
                cmd.Parameters.AddWithValue("@MyRecruitment", MyRecruitment);
                cmd.Parameters.AddWithValue("@MyEvents", MyEvents);
                cmd.Parameters.AddWithValue("@MyTraining", MyTraining);
                cmd.Parameters.AddWithValue("@MyQueries", MyQueries);
               
                cmd.Parameters.AddWithValue("@DownloadVettingDisclosure", DownloadVettingDisclosure);

                cmd.Parameters.AddWithValue("@CompId", compId);
                cmd.Parameters.AddWithValue("@FirstName", FirstName);
                cmd.Parameters.AddWithValue("@LastName", LastName);
                cmd.Parameters.AddWithValue("@Title", Title);
                cmd.Parameters.AddWithValue("@Role", Role);
                cmd.Parameters.AddWithValue("@PhoneId", PhoneId);
                cmd.Parameters.AddWithValue("@PhoneNumber", PhoneNumber);
                cmd.Parameters.AddWithValue("@EmailId", EmailId);
                cmd.Parameters.AddWithValue("@EmailAddress", EmailAddress);

                cmd.Parameters.AddWithValue("@Regulation", Regulation);
                cmd.Parameters.AddWithValue("@Funding", Funding);
                cmd.Parameters.AddWithValue("@Financial", Financial);
                cmd.Parameters.AddWithValue("@Representation", Representation);
                cmd.Parameters.AddWithValue("@Training", Training);
                cmd.Parameters.AddWithValue("@Recruitment", Recruitment);
                cmd.Parameters.AddWithValue("@Gardavetting", Gardavetting);
                cmd.Parameters.AddWithValue("@Clinical", Clinical);
                cmd.Parameters.AddWithValue("@Marketing", Marketing);
                cmd.Parameters.AddWithValue("@Hr", Hr);
                cmd.Parameters.AddWithValue("@Business", Business);
                cmd.Parameters.AddWithValue("@Procurement", Procurement);
                cmd.Parameters.AddWithValue("@Accounts", Accounts);
                cmd.Parameters.AddWithValue("@NHIMeetings", NHIMeetings);
                cmd.Parameters.AddWithValue("@NHIEvents", NHIEvents);
                cmd.Parameters.AddWithValue("@nhitraining", NHITraining);
                connection.Open();
                //_persId = cmd.ExecuteNonQuery();
                sReturn = (string)cmd.ExecuteScalar();
            }
            catch (Exception ex)
            {
                DataAccess.Generatelog("Error in Sp_PortalAccessPerson : " + ex.Message);
            }
            finally
            {
                if (connection.State == ConnectionState.Open) connection.Close();
            }
            return sReturn;
        }

        public static string UpdatePortalAndPerson(int PersId, string UserName, string Password, string Status, char IsEnable, char GroupDetails, char MyNursingHome, char MyPeopleAdmin,
          char MyVetting, char MyPayment, char MyRecruitment, char MyEvents, char MyTraining, char MyQueries, char DownloadVettingDisclosure, int compId, string FirstName, string LastName, string Role, string Title, int EmailId, string EmailAddress, int PhoneId, string PhoneNumber,
           char Regulation, char Funding, char Financial, char Representation, char Training, char Recruitment, char Gardavetting, char Clinical,
           char Marketing, char Hr, char Business, char Procurement, char Accounts, 
           char NHIMeetings, char NHIEvents, char NHITraining, char NHIActCordinator)
        {
            string sReturn = "";
            SqlConnection connection = new SqlConnection(sCon);

            try
            {
                SqlCommand cmd = new SqlCommand("Sp_UpdtPortalAndPersonNew", connection);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@PersId", PersId);
                cmd.Parameters.AddWithValue("@UserName", UserName);
                cmd.Parameters.AddWithValue("@Password", Password);
                cmd.Parameters.AddWithValue("@Status", Status);
                cmd.Parameters.AddWithValue("@IsEnable", IsEnable);

                cmd.Parameters.AddWithValue("@GroupDetails", GroupDetails);
                cmd.Parameters.AddWithValue("@MyNursingHome", MyNursingHome);
                cmd.Parameters.AddWithValue("@MyPeopleAdmin", MyPeopleAdmin);
                cmd.Parameters.AddWithValue("@MyVetting", MyVetting);
                cmd.Parameters.AddWithValue("@MyPayment", MyPayment);
                cmd.Parameters.AddWithValue("@MyRecruitment", MyRecruitment);
                cmd.Parameters.AddWithValue("@MyEvents", MyEvents);
                cmd.Parameters.AddWithValue("@MyTraining", MyTraining);
                cmd.Parameters.AddWithValue("@MyQueries", MyQueries);

                cmd.Parameters.AddWithValue("@DownloadVettingDisclosure", DownloadVettingDisclosure);

                cmd.Parameters.AddWithValue("@CompId", compId);
                cmd.Parameters.AddWithValue("@FirstName", FirstName);
                cmd.Parameters.AddWithValue("@LastName", LastName);
                cmd.Parameters.AddWithValue("@Title", Title);
                cmd.Parameters.AddWithValue("@Role", Role);
                cmd.Parameters.AddWithValue("@PhoneId", PhoneId);
                cmd.Parameters.AddWithValue("@PhoneNumber", PhoneNumber);
                cmd.Parameters.AddWithValue("@EmailId", EmailId);
                cmd.Parameters.AddWithValue("@EmailAddress", EmailAddress);

                cmd.Parameters.AddWithValue("@Regulation", Regulation);
                cmd.Parameters.AddWithValue("@Funding", Funding);
                cmd.Parameters.AddWithValue("@Financial", Financial);
                cmd.Parameters.AddWithValue("@Representation", Representation);
                cmd.Parameters.AddWithValue("@Training", Training);
                cmd.Parameters.AddWithValue("@Recruitment", Recruitment);
                cmd.Parameters.AddWithValue("@Gardavetting", Gardavetting);
                cmd.Parameters.AddWithValue("@Clinical", Clinical);
                cmd.Parameters.AddWithValue("@Marketing", Marketing);
                cmd.Parameters.AddWithValue("@Hr", Hr);
                cmd.Parameters.AddWithValue("@Business", Business);
                cmd.Parameters.AddWithValue("@Procurement", Procurement);
                cmd.Parameters.AddWithValue("@Accounts", Accounts);
                cmd.Parameters.AddWithValue("@NHIMeetings", NHIMeetings);
                cmd.Parameters.AddWithValue("@NHIEvents", NHIEvents);
                cmd.Parameters.AddWithValue("@nhitraining", NHITraining);
                cmd.Parameters.AddWithValue("@NHIActCordinator", NHIActCordinator);
                connection.Open();
                //_persId = cmd.ExecuteNonQuery();
                sReturn = (string)cmd.ExecuteScalar();
            }
            catch (Exception ex)
            {
                DataAccess.Generatelog("Error in Sp_PortalAccessPerson : " + ex.Message);
            }
            finally
            {
                if (connection.State == ConnectionState.Open) connection.Close();
            }
            return sReturn;
        }


        //VS
        public static string Sp_UpdatPeopleStatus(int PersId, string UserName, string Password, char IsEnable, string Status, char GroupDetails, char MyNursingHome, char MyPeopleAdmin,
           char MyVetting, char MyPayment, char MyRecruitment, char MyEvents, char MyTraining, char MyQueries, char DownloadVettingDisclosure, char Regulation,
            char Financial, char Representation, char Training, char Recruitment, char Gardavetting, char Clinical,
    char Marketing, char Hr, char Accounts, char NHIMeetings, char NHIEvents)
        {
            string sReturn = "";
            SqlConnection connection = new SqlConnection(sCon);

            try
            {
                SqlCommand cmd = new SqlCommand("Sp_UpdatPeopleStatus", connection);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@PersId", PersId);
                cmd.Parameters.AddWithValue("@UserName", UserName);
                cmd.Parameters.AddWithValue("@Password", Password);
                cmd.Parameters.AddWithValue("@IsEnable", IsEnable);
                cmd.Parameters.AddWithValue("@Status", Status);
                cmd.Parameters.AddWithValue("@GroupDetails", GroupDetails);
                cmd.Parameters.AddWithValue("@MyNursingHome", MyNursingHome);
                cmd.Parameters.AddWithValue("@MyPeopleAdmin", MyPeopleAdmin);
                cmd.Parameters.AddWithValue("@MyVetting", MyVetting);
                cmd.Parameters.AddWithValue("@MyPayment", MyPayment);
                cmd.Parameters.AddWithValue("@MyRecruitment", MyRecruitment);
                cmd.Parameters.AddWithValue("@MyEvents", MyEvents);
                cmd.Parameters.AddWithValue("@MyTraining", MyTraining);
                cmd.Parameters.AddWithValue("@MyQueries", MyQueries);
                //--MNP
                cmd.Parameters.AddWithValue("@DownloadVettingDisclosure", DownloadVettingDisclosure);
                //--MNP
                cmd.Parameters.AddWithValue("@Regulation", Regulation);
                cmd.Parameters.AddWithValue("@Financial", Financial);
                cmd.Parameters.AddWithValue("@Representation", Representation);
                cmd.Parameters.AddWithValue("@Training", Training);
                cmd.Parameters.AddWithValue("@Recruitment", Recruitment);
                cmd.Parameters.AddWithValue("@Gardavetting", Gardavetting);
                cmd.Parameters.AddWithValue("@Clinical", Clinical);
                cmd.Parameters.AddWithValue("@Marketing", Marketing);
                cmd.Parameters.AddWithValue("@Hr", Hr);
                cmd.Parameters.AddWithValue("@Accounts", Accounts);
                cmd.Parameters.AddWithValue("@NHIMeetings", NHIMeetings);
                cmd.Parameters.AddWithValue("@NHIEvents", NHIEvents);
                connection.Open();
                //_persId = cmd.ExecuteNonQuery();
                sReturn = (string)cmd.ExecuteScalar();
            }
            catch (Exception ex)
            {
                DataAccess.Generatelog("Error in Sp_PortalAccessPerson : " + ex.Message);
            }
            finally
            {
                if (connection.State == ConnectionState.Open) connection.Close();
            }
            return sReturn;
        }
        //VS
        public static string UpdatePeopleList(int PersId, int EmailId, string EmailAddress, char Regulation, char Representation, char Training, char Financial,
            char Recruitment, char Gardavetting, char Clinical, char Marketing, char Hr, char Accounts, char NHIMeetings, char NHIEvents)
        {
            //UpdtPeopleList
            string sReturn = "";
            SqlConnection connection = new SqlConnection(sCon);

            try
            {
                SqlCommand cmd = new SqlCommand("Sp_UpdtPeopleList", connection);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@PersId", PersId);
                cmd.Parameters.AddWithValue("@EmailIdId", EmailId);
                cmd.Parameters.AddWithValue("@EmailAddress", EmailAddress);
                cmd.Parameters.AddWithValue("@Regulation", Regulation);
                cmd.Parameters.AddWithValue("@Recruitment", Recruitment);
                cmd.Parameters.AddWithValue("@Clinical", Clinical);
                cmd.Parameters.AddWithValue("@Financial", Financial);
                cmd.Parameters.AddWithValue("@Accounts", Accounts);
                cmd.Parameters.AddWithValue("@Hr", Hr);
                cmd.Parameters.AddWithValue("@Gardavetting", Gardavetting);
                cmd.Parameters.AddWithValue("@Representation", Representation);
                cmd.Parameters.AddWithValue("@NHIevents", NHIEvents);
                cmd.Parameters.AddWithValue("@Training", Training);
                cmd.Parameters.AddWithValue("@Marketing", Marketing);
                cmd.Parameters.AddWithValue("@NHImeetings", NHIMeetings);

                connection.Open();
                sReturn = (string)cmd.ExecuteScalar();
            }
            catch (Exception ex)
            {
                DataAccess.Generatelog("Error in Sp_PortalAccessPerson : " + ex.Message);
            }
            finally
            {
                if (connection.State == ConnectionState.Open) connection.Close();
            }
            return sReturn;
        }


        public static string UpdatePeopleList(int PersId, int EmailId, string EmailAddress, char Regulation, char Representation, char Training, char Financial,
            char Recruitment, char Gardavetting, char Clinical, char Marketing, char Hr, char Accounts, char NHIMeetings, char NHIEvents,
            char NHIActCordinator, char NHITraining)
        {
            //UpdtPeopleList
            string sReturn = "";
            SqlConnection connection = new SqlConnection(sCon);

            try
            {
                SqlCommand cmd = new SqlCommand("Sp_UpdtPeopleListNew", connection);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@PersId", PersId);
                cmd.Parameters.AddWithValue("@EmailIdId", EmailId);
                cmd.Parameters.AddWithValue("@EmailAddress", EmailAddress);
                cmd.Parameters.AddWithValue("@Regulation", Regulation);
                cmd.Parameters.AddWithValue("@Recruitment", Recruitment);
                cmd.Parameters.AddWithValue("@Clinical", Clinical);
                cmd.Parameters.AddWithValue("@Financial", Financial);
                cmd.Parameters.AddWithValue("@Accounts", Accounts);
                cmd.Parameters.AddWithValue("@Hr", Hr);
                cmd.Parameters.AddWithValue("@Gardavetting", Gardavetting);
                cmd.Parameters.AddWithValue("@Representation", Representation);
                cmd.Parameters.AddWithValue("@NHIevents", NHIEvents);
                cmd.Parameters.AddWithValue("@Training", Training);
                cmd.Parameters.AddWithValue("@Marketing", Marketing);
                cmd.Parameters.AddWithValue("@NHImeetings", NHIMeetings);
                cmd.Parameters.AddWithValue("@NHIActCordinator", NHIActCordinator);
                cmd.Parameters.AddWithValue("@NHITraining", NHITraining);

                connection.Open();
                sReturn = (string)cmd.ExecuteScalar();
            }
            catch (Exception ex)
            {
                DataAccess.Generatelog("Error in Sp_PortalAccessPerson : " + ex.Message);
            }
            finally
            {
                if (connection.State == ConnectionState.Open) connection.Close();
            }
            return sReturn;
        }

        #endregion

        #region Garda Vetting
        /// <summary>
        /// Insert garda Vetting
        /// </summary>
        /// <param name="_compId"></param>
        /// <param name="_nhiId"></param>
        /// <param name="_persId"></param>
        /// <param name="_appType"></param>
        /// <param name="_fName"></param>
        /// <param name="_mName"></param>
        /// <param name="_lName"></param>
        /// <param name="_dob"></param>
        /// <param name="_email"></param>
        /// <param name="_contactNo"></param>
        /// <param name="_parentEmail"></param>
        /// <param name="_parentContactNo"></param>
        /// <param name="_jobTitle"></param>
        /// <param name="_amountToPaid"></param>
        /// <param name="_ofNoFixedAbode"></param>
        /// <param name="_line1"></param>
        /// <param name="_line2"></param>
        /// <param name="_line3"></param>
        /// <param name="_line4"></param>
        /// <param name="_line5"></param>
        /// <param name="_postCode"></param>
        /// <param name="_affOrg"></param>
        /// <param name="_declarationofConsent1"></param>
        /// <param name="_declarationofConsent2"></param>
        /// <param name="_dateOfConsent"></param>
        /// <param name="_dateOfConsent1"></param>
        /// <param name="_status"></param>
        /// <returns></returns>
        public static int _InsertVettingRecord(int _vettingId, int _compId, int _nhiId, int _persId, string _appType, string _fName, string _mName, string _lName, DateTime _dob,
            string _email, string _contactNo, string _parentEmail, string _parentContactNo, string _jobTitle, double _amountToPaid, char _ofNoFixedAbode,
            string _line1, string _line2, string _line3, string _line4, string _line5, string _postCode, string _affOrg,
            char _declarationofConsent1, char _declarationofConsent2, DateTime _dateOfConsent, char _dateOfConsent1, string _actionType)
        {
            int _VettingId = 0;
            SqlConnection connection = new SqlConnection(sCon);

            try
            {
                SqlCommand cmd = new SqlCommand("SP_CreateGardaVetting", connection);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@VettingId", _vettingId);
                cmd.Parameters.AddWithValue("@CompanyId", _compId);
                cmd.Parameters.AddWithValue("@NHIId", _nhiId);
                cmd.Parameters.AddWithValue("@PersonId", _persId);
                cmd.Parameters.AddWithValue("@AppType", _appType);
                cmd.Parameters.AddWithValue("@FirstName", _fName);
                // cmd.Parameters.AddWithValue("@MiddleName", _mName);
               cmd.Parameters.AddWithValue("@MiddleName", !String.IsNullOrEmpty(_mName) ? _mName : "");
               
                
                cmd.Parameters.AddWithValue("@LastName", _lName);
                cmd.Parameters.AddWithValue("@DateOfBirth", Convert.ToDateTime(_dob.ToShortDateString()));
                cmd.Parameters.AddWithValue("@Email", _email);
                cmd.Parameters.AddWithValue("@ContactNo", _contactNo);
                cmd.Parameters.AddWithValue("@ParentEmail", _parentEmail);
                cmd.Parameters.AddWithValue("@ParentContactNo", _parentContactNo);
                cmd.Parameters.AddWithValue("@JobTitle", _jobTitle);
                cmd.Parameters.AddWithValue("@AmountPaid", _amountToPaid);
                cmd.Parameters.AddWithValue("@OfNoFixedAbode", _ofNoFixedAbode);
                cmd.Parameters.AddWithValue("@Line1", _line1);
                cmd.Parameters.AddWithValue("@Line2", _line2);
                cmd.Parameters.AddWithValue("@Line3", _line3);
                cmd.Parameters.AddWithValue("@Line4", _line4);
                cmd.Parameters.AddWithValue("@Line5", _line5);
                cmd.Parameters.AddWithValue("@PostCode", _postCode);
                //cmd.Parameters.AddWithValue("@AffOrg", _affOrg);
                cmd.Parameters.AddWithValue("@AffOrg", !String.IsNullOrEmpty(_affOrg) ? _affOrg : "");
                
                cmd.Parameters.AddWithValue("@DeclarationofConsent1", _declarationofConsent1);
                cmd.Parameters.AddWithValue("@DeclarationofConsent2", _declarationofConsent2);
                cmd.Parameters.AddWithValue("@DateOfConsent", Convert.ToDateTime(_dateOfConsent.ToShortDateString()));
                cmd.Parameters.AddWithValue("@DateOfConsent1", _declarationofConsent2);
                cmd.Parameters.AddWithValue("@ActionType", _actionType);

                connection.Open();
                _VettingId = Convert.ToInt32(cmd.ExecuteScalar());
                //DataAccess.Generatelog("Create Vetting Record: " + _VettingId);

            }
            catch (Exception ex)
            {
                DataAccess.Generatelog("Error in SetDefaultPersonPolicy: " + ex.Message);                
            }
            finally
            {
                if (connection.State == ConnectionState.Open) connection.Close();
            }
            return _VettingId;
        }

        /// <summary>
        /// Update garda Vetting Record
        /// </summary>
        /// <param name="Vettingid"></param>
        /// <param name="Flag"></param>
        /// <returns></returns>
        public static int UpdateGardaVettingRecord(int Vettingid, int Flag, string Status, string updtType)
        {
            int ReturnMsg = 0;

            SqlConnection connection = new SqlConnection(sCon);

            try
            {
                SqlCommand cmd = new SqlCommand("SpUpdateGrdaVettingRecord", connection);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@VettingId", Vettingid);
                cmd.Parameters.AddWithValue("@Flag", Flag);
                cmd.Parameters.AddWithValue("@GardStatus", Status);
                cmd.Parameters.AddWithValue("@UpdtType", updtType);

                cmd.Parameters.AddWithValue("@Msg", SqlDbType.Int).Direction = ParameterDirection.Output;

                connection.Open();
                cmd.ExecuteNonQuery();

                ReturnMsg = Convert.ToInt32(cmd.Parameters["@Msg"].Value);

                //SqlDataAdapter da = new SqlDataAdapter(sql, connection);

            }
            catch (Exception ex)
            {
                string ErrorMsg = ex.Message;
            }
            finally
            {
                if (connection.State == ConnectionState.Open) connection.Close();
            }

            return ReturnMsg;

        }


        public static decimal GetVettingProductCost(int VettingId, string ProdType)
        {
            decimal _cost = 0m;

            SqlConnection connection = new SqlConnection(sCon);

            try
            {
                SqlCommand cmd = new SqlCommand("fnGetVettingCost", connection);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@VettingId", VettingId);
                cmd.Parameters.AddWithValue("@Type", ProdType);
                connection.Open();
                cmd.Parameters.Add("@Cost", System.Data.SqlDbType.Decimal).Direction = System.Data.ParameterDirection.ReturnValue;
                cmd.ExecuteNonQuery();
                _cost = (decimal)cmd.Parameters["@Cost"].Value;
            }
            catch (Exception ex)
            {
                string ErrorMsg = ex.Message;
            }
            finally
            {
                if (connection.State == ConnectionState.Open) connection.Close();
            }

            return _cost;
        }

        public static int SagePayProcess(string payFor, int Id, int CompId, int PersId, string Descr, int Qty, double VettCost,
            string PayMethod, string Address, string PayStatus, string TransactionKey, string SecurityKey, string VendortxCode, string sVettingData, string OrderStatus)
        {
            int _result = 0;
            SqlConnection connection = new SqlConnection(sCon);

            try
            {
                SqlCommand cmd = new SqlCommand("Sp_SagePayProcess", connection);
                cmd.CommandTimeout = 0;//Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["SqlCommandTimeOut"]);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@PaymentFor", payFor);
                cmd.Parameters.AddWithValue("@Id", Id);
                cmd.Parameters.AddWithValue("@CompanyId", CompId);
                cmd.Parameters.AddWithValue("@PersonId", PersId);
                cmd.Parameters.AddWithValue("@UserId", 1);
                cmd.Parameters.AddWithValue("@Description", Descr);
                cmd.Parameters.AddWithValue("@Qty", Qty);
                cmd.Parameters.AddWithValue("@Amount", VettCost);
                cmd.Parameters.AddWithValue("@PaymentMethod", PayMethod);
                cmd.Parameters.AddWithValue("@Address", Address);
                cmd.Parameters.AddWithValue("@PaymentStatus", PayStatus);
                cmd.Parameters.AddWithValue("@TransactionKey", TransactionKey);
                cmd.Parameters.AddWithValue("@SecurityKey", SecurityKey);
                cmd.Parameters.AddWithValue("@VendorTxCode", VendortxCode);
                cmd.Parameters.AddWithValue("@VettingData", sVettingData);
                cmd.Parameters.AddWithValue("@OrderStatus", OrderStatus);
                
                connection.Open();
                _result = cmd.ExecuteNonQuery();
                
            }
            catch (Exception ex)
            {
                string ErrorMsg = ex.Message;
                DataAccess.Generatelog("Sage Pay: SagePayProcess" + ex.Message + ex.StackTrace.ToString());
            }
            finally
            {
                if (connection.State == ConnectionState.Open) connection.Close();
            }
            return _result;

        }
        #endregion

        #region Opportunity
        /// <summary>
        /// Update Opportunity Total based on Order created under Opportunity.
        /// </summary>
        /// <param name="OppoId"></param>
        /// <param name="CurrId"></param>
        /// <returns></returns>
        public static int UpdateOppoTotals(int OppoId, int CurrId)
        {
            int updtStatus = 0;
            SqlConnection connection = new SqlConnection(sCon);

            try
            {
                SqlCommand cmd = new SqlCommand("spUpdateOppoTotals", connection);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@OppoId", OppoId);
                cmd.Parameters.AddWithValue("@CurrId", CurrId);
                connection.Open();
                cmd.ExecuteNonQuery();
                updtStatus = 1;
            }
            catch (Exception ex)
            {
                DataAccess.Generatelog("Error in UpdateOppoTotals : " + ex.Message);
            }
            finally
            {
                if (connection.State == ConnectionState.Open) connection.Close();
            }
            return updtStatus;

        }
        #endregion

        #region Communication
        public static int CreateEmailCommunication(string From, string To, string Subject, string Notes, int CompanyId, int PersonId, int VettingId)
        {
            int CommId = 0;
            SqlConnection connection = new SqlConnection(sCon);
            
            try
            {
                SqlCommand cmd = new SqlCommand("Sp_CreateEmailCommunication", connection);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@From", From);
                cmd.Parameters.AddWithValue("@To", To);
                cmd.Parameters.AddWithValue("@Subject", Subject);
                cmd.Parameters.AddWithValue("@Notes", Notes);                
                cmd.Parameters.AddWithValue("@CompanyId", CompanyId);
                cmd.Parameters.AddWithValue("@PersonId", PersonId);
                cmd.Parameters.AddWithValue("@VettingId", VettingId);
                connection.Open();
                CommId = Convert.ToInt32(cmd.ExecuteScalar());

            }
            catch (Exception ex)
            {
                DataAccess.Generatelog("Error in CreateEmailCommunication : " + ex.Message);
            }
            finally
            {
                if (connection.State == ConnectionState.Open) connection.Close();
            }
            return CommId;
        }

        #endregion        
        
        #region Product
        /// <summary>
        /// get the product Cost by passing product code.
        /// </summary>
        /// <param name="_prodcode"></param>
        /// <returns></returns>
        public static double GetProductCost(int CompId, string _prodcode)
        {
            double _value = 0;
            SqlConnection connection = new SqlConnection(sCon);

            try
            {

                SqlCommand cmd = new SqlCommand("Sp_GetProductCost", connection);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CompId", CompId);
                cmd.Parameters.AddWithValue("@ProductCode", _prodcode);
                connection.Open();
                _value = Convert.ToDouble(cmd.ExecuteScalar());
            }
            catch (Exception ex)
            {
                DataAccess.Generatelog("Error while getting product cost: " + ex.Message);
            }
            finally
            {
                if (connection.State == ConnectionState.Open) connection.Close();
            }

            return _value;

        }
        #endregion
        
        #region Library
        public static DataTable GetLibraryPath(string _whereClause)
        {
            SqlConnection connection = new SqlConnection(sCon);
            DataTable datatable;
            try
            {
                SqlDataAdapter da = new SqlDataAdapter("Select libr_filepath,Libr_LibraryId,Libr_FileName From Library(Nolock) Where 1=1 " + _whereClause, connection);
                datatable = new DataTable();
                da.Fill(datatable);

            }
            catch (Exception ex)
            {
                datatable = new DataTable();
            }
            finally
            {
                if (connection.State == ConnectionState.Open) connection.Close();
            }

            return datatable;
        }

        public static int CreateLibraryEntry(int compId, int persId, string filePath, string fileName, string status, string note)
        {
            int librId = 0;
            SqlConnection connection = new SqlConnection(sCon);

            try
            {
                SqlCommand cmd = new SqlCommand("Sp_CreateLibraryEntry", connection);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@compId", compId);
                cmd.Parameters.AddWithValue("@persId", persId);
                cmd.Parameters.AddWithValue("@filePath", filePath);
                cmd.Parameters.AddWithValue("@fileName", fileName);
                cmd.Parameters.AddWithValue("@note", note);
                cmd.Parameters.AddWithValue("@status", status);
                cmd.Parameters.AddWithValue("@librId", SqlDbType.Int).Direction = ParameterDirection.Output;                
                connection.Open();
                cmd.ExecuteNonQuery();
                librId = Convert.ToInt32(cmd.Parameters["@librId"].Value);                
            }
            catch (Exception ex)
            {
                DataAccess.Generatelog("Error in Sp_CreateLibraryEntry : " + ex.Message);
            }
            finally
            {
                if (connection.State == ConnectionState.Open) connection.Close();
            }
            return librId;
        }
        #endregion

        public static DataTable GetOptions(int compId, string captFamily, string captChoices)
        {
            SqlConnection connection = new SqlConnection(sCon);
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter();

            try
            {
                SqlCommand cmd = new SqlCommand("Sp_GetOptions", connection);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@compId", compId);
                cmd.Parameters.AddWithValue("@CaptFamily", captFamily);
                cmd.Parameters.AddWithValue("@CaptChoice", captChoices);
                da.SelectCommand = cmd;

                da.Fill(dt);

            }
            catch (Exception ex)
            {
                dt = new DataTable();
            }
            finally
            {
                if (connection.State == ConnectionState.Open) connection.Close();
            }

            return dt;
        }
        /* E: Created By RK */       

    }
}