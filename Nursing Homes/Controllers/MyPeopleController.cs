using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Nursing_Homes.Models;
using Nursing_Homes.CRMWebService;
using System.Data;
using Nursing_Homes.Repository;
using Password.Generation;

namespace Nursing_Homes.Controllers
{
    [SessionExpireFilter]
    public class MyPeopleController : Controller
    {
        EncodeDecodePass objEncodeDecodePass = new EncodeDecodePass();
        //
        // GET: /MyPeople/

        public ActionResult Index()
        {
            return View();
        }
        //VS
        public ActionResult ActivePeoples(People objPeople, int personid)
        {

            int CompanyId = 0;

                string sToEmailAddress = "", UserName = "", Password = "", Status = "Active";
                char IsEnable = 'N', GroupDetails = 'N', MyNursingHome = 'N', MyPeopleAdmin = 'N', MyVetting = 'N', MyPayment = 'N', MyRecruitment = 'N', MyEvents = 'N', MyTraining = 'N', MyQueries = 'N';
                char DownloadVettingDisclosure = 'N';
            char Regulation = 'N', Financial = 'N', Representation = 'N', Training = 'N', Recruitment = 'N', Gardavetting = 'N', Clinical = 'N',
 Marketing = 'N', Hr = 'N', Accounts = 'N', NHIMeetings = 'N', NHIEvents = 'N', NHIActCordinator = 'N';

          //  bool IsEmailSent = false;
          //Send Email
            CompanyId = Convert.ToInt32(objPeople.CompanyID);

            if (!String.IsNullOrEmpty(objPeople.Email))
                sToEmailAddress = objPeople.Email;
            if (!String.IsNullOrEmpty(objPeople.UserName))
                UserName = objPeople.UserName;
            if (!String.IsNullOrEmpty(objPeople.Password))
                Password = objPeople.Password;
            if (!String.IsNullOrEmpty(objPeople.Status))
                Status = objPeople.Status;
            IsEnable = SetCheckBoxvalue(objPeople.IsEnabled);
            GroupDetails = SetCheckBoxvalue(objPeople._Menu_GroupDetails);
            MyNursingHome = SetCheckBoxvalue(objPeople._Menu_MyNursingHome);
            MyPeopleAdmin = SetCheckBoxvalue(objPeople._Menu_MyPeopleAdmin);
            MyVetting = SetCheckBoxvalue(objPeople._Menu_MyVetting);
            MyPayment = SetCheckBoxvalue(objPeople._Menu_MyPayments);
            MyRecruitment = SetCheckBoxvalue(objPeople._Menu_Recruitment);
            MyEvents = SetCheckBoxvalue(objPeople._Menu_Events);
            MyTraining = SetCheckBoxvalue(objPeople._Menu_MyTraining);
            MyQueries = SetCheckBoxvalue(objPeople._Menu_MyQueries);
            DownloadVettingDisclosure = SetCheckBoxvalue(objPeople._Menu_CanDownloadVettingDisclosure);

            Regulation = SetCheckBoxvalue(objPeople.Regulation);
            Financial = SetCheckBoxvalue(objPeople.Financial);
            Representation = SetCheckBoxvalue(objPeople.Representation);
            Training = SetCheckBoxvalue(objPeople.Training);
            Recruitment = SetCheckBoxvalue(objPeople.Recruitment);
            Gardavetting = SetCheckBoxvalue(objPeople.Gardavetting);
            Clinical = SetCheckBoxvalue(objPeople.Clinical);
            Marketing = SetCheckBoxvalue(objPeople.Marketing);
            Hr = SetCheckBoxvalue(objPeople.hr);
            Accounts = SetCheckBoxvalue(objPeople.Accounts);
            NHIMeetings = SetCheckBoxvalue(objPeople.NHImeetings);
            NHIEvents = SetCheckBoxvalue(objPeople.NHIevents);
            NHIActCordinator = SetCheckBoxvalue(objPeople.NHIActCordinator);
            //--MNP
            if (Convert.ToString(IsEnable) == "Y"/* && Convert.ToString(dtPersons.Rows[i]["pers_Status"]) == "Active"*/)
            {
                IsEnable = 'Y';
                //users = "Enabled";
            }

            //--MNP

            //--PIBHO - 11JUNE2018 - CHECK FOR PASSWORD CHANGE - B
            string strSQL = "select pers_password from person where pers_personid = " + personid;
            string strPassword = MvcApplication.GetColumnValue(strSQL);
            //--PIBHO - 11JUNE2018 - CHECK FOR PASSWORD CHANGE - E

            //string result = MvcApplication.UpdatePortalAccessPerson(personid, UserName, Password, IsEnable, GroupDetails, MyNursingHome, MyPeopleAdmin, MyVetting, MyPayment, MyRecruitment, MyEvents, MyTraining, MyQueries);
            string result = MvcApplication.Sp_UpdatPeopleStatus(personid, UserName, Password, IsEnable, Status, GroupDetails, MyNursingHome, MyPeopleAdmin, MyVetting, MyPayment, MyRecruitment, MyEvents, MyTraining, MyQueries, DownloadVettingDisclosure, Regulation, Financial, Representation, Training, Recruitment, Gardavetting, Clinical, Marketing, Hr, Accounts, NHIMeetings, NHIEvents);
            //--MNP

            return RedirectToAction("Details", new { companyid = CompanyId, personid = personid });
        }
        //VS
        public ActionResult InactivePeoples(People objPeople, int personid)
        {

            #region New Source Code.

            int CompanyId = 0;
            
                string sEmailTemplate = "", sSubject = "", sToEmailAddress = "", UserName = "", Password = "", Status = "Inactive";
                char IsEnable = 'N', GroupDetails = 'N', MyNursingHome = 'N', MyPeopleAdmin = 'N', MyVetting = 'N', MyPayment = 'N',
                MyRecruitment = 'N', MyEvents = 'N', MyTraining = 'N', MyQueries = 'N';
                char DownloadVettingDisclosure = 'N';
            char Regulation = 'N', Financial = 'N', Representation = 'N', Training = 'N', Recruitment = 'N', Gardavetting = 'N', Clinical = 'N',
   Marketing = 'N', Hr = 'N', Accounts = 'N', NHIMeetings = 'N', NHIEvents = 'N';

            bool IsEmailSent = false;
                //Send Email
               
                CompanyId = Convert.ToInt32(objPeople.CompanyID);

                if (!String.IsNullOrEmpty(objPeople.Email))
                    sToEmailAddress = objPeople.Email;
                if (!String.IsNullOrEmpty(objPeople.UserName))
                    UserName = objPeople.UserName;
                if (!String.IsNullOrEmpty(objPeople.Password))
                    Password = objPeople.Password;
                if (!String.IsNullOrEmpty(objPeople.Status))
                    Status = objPeople.Status;
                IsEnable = SetCheckBoxvalue(objPeople.IsEnabled);
                GroupDetails = SetCheckBoxvalue(objPeople._Menu_GroupDetails);
                MyNursingHome = SetCheckBoxvalue(objPeople._Menu_MyNursingHome);
                MyPeopleAdmin = SetCheckBoxvalue(objPeople._Menu_MyPeopleAdmin);
                MyVetting = SetCheckBoxvalue(objPeople._Menu_MyVetting);
                MyPayment = SetCheckBoxvalue(objPeople._Menu_MyPayments);
                MyRecruitment = SetCheckBoxvalue(objPeople._Menu_Recruitment);
                MyEvents = SetCheckBoxvalue(objPeople._Menu_Events);
                MyTraining = SetCheckBoxvalue(objPeople._Menu_MyTraining);
                MyQueries = SetCheckBoxvalue(objPeople._Menu_MyQueries);
            DownloadVettingDisclosure = SetCheckBoxvalue(objPeople._Menu_CanDownloadVettingDisclosure);

            Regulation = SetCheckBoxvalue(objPeople.Regulation);
            Financial = SetCheckBoxvalue(objPeople.Financial);
            Representation = SetCheckBoxvalue(objPeople.Representation);
            Training = SetCheckBoxvalue(objPeople.Training);
            Recruitment = SetCheckBoxvalue(objPeople.Recruitment);
            Gardavetting = SetCheckBoxvalue(objPeople.Gardavetting);
            Clinical = SetCheckBoxvalue(objPeople.Clinical);
            Marketing = SetCheckBoxvalue(objPeople.Marketing);
            Hr = SetCheckBoxvalue(objPeople.hr);
            Accounts = SetCheckBoxvalue(objPeople.Accounts);
            NHIMeetings = SetCheckBoxvalue(objPeople.NHImeetings);
            NHIEvents = SetCheckBoxvalue(objPeople.NHIevents);
            //--MNP
            //--MNP

            //--PIBHO - 11JUNE2018 - CHECK FOR PASSWORD CHANGE - B
            string strSQL = "select pers_password from person where pers_personid = " + personid;
                string strPassword = MvcApplication.GetColumnValue(strSQL);
                //--PIBHO - 11JUNE2018 - CHECK FOR PASSWORD CHANGE - E

                //string result = MvcApplication.UpdatePortalAccessPerson(personid, UserName, Password, IsEnable, GroupDetails, MyNursingHome, MyPeopleAdmin, MyVetting, MyPayment, MyRecruitment, MyEvents, MyTraining, MyQueries);
                string result = MvcApplication.Sp_UpdatPeopleStatus(personid, UserName, Password, IsEnable, Status, GroupDetails, MyNursingHome, MyPeopleAdmin, MyVetting, MyPayment, MyRecruitment, MyEvents, MyTraining, MyQueries, DownloadVettingDisclosure, Regulation, Financial , Representation , Training , Recruitment , Gardavetting , Clinical,Marketing , Hr, Accounts, NHIMeetings, NHIEvents);
                //--MNP
            #endregion
            return RedirectToAction("Details", new { companyid = CompanyId, personid = personid });
        }
        //VS
        // GET: /MyPeople/Details/5
        public ActionResult Details(int companyid)
        {
            //MvcApplication.LogonWebService();                  

            var objPeopleModel = new List<People>();

            #region New Code.
            int _PersId = 0;
            People tm = new People();

            bool _IsEnabled = false;
          //  bool _IsEnabled;
            DataTable dtPersons = new DataTable();
            dtPersons = MvcApplication.GetPortalAccessPerson(companyid, 0);
            string _PersonName = "", _Title = "", _Role = "", _EmailAddress, _Phone = "", _UserStatus = "", _Status = "";

            if (dtPersons.Rows.Count > 0)
            {
                for (int i = 0; i < dtPersons.Rows.Count; i++)
                {
                    //Added below join as My People List in NHI Portal showing same Mobile Numbers for all persons_MNP_12July2018_Start

                    //Added below join as My People List in NHI Portal showing same Mobile Numbers for all persons_MNP_12July2018_End

                    _PersId = Convert.ToInt32(dtPersons.Rows[i]["Pers_PersonId"]);
                    _PersonName = Convert.ToString(dtPersons.Rows[i]["PersonName"]);
                    _Title = Convert.ToString(dtPersons.Rows[i]["Pers_Title"]);
                    _Role = Convert.ToString(dtPersons.Rows[i]["pers_role"]);
                    _EmailAddress = Convert.ToString(dtPersons.Rows[i]["Emai_EmailAddress"]);
                    //VS
                    _Status = Convert.ToString(dtPersons.Rows[i]["pers_Status"]);
                    if (!string.IsNullOrEmpty(Convert.ToString(dtPersons.Rows[i]["Phon_Number"])))
                        _Phone = Convert.ToString(dtPersons.Rows[i]["Phon_Number"]);
                    
                    //VS
                    _UserStatus = "No";
                    if (Convert.ToString(dtPersons.Rows[i]["pers_IsEnabled"]) == "Y"/* && Convert.ToString(dtPersons.Rows[i]["pers_Status"]) == "Active"*/)
                    {
                        _IsEnabled = true;
                        _UserStatus = "Yes";
                    }

                    String _pers_db_hidefromportal = Convert.ToString(dtPersons.Rows[i]["pers_db_hidefromportal"]);
                    //if(_UserStatus == "Enabled")
                    //  {
                    //      _UserStatus = "Yes";
                    //  }
                    //else
                    //  {
                    //      _UserStatus = "No";
                    //  }
                    //if (Convert.ToString(dtPersons.Rows[i]["pers_Status"]) == "Active")
                    //{
                    //    _IsEnabled = true;
                    //    _UserStatus = "Yes";
                    //}
                    //VS
                    //if ((_UserStatus == "Enabled" || _Status == "Active") && (_UserStatus == "Enabled" || _Status == "Active"))
                    //{
                    //    ActivePeoples(dtPersons, _PersId, companyid);
                    //}
                    objPeopleModel.Add(new People { PersonID = _PersId, PersonName = _PersonName, Title = _Title, Role = _Role, Email = _EmailAddress, Phone = _Phone, IsEnabled = _IsEnabled, UserStatus = _UserStatus, Status = _Status, pers_db_hidefromportal= _pers_db_hidefromportal });
                    
                }
               
                dtPersons.Clear();
               
            }
            #endregion
           
            return View(objPeopleModel);
        }


