using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Nursing_Homes.Models;
using Nursing_Homes.CRMWebService;
using Nursing_Homes.Repository;
using System.Data;
using System.Configuration;


namespace Nursing_Homes.Controllers
{
    public class RegisterMemberController : Controller
    {
        List<SelectListItem> ListOfCountries = new List<SelectListItem>();

        [HttpPost]
        public ActionResult ProcessForm(RegisterMember objNewMember, string save, string cancel)
        {
            return RedirectToAction("Login", "Home");
        }

        //
        // GET: /RegisterMember/
        public ActionResult Index()
        {
            return View();
        }

        //
        // GET: /RegisterMember/Details/5
        public ActionResult Details(int id)
        {

            return View();
        }

        //
        // GET: /RegisterMember/Create
        [HttpGet]
        public ActionResult Create()
        {
            DataAccess.Generatelog("Error in CreateCommunication ");
            //MvcApplication.LogonWebService();
            RegisterMember objRegisterMember = new RegisterMember();

            ViewBag.PartOfGroup = objRegisterMember.PartOfGroup;

            ViewBag.ListOFCountries = GetOptions("addr_country");
            return View();
        }

        //
        // POST: /RegisterMember/Create
        [HttpPost]
        public ActionResult Create(RegisterMember objRegisterMember, int? PartOfGroup)
        {
            //MvcApplication.LogonWebService();
            try
            {
                if (objRegisterMember.PartOfGroup == 1)
                {
                    this.ModelState.Remove("CompanyName");
                    //RK:24Oct2017:ToDo
                    this.ModelState.Remove("NumberOfBeds");
                }
                else
                {
                    this.ModelState.Remove("InvoicingByGroup");
                }

                // TODO: Add insert logic here
                if (ModelState.IsValid)
                {
                    int iCompanyID = 0;
                    if (objRegisterMember.PartOfGroup == 1)
                    {
                        // Create Group Company
                        #region Create Group Company
                        bool IsLoginCreated = false;
                        string sPortalUserName = "";
                        string sPortalPassword = "";
                        int iAdminPersonID = 0;
                        iCompanyID = CreateGroupCompany(objRegisterMember);

                        if (iCompanyID > 0)
                        {
                            //IsLoginCreated = CreatePortalLogin(iCompanyID, ref sPortalUserName, ref sPortalPassword, objRegisterMember.AdminEmailAddress, iAdminPersonID.ToString());
                            IsLoginCreated = _CreatePortalLogin(iCompanyID, ref sPortalUserName, ref sPortalPassword, objRegisterMember.AdminEmailAddress);
                        }

                        if (IsLoginCreated == true)
                        {
                            #region Update Portal Credentails
                            //Update Portal Credentails
                            /*
                            ewarebase[] CRMBase = new ewarebase[1];

                            updateresult CRMUpdateResult;
                            person UpdatePerson = new person();

                            CRMBase = new ewarebase[1];
                            UpdatePerson.personid = iAdminPersonID;
                            UpdatePerson.personidSpecified = true;
                            UpdatePerson.username = sPortalUserName;
                            UpdatePerson.password = sPortalPassword;
                            UpdatePerson.isenabled = "Y";
                            CRMBase[0] = UpdatePerson;
                            CRMUpdateResult = MvcApplication.CRMWebService.update("Person", CRMBase);
                             */
                            #endregion

                            TempData["SignUpMessage"] = "Signup process completed successfully. Login credentials sent to default email address.";
                        }
                        else
                        {
                            if (iCompanyID > 0)
                            {
                                TempData["SignUpMessage"] = "Signup process completed successfully. Kindly contact NHI for more credentials.";
                            }
                            else
                            {
                                TempData["SignUpMessage"] = "Signup process not completed successfully! Please contact NHI for more details.";
                            }

                        }
                        #endregion

                    }
                    else if (objRegisterMember.PartOfGroup == 0)
                    {
                        //Create Company With Nursing Home.
                        #region Create Single Nursing Home Cmpany

                        bool isPersonCreated = false;
                        bool IsLoginCreated = false;
                        string sPortalUserName = "";
                        string sPortalPassword = "";
                        int iAdminPersonID = 0;

                        iCompanyID = CreateCompany(objRegisterMember, ref iAdminPersonID);
                        /*
                        if (iCompanyID > 0)
                        {
                            isPersonCreated = CreateRelatedPerson(iCompanyID, objRegisterMember, ref iAdminPersonID);
                        }
                        */


                        //IsLoginCreated = CreatePortalLogin(iCompanyID, ref sPortalUserName, ref sPortalPassword, objRegisterMember.AdminEmailAddress, iAdminPersonID.ToString());
                        if (iCompanyID > 0)
                            IsLoginCreated = _CreatePortalLogin(iCompanyID, ref sPortalUserName, ref sPortalPassword, objRegisterMember.AdminEmailAddress);


                        if (IsLoginCreated == true)
                        {
                            //Update Portal Credentails
                            #region Update Portal Credentails
                            /*
                            ewarebase[] CRMBase = new ewarebase[1];

                            updateresult CRMUpdateResult;
                            person UpdatePerson = new person();

                            CRMBase = new ewarebase[1];
                            UpdatePerson.personid = iAdminPersonID;
                            UpdatePerson.personidSpecified = true;
                            UpdatePerson.username = sPortalUserName;
                            UpdatePerson.password = sPortalPassword;
                            UpdatePerson.isenabled = "Y";
                            CRMBase[0] = UpdatePerson;
                            CRMUpdateResult = MvcApplication.CRMWebService.update("Person", CRMBase);
                             */
                            #endregion

                            TempData["SignUpMessage"] = "Signup Process Completed Sucessfully. Login Credentials sent to Default Email Address.";
                        }
                        else
                        {
                            TempData["SignUpMessage"] = "Signup Process Not Completed Sucessfully. Kindly Contact NHI for More Details for Login Credentails";
                        }
                        #endregion
                    }

                    //RK:2017Dec21: Set Person Policy.
                    //int iSetPolicy = MvcApplication.SetDefaultPersonPolicy(iCompanyID);


                    return RedirectToAction("SignUpCompleted");
                    //return View(objRegisterMember);
                }
                else
                {
                    ViewBag.PartOfGroup = objRegisterMember.PartOfGroup;
                    return View(objRegisterMember);
                }
            }
            catch
            {
                return View(objRegisterMember);
            }
        }