        //
        // GET: /MyPeople/Create
        public ActionResult Create()
        {
            People objPeople = new People();
            return View(objPeople);
        }

        //
        // POST: /MyPeople/Create
        [HttpPost]
        public ActionResult Create(People objPeople)
        {
            try
            {
                //Update by gaurav gurav, 21-11-2020, Add Validation 
                ModelState.Remove("Password");
                ModelState.Remove("UserName");
                ModelState.Remove("ConfirmPassword");
                ModelState.Remove("OldPassword");
                ModelState.Remove("Status");

                if (ModelState.IsValid)
                {
                    try
                    {
                        int pers_id = PortalAccessPersonEntry(Convert.ToInt32(Session["Companyid"].ToString()), 0, 0, 0, objPeople);
                    }
                    catch (Exception ex)
                    {
                        DataAccess.Generatelog("Error in Create People");
                        DataAccess.Generatelog("Error Details:" + ex.StackTrace.ToString());
                        ViewBag.Role = objPeople.Role;
                        return View(objPeople);
                    }
                    return RedirectToAction("Details", new { companyid = Session["companyid"] });
                }
                else
                {
                    ViewBag.Role = objPeople.Role;
                    return View(objPeople);
                }
            }
            catch
            {
                return View(objPeople);
            }

            #region Old Code , 21-11-2020
            //try
            //{
            //    ModelState.Remove("Password");
            //    ModelState.Remove("UserName");
            //    ModelState.Remove("ConfirmPassword");
            //    ModelState.Remove("Status");


            //    //string FirstName = "", LastName = "", Role = "", Title = "", EmailAddress = "", PhoneNumber = "";
            //    //char Regulation = 'N', Funding = 'N', Financial = 'N', Representation = 'N', Training = 'N', Recruitment = 'N', Gardavetting = 'N', Clinical = 'N',
            //    //    Marketing = 'N', Hr = 'N', Business = 'N', Procurement = 'N', Accounts = 'N', NHIMeetings = 'N', NHIEvents = 'N';

            //    if (ModelState.IsValid)
            //        {
            //        try
            //        {
            //            #region Old Code
            //            /*
            //            // TODO: Add insert logic here
            //            ewarebase[] CRMBasePerson = new ewarebase[1];
            //            person newPeople = new person();



            //            newPeople.firstname = objPeople.PersonFirstName;
            //            newPeople.lastname = objPeople.PersonLasttName;
            //            newPeople.companyid = Convert.ToInt32(Session["Companyid"].ToString());
            //            newPeople.companyidSpecified = true;
            //            newPeople.role = objPeople.Role;
            //            newPeople.title = objPeople.Title;

            //            newPeople.regulation = GetCheckBoxStringValue(objPeople.Regulation);
            //            newPeople.funding = GetCheckBoxStringValue(objPeople.Funding);
            //            newPeople.financial = GetCheckBoxStringValue(objPeople.Financial);
            //            newPeople.representation = GetCheckBoxStringValue(objPeople.Representation);
            //            newPeople.training = GetCheckBoxStringValue(objPeople.Training);
            //            newPeople.recruitment = GetCheckBoxStringValue(objPeople.Recruitment);
            //            newPeople.gardavetting = GetCheckBoxStringValue(objPeople.Gardavetting);
            //            newPeople.clinical = GetCheckBoxStringValue(objPeople.Clinical);
            //            newPeople.marketing = GetCheckBoxStringValue(objPeople.Marketing);
            //            newPeople.hr = GetCheckBoxStringValue(objPeople.hr);
            //            newPeople.business = GetCheckBoxStringValue(objPeople.Business);
            //            newPeople.procurement = GetCheckBoxStringValue(objPeople.Procurement);
            //            newPeople.accounts = GetCheckBoxStringValue(objPeople.Accounts);
            //            newPeople.nhimeetings = GetCheckBoxStringValue(objPeople.NHImeetings);
            //            newPeople.nhievents = GetCheckBoxStringValue(objPeople.NHIevents);

            //            newPeople.phone = new ewarebaselist();
            //            newPeople.phone.records = new ewarebase[1];
            //            newPeople.phone.entityname = "Phone";

            //            phone newPersonPhone = new phone();
            //            newPersonPhone.number = objPeople.Phone;
            //            newPersonPhone.type = "Mobile";
            //            newPeople.phone.records[0] = newPersonPhone;

            //            newPeople.email = new ewarebaselist();
            //            newPeople.email.records = new ewarebase[1];
            //            newPeople.email.entityname = "Email";

            //            email newPersonEmail = new email();
            //            newPersonEmail.emailaddress = objPeople.Email;
            //            newPersonEmail.type = "Business";
            //            newPeople.email.records[0] = newPersonEmail;

            //            CRMBasePerson[0] = newPeople;
            //            addresult CRMAddPersonResult = MvcApplication.CRMWebService.add("Person", CRMBasePerson);
            //            */
            //            #endregion

            //            #region Add Person
            //            //if (!string.IsNullOrEmpty(objPeople.PersonLasttName))
            //            //    FirstName = objPeople.PersonLasttName;
            //            //if (!string.IsNullOrEmpty(objPeople.PersonLasttName))
            //            //    Title = objPeople.PersonLasttName;
            //            //if (!string.IsNullOrEmpty(objPeople.PersonLasttName))
            //            //    EmailAddress = objPeople.PersonLasttName;
            //            //if (!string.IsNullOrEmpty(objPeople.PersonLasttName))
            //            //    PhoneNumber = objPeople.PersonLasttName;
            //            //if (!string.IsNullOrEmpty(objPeople.PersonLasttName))
            //            //    FirstName = objPeople.PersonLasttName;
            //            //if (!objPeople.Regulation != null)
            //            //    Regulation = Convert.ToChar(objPeople.Regulation);
            //            //if (!objPeople.Regulation != null)
            //            //    Funding = Convert.ToChar(objPeople.Regulation);
            //            //if (!objPeople.Regulation != null)
            //            //    Financial = Convert.ToChar(objPeople.Regulation);
            //            //if (!objPeople.Regulation != null)
            //            //    Representation = Convert.ToChar(objPeople.Regulation);
            //            //if (!objPeople.Regulation != null)
            //            //    Training = Convert.ToChar(objPeople.Regulation);
            //            //if (!objPeople.Regulation != null)
            //            //    Recruitment = Convert.ToChar(objPeople.Regulation);
            //            //if (!objPeople.Regulation != null)
            //            //    Gardavetting = Convert.ToChar(objPeople.Regulation);
            //            //if (!objPeople.Regulation != null)
            //            //    Clinical = Convert.ToChar(objPeople.Regulation);
            //            //if (!objPeople.Regulation != null)
            //            //    Marketing = Convert.ToChar(objPeople.Regulation);
            //            //if (!objPeople.Regulation != null)
            //            //    Hr = Convert.ToChar(objPeople.Regulation);
            //            //if (!objPeople.Regulation != null)
            //            //    Business = Convert.ToChar(objPeople.Regulation);
            //            //if (!objPeople.Regulation != null)
            //            //    Procurement = Convert.ToChar(objPeople.Regulation);
            //            //if (!objPeople.Regulation != null)
            //            //    Accounts = Convert.ToChar(objPeople.Regulation);
            //            //if (!objPeople.Regulation != null)
            //            //    NHIMeetings = Convert.ToChar(objPeople.Regulation);
            //            //if (!objPeople.Regulation != null)
            //            //    NHIEvents = Convert.ToChar(objPeople.Regulation);


            //            //int pers_id = MvcApplication.PortalAccessPerson(Convert.ToInt32(Session["Companyid"].ToString()), 0, FirstName, LastName, Role, Title, 0, EmailAddress, 0, PhoneNumber,
            //            //    Regulation, Funding, Financial, Representation, Training, Recruitment, Gardavetting, Clinical, Marketing, Hr, Business, Procurement, Accounts, NHIMeetings, NHIEvents);

            //            #endregion

            //            int pers_id = PortalAccessPersonEntry(Convert.ToInt32(Session["Companyid"].ToString()), 0, 0, 0, objPeople);

            //        }
            //        catch (Exception ex)
            //        {
            //            DataAccess.Generatelog("Error in Create People");
            //            DataAccess.Generatelog("Error Details:" + ex.StackTrace.ToString());
            //            ViewBag.Role = objPeople.Role;
            //            return View(objPeople);
            //        }
            //        return RedirectToAction("Details", new { companyid = Session["companyid"] });
            //    }
            //    else
            //    {
            //        return View(objPeople);
            //    }
            //}
            //catch
            //{
            //    return View(objPeople);
            //}
            #endregion
        }

        //
        // GET: /MyPeople/Edit/5
        [HttpGet]
        public ActionResult Edit(int personid)
        {
            string DecryptPwd = "";
            People objPeople = new People();
            MyNursingHomesController mnc = new MyNursingHomesController();
            //VS
            #region old Code.

            //DataTable dtPersons = new DataTable();
            //try
            //{
            //    dtPersons = MvcApplication.GetPortalAccessPerson(0, personid);
            //    if (dtPersons.Rows.Count > 0)
            //    {

            //        objPeople.CompanyID = Convert.ToInt32(dtPersons.Rows[0]["Pers_companyId"]);
            //        objPeople.PersonID = Convert.ToInt32(dtPersons.Rows[0]["Pers_PersonId"]);
            //        objPeople.PersonFirstName = Convert.ToString(dtPersons.Rows[0]["Pers_FirstName"]);
            //        objPeople.PersonLasttName = Convert.ToString(dtPersons.Rows[0]["Pers_LastName"]);

            //        objPeople.Title = Convert.ToString(dtPersons.Rows[0]["Pers_Title"]);
            //        objPeople.Role = Convert.ToString(dtPersons.Rows[0]["pers_role"]);
            //        @ViewBag.Role = Convert.ToString(dtPersons.Rows[0]["pers_role"]);
            //        objPeople.iEmailID = Convert.ToInt32(dtPersons.Rows[0]["Emai_EmailId"]);
            //        objPeople.Email = Convert.ToString(dtPersons.Rows[0]["Emai_EmailAddress"]);

            //        objPeople.iPhoneID = Convert.ToInt32(dtPersons.Rows[0]["Phon_PhoneId"]);
            //        objPeople.Phone = Convert.ToString(dtPersons.Rows[0]["Phon_Number"]);

            //        objPeople.Regulation = GetCheckBoxValue(Convert.ToString(dtPersons.Rows[0]["pers_regulation"]));

            //        objPeople.Funding = GetCheckBoxValue(Convert.ToString(dtPersons.Rows[0]["pers_funding"]));
            //        objPeople.Financial = GetCheckBoxValue(Convert.ToString(dtPersons.Rows[0]["pers_Financial"]));
            //        objPeople.Representation = GetCheckBoxValue(Convert.ToString(dtPersons.Rows[0]["pers_Representation"]));
            //        objPeople.Training = GetCheckBoxValue(Convert.ToString(dtPersons.Rows[0]["pers_Training"]));
            //        objPeople.Recruitment = GetCheckBoxValue(Convert.ToString(dtPersons.Rows[0]["pers_Recruitment"]));
            //        objPeople.Gardavetting = GetCheckBoxValue(Convert.ToString(dtPersons.Rows[0]["pers_GardaVetting"]));
            //        objPeople.Clinical = GetCheckBoxValue(Convert.ToString(dtPersons.Rows[0]["pers_Clinical"]));
            //        objPeople.Marketing = GetCheckBoxValue(Convert.ToString(dtPersons.Rows[0]["pers_Marketing"]));
            //        objPeople.hr = GetCheckBoxValue(Convert.ToString(dtPersons.Rows[0]["pers_hr"]));
            //        objPeople.Business = GetCheckBoxValue(Convert.ToString(dtPersons.Rows[0]["pers_Business"]));
            //        objPeople.Procurement = GetCheckBoxValue(Convert.ToString(dtPersons.Rows[0]["pers_Procurement"]));
            //        objPeople.Accounts = GetCheckBoxValue(Convert.ToString(dtPersons.Rows[0]["pers_Accounts"]));
            //        objPeople.NHImeetings = GetCheckBoxValue(Convert.ToString(dtPersons.Rows[0]["pers_NHIMeetings"]));
            //        objPeople.NHIevents = GetCheckBoxValue(Convert.ToString(dtPersons.Rows[0]["pers_nhievents"]));



            //        dtPersons.Clear();
            //    }
            //}
            //catch (Exception ex)
            //{
            //    DataAccess.Generatelog("Error in gettting Person details: " + ex.Message);
            //}

            #endregion

            #region New Code.

            DataTable dtPersons = new DataTable();
            try
            {
                dtPersons = MvcApplication.GetPortalAccessPerson(0, personid);
                if (dtPersons.Rows.Count > 0)
                {
                    if (dtPersons.Rows[0]["pers_isenabled"].ToString().ToLower() == "y")
                        objPeople.IsEnabled = true;
                    //VS
                    if (objPeople.IsEnabled == true)
                    {
                        ViewBag.IsEnabled = "Yes";
                    }
                    else
                    {
                        ViewBag.IsEnabled = "No";
                    }
                    TempData["PreviousStatus"] = objPeople.IsEnabled;
                    if (!String.IsNullOrEmpty(dtPersons.Rows[0]["Pers_companyId"].ToString()))
                        objPeople.CompanyID = Convert.ToInt32(dtPersons.Rows[0]["Pers_companyId"].ToString());
                    //if (!String.IsNullOrEmpty(dtPersons.Rows[0]["pers_password"].ToString()))
                    //    objPeople.Password = dtPersons.Rows[0]["pers_password"].ToString();
                    //VS
                    if (!String.IsNullOrEmpty(dtPersons.Rows[0]["Pers_Status"].ToString()))
                        objPeople.Status = dtPersons.Rows[0]["Pers_Status"].ToString();
                    if (objPeople.Status == "Active")
                    {
                        ViewBag.Status = "Yes";
                    }
                    else
                    {
                        ViewBag.Status = "No";
                    }
                    if (dtPersons.Rows[0]["pers_Menu_GroupdDetails"].ToString().ToLower() == "y")
                        objPeople._Menu_GroupDetails = true;
                    if (dtPersons.Rows[0]["pers_Menu_MyNursingHome"].ToString().ToLower() == "y")
                        objPeople._Menu_MyNursingHome = true;
                    if (dtPersons.Rows[0]["pers_Menu_MyPeopleAdmin"].ToString().ToLower() == "y")
                        objPeople._Menu_MyPeopleAdmin = true;
                    if (dtPersons.Rows[0]["pers_Menu_MyVetting"].ToString().ToLower() == "y")
                        objPeople._Menu_MyVetting = true;
                    if (dtPersons.Rows[0]["pers_Menu_MyPayments"].ToString().ToLower() == "y")
                        objPeople._Menu_MyPayments = true;
                    if (dtPersons.Rows[0]["pers_Menu_Events"].ToString().ToLower() == "y")
                        objPeople._Menu_Events = true;
                    if (dtPersons.Rows[0]["pers_Menu_Recruitment"].ToString().ToLower() == "y")
                        objPeople._Menu_Recruitment = true;
                    if (dtPersons.Rows[0]["pers_Menu_MyQueries"].ToString().ToLower() == "y")
                        objPeople._Menu_MyQueries = true;
                    if (dtPersons.Rows[0]["pers_Menu_MyTraining"].ToString().ToLower() == "y")
                        objPeople._Menu_MyTraining = true;

                    if (dtPersons.Rows[0]["pers_Menu_MyVettingPending"].ToString().ToLower() == "y")
                        objPeople._Menu_MyVetting_Status = "Approval Pending";

                    if (dtPersons.Rows[0]["pers_downloadvettingdisclosurePending"].ToString().ToLower() == "y")
                        objPeople._Menu_CanDownloadVettingDisclosureStatus = "Approval Pending";


                    //MNP_S_2June2018_Add New Secuirty Access option
                    if (dtPersons.Rows[0]["pers_downloadvettingdisclosure"].ToString().ToLower() == "y")
                        objPeople._Menu_CanDownloadVettingDisclosure = true;
                    //MNP_E_2June2018_Add New Secuirty Access option

                    if (!string.IsNullOrEmpty(dtPersons.Rows[0]["Emai_EmailAddress"].ToString()))
                        objPeople.Email = dtPersons.Rows[0]["Emai_EmailAddress"].ToString().TrimStart();

                    if (!string.IsNullOrEmpty(dtPersons.Rows[0]["Emai_EmailId"].ToString()))
                        objPeople.iEmailID = Convert.ToInt32(dtPersons.Rows[0]["Emai_EmailId"]);
                    objPeople.UserName = Convert.ToString(dtPersons.Rows[0]["pers_username"]);
                    objPeople.Password = Convert.ToString(dtPersons.Rows[0]["pers_password"]);

                    if (!String.IsNullOrEmpty(objPeople.Password))
                    {
                        if (objPeople.IsEnabled.ToString().ToLower() == "false")
                        {
                            objPeople.Password = GeneratePassword(8, 4);
                        }
                        TempData["password"] = objPeople.Password;
                    }
                    else
                    {
                        objPeople.Password = GeneratePassword(8, 4);
                    }

                    if (objPeople.UserName == null || objPeople.UserName == "" )
                    {
                        string _UserName = mnc.GetUserName(dtPersons.Rows[0]["Pers_FirstName"].ToString(), dtPersons.Rows[0]["Pers_LastName"].ToString());
                        objPeople.UserName = _UserName + personid;
                    }
                       
                    //VS
                    //DecryptPwd = objEncodeDecodePass.DecryptData(objPeople.Password);
                    //objPeople.CompanyID = Convert.ToInt32(dtPersons.Rows[0]["Pers_companyId"]);
                    objPeople.PersonID = Convert.ToInt32(dtPersons.Rows[0]["Pers_PersonId"]);
                    objPeople.PersonFirstName = Convert.ToString(dtPersons.Rows[0]["Pers_FirstName"]);
                    objPeople.PersonLasttName = Convert.ToString(dtPersons.Rows[0]["Pers_LastName"]);

                    objPeople.Title = Convert.ToString(dtPersons.Rows[0]["Pers_Title"]);
                    objPeople.Role = Convert.ToString(dtPersons.Rows[0]["pers_role"]);
                    @ViewBag.Role = Convert.ToString(dtPersons.Rows[0]["pers_role"]);
                    //objPeople.iEmailID = Convert.ToInt32(dtPersons.Rows[0]["Emai_EmailId"]);
                    //objPeople.Email = Convert.ToString(dtPersons.Rows[0]["Emai_EmailAddress"]);

                    objPeople.iPhoneID = Convert.ToInt32(dtPersons.Rows[0]["Phon_PhoneId"]);
                    objPeople.Phone = Convert.ToString(dtPersons.Rows[0]["Phon_Number"]).TrimStart();

                    objPeople.Regulation = GetCheckBoxValue(Convert.ToString(dtPersons.Rows[0]["pers_regulation"]));

                    objPeople.Funding = GetCheckBoxValue(Convert.ToString(dtPersons.Rows[0]["pers_funding"]));
                    objPeople.Financial = GetCheckBoxValue(Convert.ToString(dtPersons.Rows[0]["pers_Financial"]));
                    objPeople.Representation = GetCheckBoxValue(Convert.ToString(dtPersons.Rows[0]["pers_Representation"]));
                    objPeople.Training = GetCheckBoxValue(Convert.ToString(dtPersons.Rows[0]["pers_Training"]));
                    objPeople.Recruitment = GetCheckBoxValue(Convert.ToString(dtPersons.Rows[0]["pers_Recruitment"]));
                    objPeople.Gardavetting = GetCheckBoxValue(Convert.ToString(dtPersons.Rows[0]["pers_GardaVetting"]));
                    objPeople.Clinical = GetCheckBoxValue(Convert.ToString(dtPersons.Rows[0]["pers_Clinical"]));
                    objPeople.Marketing = GetCheckBoxValue(Convert.ToString(dtPersons.Rows[0]["pers_Marketing"]));
                    objPeople.hr = GetCheckBoxValue(Convert.ToString(dtPersons.Rows[0]["pers_hr"]));
                    objPeople.Business = GetCheckBoxValue(Convert.ToString(dtPersons.Rows[0]["pers_Business"]));
                    objPeople.Procurement = GetCheckBoxValue(Convert.ToString(dtPersons.Rows[0]["pers_Procurement"]));
                    objPeople.Accounts = GetCheckBoxValue(Convert.ToString(dtPersons.Rows[0]["pers_Accounts"]));
                    objPeople.NHImeetings = GetCheckBoxValue(Convert.ToString(dtPersons.Rows[0]["pers_NHIMeetings"]));
                    objPeople.NHIevents = GetCheckBoxValue(Convert.ToString(dtPersons.Rows[0]["pers_nhievents"]));
                    objPeople.NHITraining = GetCheckBoxValue(Convert.ToString(dtPersons.Rows[0]["pers_nhitraining"]));
                    objPeople.NHIActCordinator = GetCheckBoxValue(Convert.ToString(dtPersons.Rows[0]["pers_db_activitycoordinator"]));

                    

                    string sQuery = "Select isnull(comp_groupcompany,0)comp_groupcompany,comp_name,comp_membershipstatus,comp_stage,ISNULL(comp_isgroupcompany,'N')comp_isgroupcompany,comp_companyid,comp_InvoiceByGroup,comp_nursinghomename";
                    sQuery += " From Company(Nolock) Where comp_companyid=" + objPeople.CompanyID;

                    DataTable dtCompany = MvcApplication.GetDataTable(sQuery);
                    TempData["MembershipStatus"] = dtCompany.Rows[0]["comp_membershipstatus"].ToString();


                    dtPersons.Clear();
                }
            }
            catch (Exception ex)
            {
                DataAccess.Generatelog("Error in gettting Person details: " + ex.Message);
            }

            #endregion

            return View(objPeople);
        }