        //
        // GET: /RegisterMember/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        //
        // POST: /RegisterMember/Edit/5
        [HttpPost]
        public ActionResult Edit(int id, FormCollection collection)
        {
            try
            {
                // TODO: Add update logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        //
        // GET: /RegisterMember/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        //
        // POST: /RegisterMember/Delete/5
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
        [HttpPost]
        public ActionResult Cancel()
        {
            return RedirectToAction("Login", "Home");
        }

        [HttpGet]
        public ActionResult SignUpCompleted()
        {
            //ViewBag.SignUpMessage = TempData["SignUpMessage"].ToString();
            //RK:03Jan2016:Fixed Null reference Error.
            ViewBag.SignUpMessage = Convert.ToString(TempData["SignUpMessage"]);
            return View();
        }

        public ActionResult CompanyDetails(RegisterMember objRegisterMember)
        {
            //MvcApplication.LogonWebService();
            ViewBag.PartOfGroup = objRegisterMember.PartOfGroup;
            return PartialView(objRegisterMember);
        }

        public ActionResult NursingHomeDetails(RegisterMember objRegisterMember, string GroupCompanyID)
        {
            ViewBag.PartOfGroup = objRegisterMember.PartOfGroup;
            if (!String.IsNullOrEmpty(GroupCompanyID))
            {
                ViewBag.GroupCompanyID = GroupCompanyID.ToString();
            }
            else
            {
                ViewBag.GroupCompanyID = null;
            }

            return PartialView(objRegisterMember);
        }

        public int CreateCompany(RegisterMember objRegisterMember, ref int iAdminPersonID)
        {
            //MvcApplication.LogonWebService();
            int iCompanyID = 0;

            ewarebase[] CRMBase = new ewarebase[1];
            company newCompany = new company();
            crmid newRecordID = new crmid();

            try
            {

                #region Company Fields
                /*
                newCompany.ces_partofgroup = "No";
                newCompany.partofgroup = "N";
                newCompany.name = objRegisterMember.GroupName;
                newCompany.nursinghomename = objRegisterMember.CompanyName;
                newCompany.nursinghomedescription = objRegisterMember.NursingHomeDesc;
                newCompany.vacancies = objRegisterMember.Vacanciespresent;
                newCompany.website = objRegisterMember.NursingHomeWebSiteAddress;
                newCompany.stage = "PendingPayment";
                newCompany.membershipstatus = "Non-Member";
                newCompany.hsecho = objRegisterMember.HCSCHO;
                newCompany.nhiregion = objRegisterMember.NHIRegion;
                newCompany.registeredbeds = objRegisterMember.NumberOfBeds;
                newCompany.registeredbedsSpecified = true;
                //GT:RK:20161229:Trading Name Field.
                newCompany.tradingname = objRegisterMember.TradingName;

                //GT:RK:S:20170102:if InvoicingByGroup is blank set IsInoive by as Nursing.
                if (objRegisterMember.InvoicingByGroup == null)
                    newCompany.invoicebygroup = "N";
                //GT:RK:E:20170102:if it InvoicingByGroup blank set IsInoive by as Nursing.

                //if (!objRegisterMember.TermsAndCondition != null)
                //    if (objRegisterMember.TermsAndCondition == true)
                //        Acceptpolicycharter="Y";
                //        //newCompany.acceptpolicycharter = "True";

                
                 */
                #endregion

                #region Company Phone Email
                /*
                newCompany.phone = new ewarebaselist();
                newCompany.phone.records = new ewarebase[1];
                newCompany.phone.entityname = "Phone";

                phone newCopmanyPhone = new phone();
                newCopmanyPhone.number = objRegisterMember.NursingHomeTelphoneNo;
                newCopmanyPhone.type = "Business";
                newCompany.phone.records[0] = newCopmanyPhone;

                newCompany.email = new ewarebaselist();
                newCompany.email.records = new ewarebase[1];
                newCompany.email.entityname = "Email";

                email newCompanyEmail = new email();
                newCompanyEmail.emailaddress = objRegisterMember.NursingHomeEmailAddress;
                newCompanyEmail.type = "Business";
                newCompany.email.records[0] = newCompanyEmail;
                */
                #endregion

                #region Company Address
                /*
                newCompany.address = new ewarebaselist();
                newCompany.address.records = new ewarebase[2];
                newCompany.address.entityname = "address";

                address newAddress = new address();
                newAddress.address1 = objRegisterMember.Address1;
                newAddress.address2 = objRegisterMember.Address2;
                newAddress.address3 = objRegisterMember.Address3;
                newAddress.state = objRegisterMember.County;
                newAddress.country = objRegisterMember.Country;
                //GT:RK:20170113:Town Field.
                newAddress.city = objRegisterMember.Town;

                newCompany.address.records[0] = newAddress;

                address newAddressNursingHomes = new address();
                newAddressNursingHomes.address1 = objRegisterMember.NursingHomesAddress1;
                newAddressNursingHomes.address2 = objRegisterMember.NursingHomesAddress2;
                newAddressNursingHomes.address3 = objRegisterMember.NursingHomesAddress3;
                newAddressNursingHomes.state = objRegisterMember.NursingHomeCounty;
                //GT:RK:20170113:Nursing Home Town Field.
                newAddressNursingHomes.city = objRegisterMember.NursingHomeTown;

                newCompany.address.records[1] = newAddressNursingHomes;

                 */
                #endregion

                #region Company Default Person With Phone and Email
                /* 
                newCompany.people = new ewarebaselist();
                newCompany.people.records = new ewarebase[1];
                newCompany.people.entityname = "person";

                person newPerson = new person();
                newPerson.firstname = objRegisterMember.Person1FirstName;
                newPerson.lastname = objRegisterMember.Person1LastName;
                newPerson.title = objRegisterMember.Person1Title;
                newPerson.role = "Owner";

                newPerson.phone = new ewarebaselist();
                newPerson.phone.records = new ewarebase[1];
                newPerson.phone.entityname = "Phone";

                phone newPersonPhone = new phone();
                newPersonPhone.number = objRegisterMember.Person1MobileNo;
                newPersonPhone.type = "Mobile";
                newPerson.phone.records[0] = newPersonPhone;

                newPerson.email = new ewarebaselist();
                newPerson.email.records = new ewarebase[1];
                newPerson.email.entityname = "Email";

                email newPersonEmail = new email();
                newPersonEmail.emailaddress = objRegisterMember.Person1EmailAddress;
                newPersonEmail.type = "Business";
                newPerson.email.records[0] = newPersonEmail;

                newCompany.people.records[0] = newPerson;

                  */
                #endregion

                #region MyRegion
                /*
                //CRMBase[0] = newCompany;
                //addresult CRMAddResult = MvcApplication.CRMWebService.add("company", CRMBase);
                //newRecordID = (crmid)CRMAddResult.records[0];
                //iCompanyID = Convert.ToInt32(((Nursing_Homes.CRMWebService.crmid)(CRMAddResult.records[0])).crmid1.ToString());

                ////RK:20170119:Update Account Type.
                //UpdateAddressType(iCompanyID, "SingleNH", "");
                */
                #endregion

                #region Create Admin User
                /*
                person newAdmin = new person();

                newAdmin.firstname = objRegisterMember.AdminFirstName;
                newAdmin.lastname = objRegisterMember.AdminlastName;
                newAdmin.companyid = iCompanyID;
                newAdmin.companyidSpecified = true;
                newAdmin.role = "Administrator";

                newAdmin.phone = new ewarebaselist();
                newAdmin.phone.records = new ewarebase[1];
                newAdmin.phone.entityname = "Phone";

                phone newAdminPhone = new phone();
                newAdminPhone.number = objRegisterMember.AdminPhone;
                newAdminPhone.type = "Mobile";
                newAdmin.phone.records[0] = newAdminPhone;

                newAdmin.email = new ewarebaselist();
                newAdmin.email.records = new ewarebase[1];
                newAdmin.email.entityname = "Email";

                email newAdminEmail = new email();
                newAdminEmail.emailaddress = objRegisterMember.AdminEmailAddress;
                newAdminEmail.type = "Business";
                newAdmin.email.records[0] = newAdminEmail;


                //CRMBase[0] = newAdmin;
                //addresult CRMAddPersonResult = MvcApplication.CRMWebService.add("Person", CRMBase);
                //newRecordID = new crmid();
                //newRecordID = (crmid)CRMAddPersonResult.records[0];
                //iAdminPersonID = Convert.ToInt32(((Nursing_Homes.CRMWebService.crmid)(CRMAddPersonResult.records[0])).crmid1.ToString());
                */
                #endregion

                //RK:18 Jan 2018: New code
                #region Declarations

                string TradingName = "";
                string compAddr1 = "", compAddr2 = "", compAddr3 = "", compCity = "", compState = "", compCountry = "";
                string compTitle = "", compFirstName = "", compLastName = "", compMibileno = "";
                string AdmFirstName = "", AdmLastName = "", AdmMibileno = "", UserName = "", Password = "";
                string NHIDesc = "", NHIPhoneNo = "", NHIwebAddress = "", NHIAddr1 = "", NHIAddr2 = "", NHIAddr3 = "", NHICity = "", NHIState = "";
                string RegFirstName = "", RegLastName = "", RegMobileno = "", DirFirstName = "", DirLastName = "", DirMibileno = "";
                string AccFirstName = "", AccLastName = "", AccMobileno = "", AccAddr1 = "", AccAddr2 = "", AccAddr3 = "", AccCity = "", AccState = "";
                string Acceptpolicycharter = "N", Invoicebygroup = "N", Vacanciespresent = "";
                #endregion

                #region Validations

                /* NHI Address */

                if (!string.IsNullOrEmpty(objRegisterMember.NursingHomeDesc))
                    NHIDesc = objRegisterMember.NursingHomeDesc;

                if (!string.IsNullOrEmpty(objRegisterMember.NursingHomesAddress1))
                    NHIAddr1 = objRegisterMember.NursingHomesAddress1;
                if (!string.IsNullOrEmpty(objRegisterMember.NursingHomesAddress2))
                    NHIAddr2 = objRegisterMember.NursingHomesAddress2;
                if (!string.IsNullOrEmpty(objRegisterMember.NursingHomesAddress3))
                    NHIAddr3 = objRegisterMember.NursingHomesAddress3;
                if (!string.IsNullOrEmpty(objRegisterMember.NursingHomeTown))
                    NHICity = objRegisterMember.NursingHomeTown;
                if (!string.IsNullOrEmpty(objRegisterMember.NursingHomeCounty))
                    NHIState = objRegisterMember.NursingHomeCounty;

                /* Company NHI */
                if (!string.IsNullOrEmpty(objRegisterMember.TradingName))
                    TradingName = objRegisterMember.TradingName.Trim();

                if (!string.IsNullOrEmpty(objRegisterMember.NursingHomeTelphoneNo))
                    NHIPhoneNo = objRegisterMember.NursingHomeTelphoneNo;

                if (!string.IsNullOrEmpty(objRegisterMember.NursingHomeWebSiteAddress))
                    NHIwebAddress = objRegisterMember.NursingHomeWebSiteAddress;

                if (!string.IsNullOrEmpty(objRegisterMember.Address1))
                    compAddr1 = objRegisterMember.Address1;
                if (!string.IsNullOrEmpty(objRegisterMember.Address2))
                    compAddr2 = objRegisterMember.Address2;
                if (!string.IsNullOrEmpty(objRegisterMember.Address3))
                    compAddr3 = objRegisterMember.Address3;
                if (!string.IsNullOrEmpty(objRegisterMember.Town))
                    compCity = objRegisterMember.Town;
                if (!string.IsNullOrEmpty(objRegisterMember.County))
                    compState = objRegisterMember.County;
                if (!string.IsNullOrEmpty(objRegisterMember.Country))
                    compCountry = objRegisterMember.Country;

                /* Owner */
                if (!string.IsNullOrEmpty(objRegisterMember.Person1Title))
                    compTitle = objRegisterMember.Person1Title;

                if (!string.IsNullOrEmpty(objRegisterMember.Person1FirstName))
                    compFirstName = objRegisterMember.Person1FirstName;

                if (!string.IsNullOrEmpty(objRegisterMember.Person1LastName))
                    compLastName = objRegisterMember.Person1LastName;

                if (!string.IsNullOrEmpty(objRegisterMember.Person1MobileNo))
                    compMibileno = objRegisterMember.Person1MobileNo;


                /* Portal Administrator  */
                if (!string.IsNullOrEmpty(objRegisterMember.AdminFirstName))
                    AdmFirstName = objRegisterMember.AdminFirstName.Trim();

                if (!string.IsNullOrEmpty(objRegisterMember.AdminlastName))
                    AdmLastName = objRegisterMember.AdminlastName.Trim();

                if (!string.IsNullOrEmpty(objRegisterMember.AdminPhone))
                    AdmMibileno = objRegisterMember.AdminPhone;

                /* Registered Provider */
                if (!string.IsNullOrEmpty(objRegisterMember.RegisteredProviderFirstName))
                    RegFirstName = objRegisterMember.RegisteredProviderFirstName.Trim();

                if (!string.IsNullOrEmpty(objRegisterMember.RegisteredProviderLastName))
                    RegLastName = objRegisterMember.RegisteredProviderLastName.Trim();

                if (!string.IsNullOrEmpty(objRegisterMember.RegisteredProviderPhone))
                    RegMobileno = objRegisterMember.RegisteredProviderPhone;

                /* Director of Nursing/Person */
                if (!string.IsNullOrEmpty(objRegisterMember.DirectorFirstName))
                    DirFirstName = objRegisterMember.DirectorFirstName.Trim();

                if (!string.IsNullOrEmpty(objRegisterMember.DirectorLastName))
                    DirLastName = objRegisterMember.DirectorLastName.Trim();

                if (!string.IsNullOrEmpty(objRegisterMember.DirectorPhone))
                    DirMibileno = objRegisterMember.DirectorPhone;

                /* Accounting/Invoicing  */
                if (!string.IsNullOrEmpty(objRegisterMember.AccountingFirstName))
                    AccFirstName = objRegisterMember.AccountingFirstName.Trim();

                if (!string.IsNullOrEmpty(objRegisterMember.AccountingLastName))
                    AccLastName = objRegisterMember.AccountingLastName.Trim();

                if (!string.IsNullOrEmpty(objRegisterMember.AccountingPhone))
                    AccMobileno = objRegisterMember.AccountingPhone;

                if (!string.IsNullOrEmpty(objRegisterMember.AccountingAddress1))
                    AccAddr1 = objRegisterMember.AccountingAddress1;
                if (!string.IsNullOrEmpty(objRegisterMember.AccountingAddress2))
                    AccAddr2 = objRegisterMember.AccountingAddress2;
                if (!string.IsNullOrEmpty(objRegisterMember.AccountingAddress3))
                    AccAddr3 = objRegisterMember.AccountingAddress3;
                if (!string.IsNullOrEmpty(objRegisterMember.AccountingTown))
                    AccCity = objRegisterMember.AccountingTown;

                if (!string.IsNullOrEmpty(objRegisterMember.AccountingCounty))
                    AccState = objRegisterMember.AccountingCounty;


                if (!objRegisterMember.TermsAndCondition != null)
                    if (objRegisterMember.TermsAndCondition == true)
                        Acceptpolicycharter = "Y";
                //newCompany.acceptpolicycharter = "True";

                if (objRegisterMember.InvoicingByGroup == null)
                    Invoicebygroup = "N";

                if (objRegisterMember.Vacanciespresent != null)
                    Vacanciespresent = objRegisterMember.Vacanciespresent;


                MyNursingHomesController onjNHI = new MyNursingHomesController();
                UserName = onjNHI.GetUserName(objRegisterMember.AdminFirstName.Trim(), objRegisterMember.AdminlastName.Trim());
                Password = MyNursingHomesController.GeneratePassword(8, 4);
                #endregion

                #region Call Function
                iCompanyID = MvcApplication.CreateGroupNHI(0, objRegisterMember.GroupName.Trim(), objRegisterMember.CompanyName.Trim(), NHIDesc, Vacanciespresent, NHIwebAddress,
                  objRegisterMember.HCSCHO, objRegisterMember.NHIRegion, objRegisterMember.NumberOfBeds, TradingName, Invoicebygroup, Acceptpolicycharter, 0, NHIPhoneNo,
                  0, objRegisterMember.NursingHomeEmailAddress, 0, compAddr1, compAddr2, compAddr3, compCity, compState, compCountry,
                  0, NHIAddr1, NHIAddr2, NHIAddr3, NHICity, NHIState, 0, compFirstName, compLastName, compTitle, 0, compMibileno, 0, objRegisterMember.Person1EmailAddress,
                  0, AdmFirstName, AdmLastName, 0, AdmMibileno, 0, objRegisterMember.AdminEmailAddress, UserName, Password, 0, RegFirstName, RegLastName, 0, RegMobileno,
                  0, objRegisterMember.RegisteredProviderEmailAddress, 0, DirFirstName, DirLastName, 0, DirMibileno, 0, objRegisterMember.DirectorEmailAddress, 0, AccFirstName,
                  AccLastName, 0, AccMobileno, 0, objRegisterMember.AccountingEmailAddress, 0, AccAddr1, AccAddr2, AccAddr3, AccCity, AccState);
                #endregion

            }
            catch (Exception ex)
            {
                iCompanyID = 0;
                DataAccess.Generatelog("Error In CreateCompany");
                DataAccess.Generatelog("Error Details : " + ex.StackTrace);
            }

            return iCompanyID;
        }

        //public int CreateGroupCompany(RegisterMember objRegisterMember, ref int iAdminPersonID)
        public int CreateGroupCompany(RegisterMember objRegisterMember)
        {
            //MvcApplication.LogonWebService();
            int iCompanyID = 0;
            //ewarebase[] CRMBase = new ewarebase[1];
            //company newCompany = new company();
            //crmid newRecordID = new crmid();

            try
            {

                #region Group Company
                /*
                newCompany.ces_partofgroup = "N";
                newCompany.name = objRegisterMember.GroupName;
                newCompany.isgroupcompany = "Y";
                newCompany.stage = "PendingPayment";
                newCompany.membershipstatus = "Non-Member";
                newCompany.invoicebygroup = objRegisterMember.InvoicingByGroup;
                //GT:RK:20161229:Trading Name Field.
                newCompany.tradingname = objRegisterMember.TradingName;
                //RK:13Sept217:Set part of group No for both Single Group and part of Group with invoice by NH.
                newCompany.partofgroup = "N";

                if (newCompany.invoicebygroup.ToLower() == "y")
                {
                    newCompany.allowpayment = "Y";
                    //newCompany.partofgroup = "N";
                }
                else if (newCompany.invoicebygroup.ToLower() == "n")
                {
                    newCompany.allowpayment = "N";
                    //newCompany.partofgroup = "Y";
                }
                 * */
                #endregion

                #region Company Address
                /*
                newCompany.address = new ewarebaselist();
                newCompany.address.records = new ewarebase[1];
                newCompany.address.entityname = "address";

                address newAddress = new address();
                newAddress.address1 = objRegisterMember.Address1;
                newAddress.address2 = objRegisterMember.Address2;
                newAddress.address3 = objRegisterMember.Address3;
                newAddress.state = objRegisterMember.County;
                newAddress.country = objRegisterMember.Country;
                //GT:RK:20170113:Trading Name Field.
                newAddress.city = objRegisterMember.Town;

                newCompany.address.records[0] = newAddress;

                //address newAddressNursingHomes = new address();
                //newAddressNursingHomes.address1 = objRegisterMember.NursingHomesAddress1;
                //newAddressNursingHomes.address2 = objRegisterMember.NursingHomesAddress2;
                //newAddressNursingHomes.address3 = objRegisterMember.NursingHomesAddress3;
                //newAddressNursingHomes.state = objRegisterMember.NursingHomeCounty;
                //newCompany.address.records[1] = newAddressNursingHomes;
                */
                #endregion

                #region Company Default Person With Phone and Email
                /*
                newCompany.people = new ewarebaselist();
                newCompany.people.records = new ewarebase[1];
                newCompany.people.entityname = "person";

                person newPerson = new person();
                newPerson.firstname = objRegisterMember.Person1FirstName;
                newPerson.lastname = objRegisterMember.Person1LastName;
                newPerson.title = objRegisterMember.Person1Title;
                newPerson.role = "Owner";

                newPerson.phone = new ewarebaselist();
                newPerson.phone.records = new ewarebase[1];
                newPerson.phone.entityname = "Phone";

                phone newPersonPhone = new phone();
                newPersonPhone.number = objRegisterMember.Person1MobileNo;
                newPersonPhone.type = "Mobile";
                newPerson.phone.records[0] = newPersonPhone;

                newPerson.email = new ewarebaselist();
                newPerson.email.records = new ewarebase[1];
                newPerson.email.entityname = "Email";

                email newPersonEmail = new email();
                newPersonEmail.emailaddress = objRegisterMember.Person1EmailAddress;
                newPersonEmail.type = "Business";
                newPerson.email.records[0] = newPersonEmail;

                newCompany.people.records[0] = newPerson;

                
                CRMBase[0] = newCompany;
                addresult CRMAddResult = MvcApplication.CRMWebService.add("company", CRMBase);
                newRecordID = (crmid)CRMAddResult.records[0];
                iCompanyID = Convert.ToInt32(((Nursing_Homes.CRMWebService.crmid)(CRMAddResult.records[0])).crmid1.ToString());

                //RK:20170119:Update Address type for Single Nursing Home.
                UpdateAddressType(iCompanyID, "SingleNH", "N"); //Part Of group N              
                */
                #endregion

                #region Create Admin User
                /*
                person newAdmin = new person();

                newAdmin.firstname = objRegisterMember.AdminFirstName;
                newAdmin.lastname = objRegisterMember.AdminlastName;
                newAdmin.companyid = iCompanyID;
                newAdmin.companyidSpecified = true;
                newAdmin.role = "Administrator";

                newAdmin.phone = new ewarebaselist();
                newAdmin.phone.records = new ewarebase[1];
                newAdmin.phone.entityname = "Phone";

                phone newAdminPhone = new phone();
                newAdminPhone.number = objRegisterMember.AdminPhone;
                newAdminPhone.type = "Mobile";
                newAdmin.phone.records[0] = newAdminPhone;

                newAdmin.email = new ewarebaselist();
                newAdmin.email.records = new ewarebase[1];
                newAdmin.email.entityname = "Email";

                email newAdminEmail = new email();
                newAdminEmail.emailaddress = objRegisterMember.AdminEmailAddress;
                newAdminEmail.type = "Business";
                newAdmin.email.records[0] = newAdminEmail;

                
                CRMBase[0] = newAdmin;
                addresult CRMAddPersonResult = MvcApplication.CRMWebService.add("Person", CRMBase);
                newRecordID = new crmid();
                newRecordID = (crmid)CRMAddPersonResult.records[0];
                iAdminPersonID = Convert.ToInt32(((Nursing_Homes.CRMWebService.crmid)(CRMAddPersonResult.records[0])).crmid1.ToString());
                */
                #endregion

                //RK:16Jan2018:
                #region New Source Code.
                string _ptitle = "", _username = "", _password = "", _Acceptpolicycharter = "N";
                string _addr1 = "", _addr2 = "", _addr3 = "", _city = "", _state = "", _country = "";
                string PersMobile = "", AdmPhone = "";


                if (objRegisterMember.TermsAndCondition != null)
                    if (objRegisterMember.TermsAndCondition == true)
                        _Acceptpolicycharter = "Y"; //newCompany.acceptpolicycharter = "True";  

                if (!string.IsNullOrEmpty(objRegisterMember.Address1))
                    _addr1 = objRegisterMember.Address1;
                if (!string.IsNullOrEmpty(objRegisterMember.Address2))
                    _addr2 = objRegisterMember.Address2;
                if (!string.IsNullOrEmpty(objRegisterMember.Address3))
                    _addr3 = objRegisterMember.Address3;

                if (!string.IsNullOrEmpty(objRegisterMember.Town))
                    _city = objRegisterMember.Town;
                if (!string.IsNullOrEmpty(objRegisterMember.County))
                    _state = objRegisterMember.County;
                if (!string.IsNullOrEmpty(objRegisterMember.Country))
                    _country = objRegisterMember.Country;
                if (!string.IsNullOrEmpty(objRegisterMember.Person1Title))
                    _ptitle = objRegisterMember.Person1Title;

                if (!string.IsNullOrEmpty(objRegisterMember.Person1MobileNo))
                    PersMobile = objRegisterMember.Person1MobileNo;


                if (!string.IsNullOrEmpty(objRegisterMember.AdminPhone))
                    AdmPhone = objRegisterMember.AdminPhone;

                MyNursingHomesController onjNHI = new MyNursingHomesController();
                _username = onjNHI.GetUserName(objRegisterMember.AdminFirstName.Trim(), objRegisterMember.AdminlastName.Trim());
                _password = MyNursingHomesController.GeneratePassword(8, 4);

                iCompanyID = MvcApplication.CreateGroup(0, objRegisterMember.GroupName, objRegisterMember.InvoicingByGroup, objRegisterMember.TradingName, _Acceptpolicycharter,
                  0, _addr1, _addr2, _addr3, _country, _state, _city, _ptitle, 0, objRegisterMember.Person1FirstName.Trim(), objRegisterMember.Person1LastName.Trim(),
                  0, PersMobile, 0, objRegisterMember.Person1EmailAddress.Trim(), 0, objRegisterMember.AdminFirstName.Trim(),
                  objRegisterMember.AdminlastName.Trim(), 0, AdmPhone, 0, objRegisterMember.AdminEmailAddress.Trim(), _username, _password);
                #endregion


            }
            catch (Exception ex)
            {

                DataAccess.Generatelog("Error in CreateGroupCompany");
                DataAccess.Generatelog("Error Details : " + ex.StackTrace);
            }
            return iCompanyID;
        }

        //not in use
        public bool UpdateAddressType(int icompanyid, string CompanyType, string IsGroup)
        {
            //MvcApplication.LogonWebService();
            bool IsUpdated = false;

            try
            {
                #region Update Address Type
                DataSet dsAddress = DataAccess.getDataWithFieldList("address_link", "adli_personid is null and adli_companyid = '" + icompanyid + "' ", "AdLi_AddressLinkId,adli_addressid", "adli_addressid");
                if (dsAddress.Tables.Count > 0)
                {
                    int iCount = 0;
                    foreach (DataRow RowData in dsAddress.Tables[0].Rows)
                    {
                        int iAddressID = 0;
                        int iAddressLinkID = 0;
                        iCount++;
                        //iAddressID = Convert.ToInt32(dsAddress.Tables[0].Rows[0]["AddressId"].ToString());
                        iAddressID = Convert.ToInt32(RowData["AddressId"]);
                        iAddressLinkID = Convert.ToInt32(RowData["AddressLinkId"]);

                        ewarebase[] CRMBaseUpdate = new ewarebase[1];

                        updateresult CRMUpdateResult;
                        address_link UpdateAddress = new address_link();

                        CRMBaseUpdate = new ewarebase[1];
                        UpdateAddress.addressid = iAddressID;
                        UpdateAddress.addresslinkid = iAddressLinkID;
                        UpdateAddress.addresslinkidSpecified = true;
                        UpdateAddress.addressidSpecified = true;

                        if (CompanyType == "SingleNH")
                        {
                            if (iCount == 1)
                            {
                                UpdateAddress.type = "Registered";
                            }
                            else if (iCount == 2)
                            {
                                UpdateAddress.type = "NursingHome";
                            }

                            //RK:S:2017Sept07:Add Sales ladger Entry for Group.
                            int Result = 0;
                            if (IsGroup == "N")
                                Result = MvcApplication.AddAddressLink(icompanyid, iAddressID, "SalesLedger");
                            //RK:E:2017Sept07:Add Sales ladger Entry for Group.
                        }
                        else
                        {
                            UpdateAddress.type = "NursingHome";
                        }

                        CRMBaseUpdate[0] = UpdateAddress;
                        CRMUpdateResult = MvcApplication.CRMWebService.update("address_link", CRMBaseUpdate);
                    }
                }
                IsUpdated = true;
                #endregion
            }
            catch (Exception ex)
            {
                DataAccess.Generatelog("Error in UpdateAddressType");
                DataAccess.Generatelog("Error Details : " + ex.StackTrace);

                IsUpdated = false;
            }
            return IsUpdated;
        }

        //not in use
        public bool CreateRelatedPerson(int iCompanyID, RegisterMember objRegisterMember, ref int iAdminPersonID)
        {
            //MvcApplication.LogonWebService();
            bool IsPersonCreated = true;
            try
            {
                ewarebase[] CRMBasePerson = new ewarebase[3];
                person newRegisteredProvider = new person();
                person newDirector = new person();
                person newAccounting = new person();

                #region Add Registerd Provider

                newRegisteredProvider.firstname = objRegisterMember.RegisteredProviderFirstName;
                newRegisteredProvider.lastname = objRegisterMember.RegisteredProviderLastName;
                newRegisteredProvider.companyid = iCompanyID;
                newRegisteredProvider.companyidSpecified = true;
                newRegisteredProvider.role = "Provider";

                newRegisteredProvider.phone = new ewarebaselist();
                newRegisteredProvider.phone.records = new ewarebase[1];
                newRegisteredProvider.phone.entityname = "Phone";

                phone newRegProPhone = new phone();
                newRegProPhone.number = objRegisterMember.RegisteredProviderPhone;
                newRegProPhone.type = "Mobile";
                newRegisteredProvider.phone.records[0] = newRegProPhone;

                newRegisteredProvider.email = new ewarebaselist();
                newRegisteredProvider.email.records = new ewarebase[1];
                newRegisteredProvider.email.entityname = "Email";

                email newRegProEmail = new email();
                newRegProEmail.emailaddress = objRegisterMember.RegisteredProviderEmailAddress;
                newRegProEmail.type = "Business";
                newRegisteredProvider.email.records[0] = newRegProEmail;
                #endregion

                #region Add Director
                newDirector.firstname = objRegisterMember.DirectorFirstName;
                newDirector.lastname = objRegisterMember.DirectorLastName;
                newDirector.companyid = iCompanyID;
                newDirector.companyidSpecified = true;
                newDirector.role = "Director";

                newDirector.phone = new ewarebaselist();
                newDirector.phone.records = new ewarebase[1];
                newDirector.phone.entityname = "Phone";

                phone newDirectorPhone = new phone();
                newDirectorPhone.number = objRegisterMember.DirectorPhone;
                newDirectorPhone.type = "Mobile";
                newDirector.phone.records[0] = newDirectorPhone;

                newDirector.email = new ewarebaselist();
                newDirector.email.records = new ewarebase[1];
                newDirector.email.entityname = "Email";

                email newDirectorEmail = new email();
                newDirectorEmail.emailaddress = objRegisterMember.DirectorEmailAddress;
                newDirectorEmail.type = "Business";
                newDirector.email.records[0] = newDirectorEmail;
                #endregion

                #region Add Accounant
                newAccounting.firstname = objRegisterMember.AccountingFirstName;
                newAccounting.lastname = objRegisterMember.AccountingLastName;
                newAccounting.companyid = iCompanyID;
                newAccounting.companyidSpecified = true;
                newAccounting.role = "Accounting";

                newAccounting.address = new ewarebaselist();
                newAccounting.address.records = new ewarebase[1];
                newAccounting.address.entityname = "Address";

                address newAccountAddress = new address();
                newAccountAddress.address1 = objRegisterMember.AccountingAddress1;
                newAccountAddress.address2 = objRegisterMember.AccountingAddress2;
                newAccountAddress.address3 = objRegisterMember.AccountingAddress3;
                newAccountAddress.state = objRegisterMember.AccountingCounty;
                //GT:RK:20170113:Accounting Town Field.
                newAccountAddress.city = objRegisterMember.AccountingTown;

                newAccounting.address.records[0] = newAccountAddress;

                newAccounting.phone = new ewarebaselist();
                newAccounting.phone.records = new ewarebase[1];
                newAccounting.phone.entityname = "Phone";

                phone newAccountPhone = new phone();
                newAccountPhone.number = objRegisterMember.AccountingPhone;
                newAccountPhone.type = "Mobile";
                newAccounting.phone.records[0] = newAccountPhone;

                newAccounting.email = new ewarebaselist();
                newAccounting.email.records = new ewarebase[1];
                newAccounting.email.entityname = "Email";

                email newAccountEmail = new email();
                newAccountEmail.emailaddress = objRegisterMember.AccountingEmailAddress;
                newAccountEmail.type = "Business";
                newAccounting.email.records[0] = newAccountEmail;
                #endregion

                CRMBasePerson[0] = newRegisteredProvider;
                CRMBasePerson[1] = newDirector;
                CRMBasePerson[2] = newAccounting;


                addresult CRMAddPersonResult = MvcApplication.CRMWebService.add("Person", CRMBasePerson);
                crmid newRecordID = new crmid();
                newRecordID = (crmid)CRMAddPersonResult.records[2];
                int iAccountPersonID = Convert.ToInt32(((Nursing_Homes.CRMWebService.crmid)(CRMAddPersonResult.records[2])).crmid1.ToString());
                #region Update Address Type

                DataSet dsAddress = DataAccess.getDataWithFieldList("address_link", " adli_personid = '" + iAccountPersonID + "' ", "AdLi_AddressLinkId,adli_addressid", "adli_addressid");
                if (dsAddress.Tables.Count > 0)
                {
                    int iCount = 0;
                    foreach (DataRow RowData in dsAddress.Tables[0].Rows)
                    {
                        int iAddressID = 0;
                        int iAddressLinkID = 0;
                        iCount++;
                        //iAddressID = Convert.ToInt32(dsAddress.Tables[0].Rows[0]["AddressId"].ToString());
                        iAddressID = Convert.ToInt32(RowData["AddressId"]);
                        iAddressLinkID = Convert.ToInt32(RowData["AddressLinkId"]);

                        ewarebase[] CRMBaseUpdate = new ewarebase[1];

                        updateresult CRMUpdateResult;
                        address_link UpdateAddress = new address_link();

                        CRMBaseUpdate = new ewarebase[1];
                        UpdateAddress.addressid = iAddressID;
                        UpdateAddress.addresslinkid = iAddressLinkID;
                        UpdateAddress.addresslinkidSpecified = true;
                        UpdateAddress.addressidSpecified = true;
                        UpdateAddress.companyid = iCompanyID;
                        UpdateAddress.companyidSpecified = true;
                        if (iCount == 1)
                        {
                            UpdateAddress.type = "SalesLedger";
                        }

                        CRMBaseUpdate[0] = UpdateAddress;
                        CRMUpdateResult = MvcApplication.CRMWebService.update("address_link", CRMBaseUpdate);


                        // Link Account Address to Company Address
                        addresult CRMCompanyAddress;
                        ewarebase[] CRMBase = new ewarebase[1];
                        address_link newCompanyAddressLink = new address_link();
                        newCompanyAddressLink.addressid = iAddressID;
                        newCompanyAddressLink.addressidSpecified = true;
                        newCompanyAddressLink.companyid = iCompanyID;
                        newCompanyAddressLink.companyidSpecified = true;
                        newCompanyAddressLink.type = "SalesLedger";
                        CRMBase[0] = newCompanyAddressLink;
                        CRMCompanyAddress = MvcApplication.CRMWebService.add("address_link", CRMBase);
                    }
                }

                #endregion

            }
            catch (Exception ex)
            {
                DataAccess.Generatelog("Error in CreateRelatedPerson");
                DataAccess.Generatelog("Error Details : " + ex.StackTrace);
                IsPersonCreated = false;
            }

            return IsPersonCreated;
        }

        //not in use
        public bool CreateNursingHome()
        {
            bool IsValid = false;

            try
            {

            }
            catch (Exception ex)
            {
                DataAccess.Generatelog("Error In CreateNursingHome");
                DataAccess.Generatelog("Error Details : " + ex.StackTrace);
            }

            return IsValid;
        }
        //not in use
        public bool CreatePortalLogin(int iCompanyID, ref string sPortalUserName, ref string sPortalPassword, string sAdminEmailAddress, string sAdminPersonID)
        {
            //MvcApplication.LogonWebService();
            bool IsLoginCreated = false;
            try
            {
                try
                {
                    string sEmailTemplate = "";
                    string sSubject = "";
                    string sToEmailAddress = sAdminEmailAddress;
                    MyNursingHomesController objHome = new MyNursingHomesController();
                    objHome.GetEmailTemplate("PortalLogin", ref sEmailTemplate, ref sSubject);
                    objHome.BuildEmailBody(iCompanyID, ref sEmailTemplate, ref sToEmailAddress, ref sPortalUserName, ref sPortalPassword, sAdminPersonID);
                    objHome.SendEmail(sToEmailAddress, "other", sEmailTemplate, sSubject, iCompanyID, Convert.ToInt32(sAdminPersonID), 0);//0:Use for GardaVetting Only.
                    IsLoginCreated = true;
                }
                catch (Exception ex)
                {
                    IsLoginCreated = false;
                    DataAccess.Generatelog("Error In CreatePortalLogin");
                    DataAccess.Generatelog("Error Details : " + ex.StackTrace);
                }
            }
            catch (Exception ex)
            {
                IsLoginCreated = false;
                DataAccess.Generatelog("Error In CreatePortalLogin");
                DataAccess.Generatelog("Error Details : " + ex.StackTrace);
            }
            return IsLoginCreated;
        }

        public bool _CreatePortalLogin(int iCompanyID, ref string sPortalUserName, ref string sPortalPassword, string sAdminEmailAddress)
        {
            //MvcApplication.LogonWebService();
            bool IsLoginCreated = false;
            try
            {
                try
                {
                    int sAdminPersonID = 0;
                    string sEmailTemplate = "", sSubject = "";

                    MyNursingHomesController objHome = new MyNursingHomesController();
                    objHome.GetEmailTemplate("PortalLogin", ref sEmailTemplate, ref sSubject);
                    objHome._BuildEmailBody(iCompanyID, ref sEmailTemplate, ref sAdminPersonID);
                    IsLoginCreated=objHome.SendEmail(sAdminEmailAddress, "other", sEmailTemplate, sSubject, iCompanyID, sAdminPersonID, 0);//0:Use for GardaVetting Only.
                    //IsLoginCreated = true;
                }
                catch (Exception ex)
                {
                    IsLoginCreated = false;
                    DataAccess.Generatelog("Error In CreatePortalLogin");
                    DataAccess.Generatelog("Error Details : " + ex.StackTrace);
                }
            }
            catch (Exception ex)
            {
                IsLoginCreated = false;
                DataAccess.Generatelog("Error In CreatePortalLogin");
                DataAccess.Generatelog("Error Details : " + ex.StackTrace);
            }
            return IsLoginCreated;
        }

        public Dictionary<string, string> GetOptions(string sCaptionFamily)           //fetch the Country List type details from the table
        {
            //MvcApplication.LogonWebService();
            Dictionary<string, string> SelectionOptionsList = new Dictionary<string, string>();
            //DataSet ds = new DataSet();
            DataTable dt = new DataTable();

            try
            {
                #region old Code
                /*
                 //ds = DataAccess.getDataWithFieldList("Custom_captions", "capt_family = '" + sCaptionFamily + "' and capt_familytype='choices'", "capt_code,capt_us,capt_uk", "capt_uk");
                string _Query = " Select capt_code,capt_us,capt_uk From Custom_captions(Nolock) Where capt_family = '" + sCaptionFamily + "' and capt_familytype='choices'";
                dt = MvcApplication.GetDataTable(_Query);

                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow RowData in dt.Rows)
                    {
                        if (!String.IsNullOrEmpty(RowData["capt_uk"].ToString()))
                            SelectionOptionsList.Add(RowData["capt_code"].ToString(), RowData["capt_uk"].ToString());
                        else if (!String.IsNullOrEmpty(RowData["capt_us"].ToString()))
                            SelectionOptionsList.Add(RowData["capt_code"].ToString(), RowData["capt_us"].ToString());
                    }
                }

                dt.Clear();
                 */
                #endregion
                #region new Code.
                dt = MvcApplication.GetOptions(0, sCaptionFamily, "choices");
                if (dt.Rows.Count > 0)
                    foreach (DataRow RowData in dt.Rows)
                    {
                        SelectionOptionsList.Add(RowData["capt_code"].ToString(), RowData["capt_Caption"].ToString());
                    }


                dt.Clear();
                dt.Dispose();
                #endregion

            }
            catch (Exception ex)
            {

                DataAccess.Generatelog("Error in GetOptions for " + sCaptionFamily);
                DataAccess.Generatelog("Error Details : " + ex.StackTrace);
            }



            return SelectionOptionsList;

        }

        //not in use
        public bool CreateCommunication()
        {
            //MvcApplication.LogonWebService();
            bool IsCommunicationCreated = false;

            try
            {

            }
            catch (Exception ex)
            {

                DataAccess.Generatelog("Error in CreateCommunication ");
                DataAccess.Generatelog("Error Details: " + ex.StackTrace);
            }

            return IsCommunicationCreated;
        }

    }
}