        //
        // POST: /MyPeople/Edit/5
        [HttpPost]
        public ActionResult Edit(People objPeople, int personid, string actionType)
        {
            //MvcApplication.LogonWebService();
            try
            {
                string strIsEnableDDL = Request.Form["IsEnabled"].ToString();
                string strStatusDDL = Request.Form["Status"].ToString();
                char IsEnable = 'N', GroupDetails = 'N', MyNursingHome = 'N', MyPeopleAdmin = 'N', MyVetting = 'N', MyPayment = 'N', MyRecruitment = 'N', MyEvents = 'N', MyTraining = 'N', MyQueries = 'N';
                char DownloadVettingDisclosure = 'N';
                char Regulation = 'N', Funding = 'N', Financial = 'N', Representation = 'N', Training = 'N', Recruitment = 'N', Gardavetting = 'N', Clinical = 'N',
                               Marketing = 'N', Hr = 'N', Business = 'N', Procurement = 'N', Accounts = 'N', 
                               NHIMeetings = 'N', NHIEvents = 'N', NHITraining = 'N', NHIActCordinator = 'N';

                ModelState.Remove("Password");
                ModelState.Remove("UserName");
                ModelState.Remove("ConfirmPassword");
                ModelState.Remove("OldPassword");
                ModelState.Remove("Status");

                
                if (actionType == "Update")
                {
                    try
                    {
                        int compId = 0, PhoneId = 0, EmailId = 0; ;
                        string sEmailTemplate = "", sSubject = "", sToEmailAddress = "", UserName = "", EncryptPwd = "", Password = "", Status = "";
                        string FirstName = "", LastName = "", Role = "", Title = "", EmailAddress = "", PhoneNumber = "";
                        bool IsEmailSent = false;

                        if (!String.IsNullOrEmpty(objPeople.Phone))
                        {
                            objPeople.Phone = objPeople.Phone.TrimStart();
                        }
                        if (!String.IsNullOrEmpty(objPeople.Email))
                        {
                            String email = objPeople.Email.TrimStart();
                            objPeople.Email = email;
                        }

                        personid = objPeople.PersonID;
                        PhoneId = Convert.ToInt32(objPeople.iPhoneID);
                        EmailId = Convert.ToInt32(objPeople.iEmailID);

                        compId = Convert.ToInt32(objPeople.CompanyID);

                        if (!String.IsNullOrEmpty(objPeople.Email))
                            sToEmailAddress = objPeople.Email;

                        if (!String.IsNullOrEmpty(objPeople.UserName))
                            UserName = objPeople.UserName;


                        if (!String.IsNullOrEmpty(objPeople.Password) && strIsEnableDDL.ToLower() == "true" && strStatusDDL.ToLower() != "inactive")
                        {
                            Password = objPeople.Password;
                        }
                        else
                        {
                            if (TempData["password"] == null)
                            {
                                Password = objPeople.Password;
                            }
                            else
                            {
                                Password = TempData["password"].ToString();
                            }
                        }


                        //VS
                        if (!String.IsNullOrEmpty(objPeople.Status))
                            Status = strStatusDDL.ToString();
                        IsEnable = SetCheckBoxvalue(objPeople.IsEnabled);

                        //VS
                        if (!string.IsNullOrEmpty(objPeople.Title))
                            Title = objPeople.Title;
                        if (!string.IsNullOrEmpty(objPeople.PersonFirstName))
                            FirstName = objPeople.PersonFirstName;
                        if (!string.IsNullOrEmpty(objPeople.PersonLasttName))
                            LastName = objPeople.PersonLasttName;
                        if (!string.IsNullOrEmpty(objPeople.Role))
                            Role = objPeople.Role;
                        if (!string.IsNullOrEmpty(objPeople.Email))
                            EmailAddress = objPeople.Email;
                        if (!string.IsNullOrEmpty(objPeople.Phone))
                            PhoneNumber = objPeople.Phone;

                        GroupDetails = SetCheckBoxvalue(objPeople._Menu_GroupDetails);
                        MyNursingHome = SetCheckBoxvalue(objPeople._Menu_MyNursingHome);
                        MyPeopleAdmin = SetCheckBoxvalue(objPeople._Menu_MyPeopleAdmin);
                        MyVetting = SetCheckBoxvalue(objPeople._Menu_MyVetting);
                        MyPayment = SetCheckBoxvalue(objPeople._Menu_MyPayments);
                        MyRecruitment = SetCheckBoxvalue(objPeople._Menu_Recruitment);
                        MyEvents = SetCheckBoxvalue(objPeople._Menu_Events);
                        MyTraining = SetCheckBoxvalue(objPeople._Menu_MyTraining);
                        MyQueries = SetCheckBoxvalue(objPeople._Menu_MyQueries);

                        DownloadVettingDisclosure = SetCheckBoxvalue(objPeople._Menu_CanDownloadVettingDisclosure);

                        Regulation = SetCheckBoxvalue(objPeople.Regulation);
                        Funding = SetCheckBoxvalue(objPeople.Funding);
                        Financial = SetCheckBoxvalue(objPeople.Financial);
                        Representation = SetCheckBoxvalue(objPeople.Representation);
                        Training = SetCheckBoxvalue(objPeople.Training);
                        Recruitment = SetCheckBoxvalue(objPeople.Recruitment);
                        Gardavetting = SetCheckBoxvalue(objPeople.Gardavetting);
                        Clinical = SetCheckBoxvalue(objPeople.Clinical);
                        Marketing = SetCheckBoxvalue(objPeople.Marketing);
                        Hr = SetCheckBoxvalue(objPeople.hr);
                        Business = SetCheckBoxvalue(objPeople.Business);
                        Procurement = SetCheckBoxvalue(objPeople.Procurement);
                        Accounts = SetCheckBoxvalue(objPeople.Accounts);
                        NHIMeetings = SetCheckBoxvalue(objPeople.NHImeetings);
                        NHIEvents = SetCheckBoxvalue(objPeople.NHIevents);
                        NHITraining = SetCheckBoxvalue(objPeople.NHITraining);

                        NHIActCordinator = SetCheckBoxvalue(objPeople.NHIActCordinator);


                        string strSQL = "select pers_password from person where pers_personid = " + personid;
                        string strPassword = MvcApplication.GetColumnValue(strSQL);

                        //EncryptPwd = objEncodeDecodePass.EncryptData(objPeople.Password);
                        if (ModelState.IsValid == true)
                        {
                            string result = MvcApplication.UpdatePortalAndPerson(personid, UserName, Password, Status, IsEnable, GroupDetails, MyNursingHome, MyPeopleAdmin,
                                MyVetting, MyPayment, MyRecruitment, MyEvents, MyTraining, MyQueries, DownloadVettingDisclosure, compId, FirstName, LastName, Role, Title, EmailId, EmailAddress, PhoneId, PhoneNumber,
                        Regulation, Funding, Financial, Representation, Training, Recruitment, Gardavetting, Clinical, Marketing, Hr, Business, Procurement, Accounts, 
                        NHIMeetings, NHIEvents, NHITraining, NHIActCordinator);

                            ViewBag.IsEnabled = IsEnable.ToString();
                            if ((ViewBag.IsEnabled.ToString() == "Y" && Status.ToLower() != "inactive" && (TempData["PreviousStatus"].ToString().ToLower() == "false")))// || (TempData["password"].ToString() != objPeople.Password))
                            {
                                TempData["EmailSent"] = "Getting error while sending email.";

                                if (sToEmailAddress != "")
                                {
                                    MyNursingHomesController objHome = new MyNursingHomesController();
                                    objHome.GetEmailTemplate("PortalLogin", ref sEmailTemplate, ref sSubject);
                                    objHome._BuildEmailBody(compId, ref sEmailTemplate, ref personid);
                                    IsEmailSent = objHome.SendEmail(sToEmailAddress, "other", sEmailTemplate, sSubject, compId, personid, 0);//0:Use for GardaVetting Only. 

                                    if (IsEmailSent == true)
                                        TempData["EmailSent"] = "Email Sent successfully.";
                                }

                                else //--PIBHO - 11JUNE2018 - CHECK FOR PASSWORD CHANGE - B
                                {
                                    TempData["EmailSent"] = "";
                                }
                            }
                            else if (IsEnable == 'Y' && Status.ToLower() != "inactive" && strPassword != Password)// Password Change, added by Gaurav 20-10-2020
                            {
                                TempData["EmailSent"] = "Getting error while sending email.";

                                if (sToEmailAddress != "")
                                {
                                    MyNursingHomesController objHome = new MyNursingHomesController();
                                    objHome.GetEmailTemplate("PortalLogin", ref sEmailTemplate, ref sSubject);
                                    objHome._BuildEmailBody(compId, ref sEmailTemplate, ref personid);
                                    IsEmailSent = objHome.SendEmail(sToEmailAddress, "other", sEmailTemplate, sSubject, compId, personid, 0);//0:Use for GardaVetting Only. 

                                    if (IsEmailSent == true)
                                        TempData["EmailSent"] = "Email Sent successfully.";
                                }

                                else //--PIBHO - 11JUNE2018 - CHECK FOR PASSWORD CHANGE - B
                                {
                                    TempData["EmailSent"] = "";
                                }
                            }

                            //VS Password Encryption
                            if (IsEmailSent == true)
                            {
                                if (UserName != "" && Password != "")
                                {
                                    EncryptPwd = objEncodeDecodePass.EncryptData(objPeople.Password);
                                    string results = MvcApplication.UpdatePortalAndPerson(personid, UserName, EncryptPwd, Status, IsEnable, GroupDetails, MyNursingHome, MyPeopleAdmin,
                                                                MyVetting, MyPayment, MyRecruitment, MyEvents, MyTraining, MyQueries, DownloadVettingDisclosure, compId, FirstName, LastName, Role, Title, EmailId, EmailAddress, PhoneId, PhoneNumber,
                                                        Regulation, Funding, Financial, Representation, Training, Recruitment, Gardavetting, Clinical, Marketing, Hr, Business, Procurement, Accounts, 
                                                        NHIMeetings, NHIEvents, NHITraining, NHIActCordinator);

                                }
                            }
                            return RedirectToAction("Details", new { companyid = Session["companyid"] });
                        }
                    }
                    catch (Exception ex)
                    {
                        DataAccess.Generatelog("Error in CreateOpportuntiy");
                        DataAccess.Generatelog("Error Details:" + ex.StackTrace.ToString());
                        return View(objPeople);
                    }
                    ViewBag.Role = objPeople.Role;
                    if (objPeople.IsEnabled == true)
                    {
                        ViewBag.IsEnabled = "Yes";
                    }
                    else
                    {
                        ViewBag.IsEnabled = "No";
                    }
                    if (objPeople.Status == "Active")
                    {
                        ViewBag.Status = "Yes";
                    }
                    else
                    {
                        ViewBag.Status = "No";
                    }

                    return View(objPeople);
                }
                return View();
               
            }
            catch (Exception ex)
            {
                DataAccess.Generatelog("Error in CreateOpportuntiy");
                DataAccess.Generatelog("Error Details:" + ex.StackTrace.ToString());
                return View();
            }
        }

        //
        // GET: /MyPeople/Delete/5
        [HttpGet]
        public ActionResult EnablePortalAccess(int personid)
        {
           
            //MvcApplication.LogonWebService();
            People objPerson = new People();
            MyNursingHomesController mnc = new MyNursingHomesController();
            try
            {

                #region New Code.

                DataTable _policyMenu_dt = new DataTable();
                _policyMenu_dt = MvcApplication.GetPortalAccessPerson(0, personid);
                if (_policyMenu_dt.Rows.Count > 0)
                {
                    if (_policyMenu_dt.Rows[0]["pers_isenabled"].ToString().ToLower() == "y")
                        objPerson.IsEnabled = true;
                    //VS
                   if(objPerson.IsEnabled == true)
                    {
                        ViewBag.IsEnabled = "Yes";
                    }
                   else
                    {
                        ViewBag.IsEnabled = "No";
                    }
                    //VS

                    if (!String.IsNullOrEmpty(_policyMenu_dt.Rows[0]["Pers_companyId"].ToString()))
                        objPerson.CompanyID = Convert.ToInt32(_policyMenu_dt.Rows[0]["Pers_companyId"].ToString());

                    if (!String.IsNullOrEmpty(_policyMenu_dt.Rows[0]["pers_password"].ToString()))
                        objPerson.Password = _policyMenu_dt.Rows[0]["pers_password"].ToString();
                    //VS
                    if (!String.IsNullOrEmpty(_policyMenu_dt.Rows[0]["Pers_Status"].ToString()))
                        objPerson.Status = _policyMenu_dt.Rows[0]["Pers_Status"].ToString();
                    if (objPerson.Status == "Active")
                    {
                        ViewBag.Status = "Yes";
                    }
                    else
                    {
                        ViewBag.Status = "No";
                    }
                    //VS
                    if (_policyMenu_dt.Rows[0]["pers_Menu_GroupdDetails"].ToString().ToLower() == "y")
                        objPerson._Menu_GroupDetails = true;
                    if (_policyMenu_dt.Rows[0]["pers_Menu_MyNursingHome"].ToString().ToLower() == "y")
                        objPerson._Menu_MyNursingHome = true;
                    if (_policyMenu_dt.Rows[0]["pers_Menu_MyPeopleAdmin"].ToString().ToLower() == "y")
                        objPerson._Menu_MyPeopleAdmin = true;
                    if (_policyMenu_dt.Rows[0]["pers_Menu_MyVetting"].ToString().ToLower() == "y")
                        objPerson._Menu_MyVetting = true;
                    if (_policyMenu_dt.Rows[0]["pers_Menu_MyPayments"].ToString().ToLower() == "y")
                        objPerson._Menu_MyPayments = true;
                    if (_policyMenu_dt.Rows[0]["pers_Menu_Events"].ToString().ToLower() == "y")
                        objPerson._Menu_Events = true;
                    if (_policyMenu_dt.Rows[0]["pers_Menu_Recruitment"].ToString().ToLower() == "y")
                        objPerson._Menu_Recruitment = true;
                    if (_policyMenu_dt.Rows[0]["pers_Menu_MyQueries"].ToString().ToLower() == "y")
                        objPerson._Menu_MyQueries = true;
                    if (_policyMenu_dt.Rows[0]["pers_Menu_MyTraining"].ToString().ToLower() == "y")
                        objPerson._Menu_MyTraining = true;

                    //MNP_S_2June2018_Add New Secuirty Access option
                    if (_policyMenu_dt.Rows[0]["pers_downloadvettingdisclosure"].ToString().ToLower() == "y")
                        objPerson._Menu_CanDownloadVettingDisclosure = true;
                    //MNP_E_2June2018_Add New Secuirty Access option

                    if (!string.IsNullOrEmpty(_policyMenu_dt.Rows[0]["Emai_EmailAddress"].ToString()))
                        objPerson.Email = _policyMenu_dt.Rows[0]["Emai_EmailAddress"].ToString();

                    if (!string.IsNullOrEmpty(_policyMenu_dt.Rows[0]["Emai_EmailId"].ToString()))
                        objPerson.iEmailID = Convert.ToInt32(_policyMenu_dt.Rows[0]["Emai_EmailId"]);

                    if (objPerson.UserName == null || objPerson.UserName == "")
                    {
                        string _UserName = mnc.GetUserName(_policyMenu_dt.Rows[0]["Pers_FirstName"].ToString(), _policyMenu_dt.Rows[0]["Pers_LastName"].ToString());
                        objPerson.UserName = _UserName + personid;
                    }
                    if (String.IsNullOrEmpty(objPerson.Password))
                        objPerson.Password = GeneratePassword(8, 4);


                }
                _policyMenu_dt.Clear();
                #endregion

            }
            catch (Exception ex)
            {

                DataAccess.Generatelog("Error in EnablePortalAccess");
                DataAccess.Generatelog("Error Details:" + ex.StackTrace.ToString());
            }

            return View(objPerson);
        }
        //VS
        public Dictionary<string, string> GetIsEnalbleList()          
        {
            //MvcApplication.LogonWebService();
            Dictionary<string, string> SelectionOptionsList = new Dictionary<string, string>();
            //DataSet ds = new DataSet();
            try
            {
                SelectionOptionsList.Add("true", "Yes");
                SelectionOptionsList.Add("false", "No");
               
            }
            catch (Exception ex)
            {
                DataAccess.Generatelog("Error Details : " + ex.StackTrace);
            }
            return SelectionOptionsList;
        }
       
        public Dictionary<string, string> GetActiveInactive()          
        {
            //MvcApplication.LogonWebService();
            Dictionary<string, string> SelectionOptionsList = new Dictionary<string, string>();
            //DataSet ds = new DataSet();
            try
            {
                SelectionOptionsList.Add("Active", "Yes");
                SelectionOptionsList.Add("Inactive", "No");

            }
            catch (Exception ex)
            {
                DataAccess.Generatelog("Error Details : " + ex.StackTrace);
            }
            return SelectionOptionsList;
        }
        //VS
        [HttpPost]
        public ActionResult EnablePortalAccess(People objPeople, int personid)
        {
            //VS
            string strDDLValue = Request.Form["IsEnabled"].ToString();
            string strDDLValues = Request.Form["Status"].ToString();
            //VS
        

            #region New Source Code.

            int CompanyId = 0;
            string sEmailTemplate = "", sSubject = "", sToEmailAddress = "", UserName = "", Password = "", Status = "";
            char IsEnable = 'N', GroupDetails = 'N', MyNursingHome = 'N', MyPeopleAdmin = 'N', MyVetting = 'N', MyPayment = 'N', MyRecruitment = 'N', MyEvents = 'N', MyTraining = 'N', MyQueries = 'N';
            char DownloadVettingDisclosure = 'N';
           
            bool IsEmailSent = false;
           
          //   IsEnables = abc["ddlFruits"].ToString();
            //Send Email
            CompanyId = Convert.ToInt32(objPeople.CompanyID);

            if (!String.IsNullOrEmpty(objPeople.Email))
                sToEmailAddress = objPeople.Email;
            if (!String.IsNullOrEmpty(objPeople.UserName))
                UserName = objPeople.UserName;
            if (!String.IsNullOrEmpty(objPeople.Password))
                Password = objPeople.Password;
            //VS
            if (!String.IsNullOrEmpty(objPeople.Status))
                Status = strDDLValues.ToString();
            //IsEnable = SetCheckBoxvalue(objPeople.IsEnabled);
            IsEnable = Convert.ToChar(strDDLValue);
            //VS
            GroupDetails = SetCheckBoxvalue(objPeople._Menu_GroupDetails);
            MyNursingHome = SetCheckBoxvalue(objPeople._Menu_MyNursingHome);
            MyPeopleAdmin = SetCheckBoxvalue(objPeople._Menu_MyPeopleAdmin);
            MyVetting = SetCheckBoxvalue(objPeople._Menu_MyVetting);
            MyPayment = SetCheckBoxvalue(objPeople._Menu_MyPayments);
            MyRecruitment = SetCheckBoxvalue(objPeople._Menu_Recruitment);
            MyEvents = SetCheckBoxvalue(objPeople._Menu_Events);
            MyTraining = SetCheckBoxvalue(objPeople._Menu_MyTraining);
            MyQueries = SetCheckBoxvalue(objPeople._Menu_MyQueries);

            //--MNP
            DownloadVettingDisclosure = SetCheckBoxvalue(objPeople._Menu_CanDownloadVettingDisclosure);
            //--MNP

            //--PIBHO - 11JUNE2018 - CHECK FOR PASSWORD CHANGE - B
            string strSQL = "select pers_password from person where pers_personid = " + personid;
            string strPassword = MvcApplication.GetColumnValue(strSQL);
            //--PIBHO - 11JUNE2018 - CHECK FOR PASSWORD CHANGE - E

            //string result = MvcApplication.UpdatePortalAccessPerson(personid, UserName, Password, IsEnable, GroupDetails, MyNursingHome, MyPeopleAdmin, MyVetting, MyPayment, MyRecruitment, MyEvents, MyTraining, MyQueries);
            string result = MvcApplication.UpdatePortalAccessPerson(personid, UserName, Password,Status, IsEnable, GroupDetails, MyNursingHome, MyPeopleAdmin, MyVetting, MyPayment, MyRecruitment, MyEvents, MyTraining, MyQueries, DownloadVettingDisclosure);
            //--MNP
            
            ViewBag.IsEnabled = IsEnable.ToString();
            TempData["EmailSent"] = "Getting error while sending email.";
            //--PIBHO - 11JUNE2018 - CHECK FOR PASSWORD CHANGE - B
            //if (sToEmailAddress != "")
            if (sToEmailAddress != "" && strPassword != Password)  //--PIBHO - 11JUNE2018 - CHECK FOR PASSWORD CHANGE - E
            {
                MyNursingHomesController objHome = new MyNursingHomesController();
                objHome.GetEmailTemplate("PortalLogin", ref sEmailTemplate, ref sSubject);
                objHome._BuildEmailBody(CompanyId, ref sEmailTemplate, ref personid);
                IsEmailSent = objHome.SendEmail(sToEmailAddress, "other", sEmailTemplate, sSubject, CompanyId, personid, 0);//0:Use for GardaVetting Only. 

                if (IsEmailSent == true)
                    TempData["EmailSent"] = "Email Sent successfully.";
            }
            else //--PIBHO - 11JUNE2018 - CHECK FOR PASSWORD CHANGE - B
            {
                TempData["EmailSent"] = "";
            } //--PIBHO - 11JUNE2018 - CHECK FOR PASSWORD CHANGE - E
            #endregion
           
            return RedirectToAction("Details", new { companyid = CompanyId, personid = personid });
        }

        public ActionResult Delete(int id)
        {
            return View();
        }

        //
        // POST: /MyPeople/Delete/5

        [HttpPost]
        public ActionResult Delete(int id, FormCollection collection)
        {
            try
            {
                // TODO: Add delete logic here
                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        public bool GetCheckBoxValue(string sValue)
        {
            //MvcApplication.LogonWebService();
            bool IsChecked = true;

            if (!String.IsNullOrEmpty(sValue))
            {
                if (sValue.ToLower() == "y")
                {
                    IsChecked = true;
                }
                else if (sValue.ToLower() == "n")
                {
                    IsChecked = false;
                }
            }
            else
            {
                IsChecked = false;
            }

            return IsChecked;
        }

        public char SetCheckBoxvalue(bool sValue)
        {
            char IsChecked = 'N';
            if (sValue == true)
                IsChecked = 'Y';

            return IsChecked;
        }
      

        public string GetCheckBoxStringValue(bool blnValue)
        {
            string sChecked = "N";
            try
            {
                if (!String.IsNullOrEmpty(blnValue.ToString()))
                    if (blnValue == true)
                        sChecked = "Y";
            }
            catch (Exception e)
            {

                throw;
            }


            return sChecked;
        }

        public static string GeneratePassword(int length, int complexity)
        {

            System.Security.Cryptography.RNGCryptoServiceProvider csp =
            new System.Security.Cryptography.RNGCryptoServiceProvider();
            // Define the possible character classes where complexity defines the number
            // of classes to include in the final output.
            char[][] classes =
            {
                @"abcdefghijklmnopqrstuvwxyz".ToCharArray(),
                @"ABCDEFGHIJKLMNOPQRSTUVWXYZ".ToCharArray(),
                @"0123456789".ToCharArray(),
                @"!#$%()*+,./:?@[\]^_{|}~".ToCharArray(),
            };

            complexity = Math.Max(1, Math.Min(classes.Length, complexity));
            if (length < complexity)
                throw new ArgumentOutOfRangeException("length");

            char[] allchars = classes.Take(complexity).SelectMany(c => c).ToArray();
            byte[] bytes = new byte[allchars.Length];
            csp.GetBytes(bytes);
            for (int i = 0; i < allchars.Length; i++)
            {
                char tmp = allchars[i];
                allchars[i] = allchars[bytes[i] % allchars.Length];
                allchars[bytes[i] % allchars.Length] = tmp;
            }

            // Create the random values to select the characters
            Array.Resize(ref bytes, length);
            char[] result = new char[length];

            while (true)
            {
                csp.GetBytes(bytes);
                // Obtain the character of the class for each random byte
                for (int i = 0; i < length; i++)
                    result[i] = allchars[bytes[i] % allchars.Length];

                // Verify that it does not start or end with whitespace
                if (Char.IsWhiteSpace(result[0]) || Char.IsWhiteSpace(result[(length - 1) % length]))
                    continue;

                string testResult = new string(result);
                // Verify that all character classes are represented
                if (0 != classes.Take(complexity).Count(c => testResult.IndexOfAny(c) < 0))
                    continue;

                return testResult;
            }
        }

        [HttpGet]
        public ActionResult SetPersonFields(int companyid)
        {

            List<People> PeopleGrid = new List<People>();
           
            bool _IsEnabled = false;

            #region New Code.
            DataTable dtPersons = MvcApplication.GetPortalAccessPerson(companyid, 0);
           
            if (dtPersons.Rows.Count > 0)
            {
               
                foreach (DataRow RowData in dtPersons.Rows)
                {
                    string sQuery = "Select isnull(comp_groupcompany,0)comp_groupcompany,comp_name,comp_membershipstatus,comp_stage,ISNULL(comp_isgroupcompany,'N')comp_isgroupcompany,comp_companyid,comp_InvoiceByGroup,comp_nursinghomename";
                    sQuery += " From Company(Nolock) Where comp_companyid=" + RowData["pers_CompanyId"].ToString();

                    DataTable dtCompany = MvcApplication.GetDataTable(sQuery);
                    TempData["MembershipStatus"] = dtCompany.Rows[0]["comp_membershipstatus"].ToString();
                    //_IsEnabled = RowData["pers_IsEnabled"];
                    if (((Convert.ToString(RowData["pers_IsEnabled"].ToString()) == "Y" && Convert.ToString(RowData["Pers_Status"].ToString()) == "") || (Convert.ToString(RowData["pers_IsEnabled"].ToString()) == "Y" && Convert.ToString(RowData["Pers_Status"].ToString()) == "Active")) || Convert.ToString(RowData["Pers_Status"].ToString()) == "Active")
                    // if ((Convert.ToString(RowData["pers_IsEnabled"]).ToLower() == "Y"  && Convert.ToString(RowData["Pers_Status"].ToString()) == "Active") || (Convert.ToString(RowData["pers_IsEnabled"]).ToLower() == "Y"  && Convert.ToString(RowData["Pers_Status"].ToString()) == ""))
                    //  if (Convert.ToString(RowData["Pers_Status"].ToString()) == "Active")

                    {
                        PeopleGrid.Add(
                            new People { 
                                PersonID = Convert.ToInt32(RowData["Pers_personid"].ToString()), 
                                PersonName = RowData["Pers_firstname"].ToString() + " " + RowData["Pers_lastname"].ToString(), 
                                Email = Convert.ToString(RowData["Emai_EmailAddress"]), 
                                _hdnEmailAddressId = Convert.ToString(RowData["Emai_EmailId"]), 
                                Regulation = Convert.ToString(RowData["pers_regulation"]).ToLower() == "y" ? true : false, 
                                Funding = Convert.ToString(RowData["pers_Funding"]).ToLower() == "y" ? true : false, 
                                Financial = Convert.ToString(RowData["pers_Financial"]).ToLower() == "y" ? true : false, 
                                Representation = Convert.ToString(RowData["pers_Representation"]).ToLower() == "y" ? true : false, 
                                Training = Convert.ToString(RowData["pers_Training"]).ToLower() == "y" ? true : false, 
                                Recruitment = Convert.ToString(RowData["pers_Recruitment"]).ToLower() == "y" ? true : false, 
                                Gardavetting = Convert.ToString(RowData["pers_Gardavetting"]).ToLower() == "y" ? true : false, 
                                Clinical = Convert.ToString(RowData["pers_Clinical"]).ToLower() == "y" ? true : false, 
                                Marketing = Convert.ToString(RowData["pers_Marketing"]).ToLower() == "y" ? true : false, 
                                hr = Convert.ToString(RowData["pers_hr"]).ToLower() == "y" ? true : false, 
                                Business = Convert.ToString(RowData["pers_Business"]).ToLower() == "y" ? true : false, 
                                Procurement = Convert.ToString(RowData["pers_Procurement"]).ToLower() == "y" ? true : false, 
                                Accounts = Convert.ToString(RowData["pers_Accounts"]).ToLower() == "y" ? true : false, 
                                NHImeetings = Convert.ToString(RowData["pers_NHImeetings"]).ToLower() == "y" ? true : false,
                                NHITraining = Convert.ToString(RowData["pers_nhitraining"]).ToLower() == "y" ? true : false,
                                NHIActCordinator = Convert.ToString(RowData["pers_db_activitycoordinator"]).ToLower() == "y" ? true : false,
                                NHIevents = Convert.ToString(RowData["pers_NHIevents"]).ToLower() == "y" ? true : false });
                        }

                       
                    
                }
              
                //VS
            }
            dtPersons.Clear();
            dtPersons.Dispose();

            #endregion
            return View(PeopleGrid);

        }

        [HttpPost]
        public ActionResult SetPersonFields(int companyid, FormCollection collection)
        {
            //MvcApplication.LogonWebService();
            #region old code
            /*
         string sSelected = "";
            string _EmailAddressId = "";
            string _EmailAddress = "";

        

            List<People> PeopleGrid = new List<People>();
            DataSet dsPerson = DataAccess.Search("Person", "pers_companyid ='" + companyid + "'");
            if (dsPerson.Tables.Count > 0)
            {
                var objPeopleModel = new List<People>();
                foreach (DataRow RowData in dsPerson.Tables[0].Rows)
                {
                    string sPersonID = RowData["personid"].ToString();
                    if (!String.IsNullOrEmpty(sPersonID))
                    {
                        if (!string.IsNullOrEmpty(collection["Regulation" + sPersonID]))
                        {
          #region Get Person Collection(Checkboxes) values.
                            bool checkRespRegulation = Convert.ToBoolean(Request.Form["Regulation" + sPersonID].Contains("true") ? "Y" : "N");
                            bool checkRespRecruitment = Convert.ToBoolean(Request.Form["HIQA" + sPersonID].Contains("true") ? true : false);
                            bool checkRespClinical = Convert.ToBoolean(Request.Form["Clinical" + sPersonID].Contains("true") ? true : false);
                            bool checkRespFinancial = Convert.ToBoolean(Request.Form["Financial" + sPersonID].Contains("true") ? true : false);
                            bool checkRespAccounts = Convert.ToBoolean(Request.Form["Accounts" + sPersonID].Contains("true") ? true : false);
                            bool checkResphr = Convert.ToBoolean(Request.Form["hr" + sPersonID].Contains("true") ? true : false);
                            bool checkRespGardavetting = Convert.ToBoolean(Request.Form["Gardavetting" + sPersonID].Contains("true") ? true : false);
                            bool checkRespRepresentation = Convert.ToBoolean(Request.Form["Representation" + sPersonID].Contains("true") ? true : false);
                            bool checkRespNHIevents = Convert.ToBoolean(Request.Form["NHIevents" + sPersonID].Contains("true") ? true : false);
                            bool checkRespTraining = Convert.ToBoolean(Request.Form["Training" + sPersonID].Contains("true") ? true : false);
                            bool checkRespMarketing = Convert.ToBoolean(Request.Form["Marketing" + sPersonID].Contains("true") ? true : false);
                            bool checkRespNHImeetings = Convert.ToBoolean(Request.Form["NHImeetings" + sPersonID].Contains("true") ? true : false);
                            #endregion

                            #region Get Email Id and Address.
                            _EmailAddress = Convert.ToString(Request.Form["Email" + sPersonID]);
                            _EmailAddressId = Convert.ToString(Request.Form["_HdnEmailId" + sPersonID]);
         
                            #endregion

                            try
                            {
                                
                                          #region Upadet person details
                                                                //Update Portal Credentails
                                                                ewarebase[] CRMBase = new ewarebase[1];
                                                                updateresult CRMUpdateResult;
                                                                person UpdatePerson = new person();
                                                                CRMBase = new ewarebase[1];

                                                                UpdatePerson.personid = Convert.ToInt32(sPersonID);
                                                                UpdatePerson.personidSpecified = true;
                                

                                                                UpdatePerson.regulation = GetCheckBoxStringValue(checkRespRegulation);
                                                                //UpdatePerson.funding = GetCheckBoxStringValue(checkRespFunding);
                                                                UpdatePerson.financial = GetCheckBoxStringValue(checkRespFinancial);
                                                                UpdatePerson.representation = GetCheckBoxStringValue(checkRespRepresentation);
                                                                UpdatePerson.training = GetCheckBoxStringValue(checkRespTraining);
                                                                UpdatePerson.recruitment = GetCheckBoxStringValue(checkRespRecruitment);
                                                                UpdatePerson.gardavetting = GetCheckBoxStringValue(checkRespGardavetting);
                                                                UpdatePerson.clinical = GetCheckBoxStringValue(checkRespClinical);
                                                                UpdatePerson.marketing = GetCheckBoxStringValue(checkRespMarketing);
                                                                UpdatePerson.hr = GetCheckBoxStringValue(checkResphr);
                                                                // UpdatePerson.business = GetCheckBoxStringValue(checkRespBusiness);
                                                                // UpdatePerson.procurement = GetCheckBoxStringValue(checkRespProcurement);
                                                                UpdatePerson.accounts = GetCheckBoxStringValue(checkRespAccounts);
                                                                UpdatePerson.nhimeetings = GetCheckBoxStringValue(checkRespNHImeetings);
                                                                UpdatePerson.nhievents = GetCheckBoxStringValue(checkRespNHIevents);
                                                                CRMBase[0] = UpdatePerson;
                                                                CRMUpdateResult = MvcApplication.CRMWebService.update("Person", CRMBase);
                                                                #endregion

                                                                #region Update Email Address for each person
                                                                email UpdtEmailAddress = new email();
                                                                CRMBase = new ewarebase[1];
                                                                UpdtEmailAddress.emailid = Convert.ToInt32(_EmailAddressId);
                                                                UpdtEmailAddress.emailidSpecified = true;
                                                                UpdtEmailAddress.emailaddress = _EmailAddress;

                                                                CRMBase[0] = UpdtEmailAddress;
                                                                CRMUpdateResult = MvcApplication.CRMWebService.update("Email", CRMBase);
                                          
                                #endregion


                            }
                            catch (Exception ex)
                            {
                                DataAccess.Generatelog("Error in SetPersonFields");
                                DataAccess.Generatelog("Error Details:" + ex.StackTrace.ToString());
                            }
                        }
                    }
                }
             */
            #endregion

            #region New Code.
            try
            {
                DataTable dtPersons = MvcApplication.GetPortalAccessPerson(companyid, 0);
                if (dtPersons.Rows.Count > 0)
                {
                    foreach (DataRow RowData in dtPersons.Rows)
                    {

                        int Id = 0, EmailId = 0;
                        string EmailAddress = "";
                        string _Status = "";
                        Id = Convert.ToInt32(RowData["Pers_personid"].ToString());
                        _Status = Convert.ToString(RowData["pers_Status"].ToString());
                        char Regulation = 'N', Financial = 'N', Representation = 'N', Training = 'N', Recruitment = 'N', Gardavetting = 'N', Clinical = 'N',
                           Marketing = 'N', Hr = 'N', Accounts = 'N', NHIMeetings = 'N', NHIEvents = 'N', NHITraining = 'N', NHIActCordinator = 'N';
                        //if (Convert.ToString(RowData["pers_Status"].ToString()) == "Active")
                        //{
                            #region Get Person Collection(Checkboxes) values.
                            if (!string.IsNullOrEmpty(Request.Form["Regulation" + Id]))
                            Regulation = Convert.ToChar(Request.Form["Regulation" + Id].Contains("true") ? "Y" : "N");

                        if (!string.IsNullOrEmpty(Request.Form["HIQA" + Id]))
                            Recruitment = Convert.ToChar(Request.Form["HIQA" + Id].Contains("true") ? "Y" : "N");

                        if (!string.IsNullOrEmpty(Request.Form["Clinical" + Id]))
                            Clinical = Convert.ToChar(Request.Form["Clinical" + Id].Contains("true") ? "Y" : "N");

                        if (!string.IsNullOrEmpty(Request.Form["Financial" + Id]))
                            Financial = Convert.ToChar(Request.Form["Financial" + Id].Contains("true") ? "Y" : "N");

                        if (!string.IsNullOrEmpty(Request.Form["Accounts" + Id]))
                            Accounts = Convert.ToChar(Request.Form["Accounts" + Id].Contains("true") ? "Y" : "N");

                        if (!string.IsNullOrEmpty(Request.Form["hr" + Id]))
                            Hr = Convert.ToChar(Request.Form["hr" + Id].Contains("true") ? "Y" : "N");

                        if (!string.IsNullOrEmpty(Request.Form["Gardavetting" + Id]))
                            Gardavetting = Convert.ToChar(Request.Form["Gardavetting" + Id].Contains("true") ? "Y" : "N");

                        if (!string.IsNullOrEmpty(Request.Form["Representation" + Id]))
                            Representation = Convert.ToChar(Request.Form["Representation" + Id].Contains("true") ? "Y" : "N");

                        if (!string.IsNullOrEmpty(Request.Form["NHIevents" + Id]))
                            NHIEvents = Convert.ToChar(Request.Form["NHIevents" + Id].Contains("true") ? "Y" : "N");

                        if (!string.IsNullOrEmpty(Request.Form["Training" + Id]))
                            Training = Convert.ToChar(Request.Form["Training" + Id].Contains("true") ? "Y" : "N");

                        if (!string.IsNullOrEmpty(Request.Form["Marketing" + Id]))
                            Marketing = Convert.ToChar(Request.Form["Marketing" + Id].Contains("true") ? "Y" : "N");

                        if (!string.IsNullOrEmpty(Request.Form["NHImeetings" + Id]))
                            NHIMeetings = Convert.ToChar(Request.Form["NHImeetings" + Id].Contains("true") ? "Y" : "N");

                        if (!string.IsNullOrEmpty(Request.Form["NHITraining" + Id]))
                            NHITraining = Convert.ToChar(Request.Form["NHITraining" + Id].Contains("true") ? "Y" : "N");

                        if (!string.IsNullOrEmpty(Request.Form["NHIActCordinator" + Id]))
                            NHIActCordinator = Convert.ToChar(Request.Form["NHIActCordinator" + Id].Contains("true") ? "Y" : "N");

                        

                        #endregion

                        #region Get Email Id and Address.
                        EmailAddress = Convert.ToString(Request.Form["Email" + Id]);
                        EmailId = Convert.ToInt32(Request.Form["_HdnEmailId" + Id]);
                        #endregion

                        string result = MvcApplication.UpdatePeopleList(Id, EmailId, EmailAddress, Regulation, Representation, Training, Financial, Recruitment, Gardavetting, Clinical,
                            Marketing, Hr, Accounts, NHIMeetings, NHIEvents, NHIActCordinator, NHITraining);
                       // }
                    }
                }
                dtPersons.Clear();
                dtPersons.Dispose();
            }
            catch (Exception ex)
            {
                DataAccess.Generatelog("Error in SetPersonFields");
                DataAccess.Generatelog("Error Details:" + ex.StackTrace.ToString());
            }
            
            #endregion

            ViewBag.CommunicationUpdated = "Communication Setting Updated Successfully";
            return RedirectToAction("Details", "MyPeople", new { companyid = Session["companyid"], personid = Session["personid"] });
        }

        public int PortalAccessPersonEntry(int compId, int PersId, int PhoneId, int EmailId, People objPeople)
        {

            string FirstName = "", LastName = "", Role = "", Title = "", EmailAddress = "", PhoneNumber = "";
            char Regulation = 'N', Funding = 'N', Financial = 'N', Representation = 'N', Training = 'N', Recruitment = 'N', Gardavetting = 'N', Clinical = 'N',
                Marketing = 'N', Hr = 'N', Business = 'N', Procurement = 'N', Accounts = 'N', NHIMeetings = 'N', NHIEvents = 'N',NHITraining='N', NHIActCordinator = 'N';

            try
            {
                #region Add Person


                if (!string.IsNullOrEmpty(objPeople.Title))
                    Title = objPeople.Title;
                if (!string.IsNullOrEmpty(objPeople.PersonFirstName))
                    FirstName = objPeople.PersonFirstName;
                if (!string.IsNullOrEmpty(objPeople.PersonLasttName))
                    LastName = objPeople.PersonLasttName;
                if (!string.IsNullOrEmpty(objPeople.Role))
                    Role = objPeople.Role;
                if (!string.IsNullOrEmpty(objPeople.Email))
                    EmailAddress = objPeople.Email;
                if (!string.IsNullOrEmpty(objPeople.Phone))
                    PhoneNumber = objPeople.Phone;

                Regulation = SetCheckBoxvalue(objPeople.Regulation);
                Funding = SetCheckBoxvalue(objPeople.Funding);
                Financial = SetCheckBoxvalue(objPeople.Financial);
                Representation = SetCheckBoxvalue(objPeople.Representation);
                Training = SetCheckBoxvalue(objPeople.Training);
                Recruitment = SetCheckBoxvalue(objPeople.Recruitment);
                Gardavetting = SetCheckBoxvalue(objPeople.Gardavetting);
                Clinical = SetCheckBoxvalue(objPeople.Clinical);
                Marketing = SetCheckBoxvalue(objPeople.Marketing);
                Hr = SetCheckBoxvalue(objPeople.hr);
                Business = SetCheckBoxvalue(objPeople.Business);
                Procurement = SetCheckBoxvalue(objPeople.Procurement);
                Accounts = SetCheckBoxvalue(objPeople.Accounts);
                NHIMeetings = SetCheckBoxvalue(objPeople.NHImeetings);
                NHIEvents = SetCheckBoxvalue(objPeople.NHIevents);
                NHIEvents = SetCheckBoxvalue(objPeople.NHITraining);
                NHIActCordinator = SetCheckBoxvalue(objPeople.NHIActCordinator);
                PersId = MvcApplication.PortalAccessPerson(compId, PersId, FirstName, LastName, Role, Title, EmailId, EmailAddress, PhoneId, PhoneNumber,
                    Regulation, Funding, Financial, Representation, Training, Recruitment, Gardavetting, Clinical, Marketing, Hr, Business, Procurement, 
                    Accounts, NHIMeetings, NHIEvents,NHITraining,NHIActCordinator);


                #endregion
            }
            catch (Exception ex)
            {
                DataAccess.Generatelog("Error in Create People. " + ex.Message);
            }
            return PersId;
        }

    }
}
