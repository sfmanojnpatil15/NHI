using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Nursing_Homes.Models;
using System.Data;
using Nursing_Homes.Repository;
using Nursing_Homes.CRMWebService;

namespace Nursing_Homes.Controllers
{
    [SessionExpireFilter]
    public class MyAccountController : Controller
    {
        //
        // GET: /MyAccount/        
        public ActionResult Index()
        {
            if (Session["companyid"] == null)
                return RedirectToAction("Login", "Home");

            return View();
        }

        [HttpPost]
        public ActionResult ProcessForm(RegisterMember objNewMember, string save, string cancel)
        {
            return RedirectToAction("Dashboard", "Dashboard");
        }

        public ActionResult HomeSummary(int companyid)
        {
            return View();
        }

        [HttpPost]
        public ActionResult HomeSummary(int companyid, RegisterMember objRegMember)
        {
            //if (ModelState.IsValid)
            //{                
            UpdateCompany(objRegMember);
            TempData["UpdtStatus"] = "Record updated successfully.";
            return RedirectToAction("Dashboard", "Dashboard", new { companyid = Session["companyid"].ToString(), personid = Session["personid"].ToString() });
            //}
            //else
            //    return View(objRegMember);
        }

        //
        // GET: /MyAccount/Details/5

        public ActionResult Details(int id)
        {
            //MvcApplication.LogonWebService();
            return View();
        }

        //
        // GET: /MyAccount/Create

        public ActionResult Create()
        {
            return View();
        }

        //
        // POST: /MyAccount/Create

        [HttpPost]
        public ActionResult Create(FormCollection collection)
        {
            //MvcApplication.LogonWebService();
            try
            {
                // TODO: Add insert logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        //
        // GET: /MyAccount/Edit/5

        public ActionResult Edit(int id)
        {
            return View();
        }

        //
        // POST: /MyAccount/Edit/5

        [HttpPost]
        public ActionResult Edit(int companyid, RegisterMember objRegMember)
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
        // GET: /MyAccount/Delete/5

        public ActionResult Delete(int id)
        {
            return View();
        }

        //
        // POST: /MyAccount/Delete/5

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
            return RedirectToAction("Dashboard", "Dashboard");
        }

        //1st Partial View Call
        public ActionResult HomeSummaryDetails(RegisterMember objRegisterMember)
        {
            RegisterMember objMemberDetails = new RegisterMember();
            try
            {
                #region Eware Data.
                /*
                //MvcApplication.LogonWebService();                

                queryentityresult CRMEntityResult;
                ewarebase CRMBase;
                ewarebase[] CRMBase2;
                ewarebase[] CRMBase3;
                ewarebase[] CRMBase4;
                ewarebaselist CRMCompanyPeople = new ewarebaselist();
                person CRMPerson;
                ewarebaselist CRMCompanyAddresses = new ewarebaselist();
                ewarebaselist CRMCompanyPhone = new ewarebaselist();
                ewarebaselist CRMCompanyEmail = new ewarebaselist();


                address CRMAddress;
                company CRMCompany;
                ewarebaselist CRMPeopleEmail = new ewarebaselist();
                ewarebaselist CRMPeoplePhone = new ewarebaselist();
                email CRMEamil;
                phone CRMPhone;

                //CRMEntityResult = MvcApplication.CRMWebService.queryentity(int.Parse(Session["companyid"].ToString()), "Company");
                CRMEntityResult = MvcApplication.CRMWebService.queryentity(Convert.ToInt32(Session["companyid"].ToString()), "Company");
                CRMBase = CRMEntityResult.records;
                CRMCompany = (company)CRMBase;
                 */
                #endregion

                #region Get Nursing Home Data.
                /*
                if (!String.IsNullOrEmpty(CRMCompany.partofgroup))
                {
                    if (CRMCompany.partofgroup.ToLower() == "y")
                    {
                        objMemberDetails.PartOfGroup = 1;
                    }
                    else
                    {
                        objMemberDetails.PartOfGroup = 0;
                    }
                    if (String.IsNullOrEmpty(objMemberDetails.InvoicingByGroup))
                    {
                        @ViewBag.SingleNursingHome = "Y";
                    }

                    @ViewBag.PartOfGroup = objMemberDetails.PartOfGroup;
                }
                else
                {
                    @ViewBag.PartOfGroup = 0;
                }

                objMemberDetails.GroupName = CRMCompany.name;
                objRegisterMember.CompanyID = CRMCompany.companyid;
                //GT:RK:20161229:Trading Name Field.
                objMemberDetails.TradingName = CRMCompany.tradingname;

                //Extract Company Default Address            
                //extract the address records
                CRMCompanyAddresses = CRMCompany.address;

                CRMBase2 = CRMCompanyAddresses.records;

                //RK:20170208:Validate record if it is exists or not.
                if (CRMBase2 != null)
                    for (int intCount = 0; intCount < CRMBase2.Length; intCount++)
                    {
                        CRMAddress = (address)CRMBase2[intCount];
                        if (CRMAddress.addressid == CRMCompany.primaryaddressid)
                        {
                            objMemberDetails.iDefaultAddressID = CRMAddress.addressid;

                            objMemberDetails.Address1 = CRMAddress.address1;
                            objMemberDetails.Address2 = CRMAddress.address2;
                            objMemberDetails.Address3 = CRMAddress.address3;
                            ViewBag.Country = CRMAddress.country;
                            objMemberDetails.Country = CRMAddress.country;
                            objMemberDetails.County = CRMAddress.state;
                            ViewBag.County = CRMAddress.state;
                            //GT:RK:20161229:City Field.
                            objMemberDetails.Town = CRMAddress.city;
                        }
                    }

                //extract the person records
                CRMCompanyPeople = CRMCompany.people;
                CRMBase2 = CRMCompanyPeople.records;

                //RK:20170208:Validate record if it is exists or not.
                //if (CRMBase2 != null)
                for (int intCount = 0; intCount < CRMBase2.Length; intCount++)
                {
                    CRMPerson = (person)CRMBase2[intCount];
                    if (CRMPerson.email != null)
                    {
                        CRMPeopleEmail = CRMPerson.email;
                        CRMBase3 = CRMPeopleEmail.records;
                    }
                    else
                    {
                        CRMBase3 = null;
                    }

                    if (CRMPerson.phone != null)
                    {
                        CRMPeoplePhone = CRMPerson.phone;
                        CRMBase4 = CRMPeoplePhone.records;
                    }
                    else
                    {
                        CRMBase4 = null;
                    }

                    if (CRMPerson.personid == CRMCompany.primarypersonid)
                    {
                        objMemberDetails.iDefaultPersonID = CRMCompany.primarypersonid;

                        objMemberDetails.Person1FirstName = CRMPerson.firstname;
                        objMemberDetails.Person1LastName = CRMPerson.lastname;
                        objMemberDetails.Person1Title = CRMPerson.title;

                        //RK:20170208:Validate record if it is exists or not.
                        if (CRMBase3 != null)
                            for (int intCount1 = 0; intCount1 < CRMBase3.Length; intCount1++)
                            {
                                CRMEamil = (email)CRMBase3[intCount1];
                                objMemberDetails.Person1EmailAddress = CRMEamil.emailaddress;

                                objMemberDetails.iDefaultEmailID = CRMEamil.emailid;
                            }

                        //RK:20170208:Validate record if it is exists or not.
                        if (CRMBase4 != null)
                            for (int intCount2 = 0; intCount2 < CRMBase4.Length; intCount2++)
                            {
                                CRMPhone = (phone)CRMBase4[intCount2];
                                objMemberDetails.Person1MobileNo = CRMPhone.number;

                                objMemberDetails.iDefaultPhoneID = CRMPhone.phoneid;
                            }
                    }
                    else
                    {

                        if (CRMPerson.role.ToLower() == "director")
                        {
                            #region Director
                            objMemberDetails.DirectorFirstName = CRMPerson.firstname;
                            objMemberDetails.DirectorLastName = CRMPerson.lastname;

                            objMemberDetails.iDirectorID = CRMPerson.personid;

                            //RK:20170208:Validate record if it is exists or not.
                            if (CRMBase3 != null)
                                for (int intCount1 = 0; intCount1 < CRMBase3.Length; intCount1++)
                                {
                                    CRMEamil = (email)CRMBase3[intCount1];
                                    objMemberDetails.DirectorEmailAddress = CRMEamil.emailaddress;

                                    objMemberDetails.iDirectorEmailID = CRMEamil.emailid;
                                }

                            //RK:20170208:Validate record if it is exists or not.
                            if (CRMBase4 != null)
                                for (int intCount2 = 0; intCount2 < CRMBase4.Length; intCount2++)
                                {
                                    CRMPhone = (phone)CRMBase4[intCount2];
                                    objMemberDetails.DirectorPhone = CRMPhone.number;
                                    objMemberDetails.iDirectorPhoneID = CRMPhone.phoneid;
                                }
                            #endregion
                        }
                        else if (CRMPerson.role.ToLower() == "portal administrator" || CRMPerson.role.ToLower() == "administrator")
                        {
                            #region Portal Administrator
                            objMemberDetails.AdminFirstName = CRMPerson.firstname;
                            objMemberDetails.AdminlastName = CRMPerson.lastname;

                            objMemberDetails.iAdminID = CRMPerson.personid;

                            //RK:20170208:Validate record if it is exists or not.
                            if (CRMBase3 != null)
                                for (int intCount1 = 0; intCount1 < CRMBase3.Length; intCount1++)
                                {
                                    CRMEamil = (email)CRMBase3[intCount1];
                                    objMemberDetails.AdminEmailAddress = CRMEamil.emailaddress;
                                    objMemberDetails.iAdminEmailID = CRMEamil.emailid;
                                }

                            //RK:20170208:Validate record if it is exists or not.
                            if (CRMBase4 != null)
                                for (int intCount2 = 0; intCount2 < CRMBase4.Length; intCount2++)
                                {
                                    CRMPhone = (phone)CRMBase4[intCount2];
                                    objMemberDetails.AdminPhone = CRMPhone.number;
                                    objMemberDetails.iAdminPhoneID = CRMPhone.phoneid;
                                }
                            #endregion
                        }
                    }
                }
                 */
                #endregion

                DataSet dsNHI = MvcApplication.Sp_GetNursingHomeSummary(Convert.ToInt32(objRegisterMember.CompanyID));
                int DefaultPersonId = 0, DefaultAddressId = 0;
                int RawCount = 0;
                if (dsNHI.Tables.Count > 0)
                {
                    //Company
                    if (dsNHI.Tables[0].Rows.Count > 0)
                    {
                        #region Company data,Phone No, Email Id and Address
                        int PartOfGroup = 0;

                        if (dsNHI.Tables[0].Rows[0]["Comp_PartOfgroup"].ToString() == "Y")
                            PartOfGroup = 1;

                        objMemberDetails.PartOfGroup = PartOfGroup;
                        @ViewBag.PartOfGroup = PartOfGroup;
                        @ViewBag.IsGroupCompany = dsNHI.Tables[0].Rows[0]["comp_isgroupcompany"].ToString();
                        if (String.IsNullOrEmpty(objMemberDetails.InvoicingByGroup)) //Is Null then set N 
                            @ViewBag.SingleNursingHome = "Y";

                        //Company data
                        objMemberDetails.CompanyID = Convert.ToInt32(dsNHI.Tables[0].Rows[0]["Comp_companyid"].ToString());
                        DefaultPersonId = Convert.ToInt32(dsNHI.Tables[0].Rows[0]["Comp_PrimaryPersonId"].ToString());
                        DefaultAddressId = Convert.ToInt32(dsNHI.Tables[0].Rows[0]["Comp_PrimaryAddressId"].ToString());

                        objMemberDetails.CompanyName = dsNHI.Tables[0].Rows[0]["Comp_nursinghomename"].ToString();
                        objMemberDetails.GroupName = dsNHI.Tables[0].Rows[0]["Comp_name"].ToString();
                        objMemberDetails.TradingName = dsNHI.Tables[0].Rows[0]["comp_tradingName"].ToString();
                        objMemberDetails.Vacanciespresent = dsNHI.Tables[0].Rows[0]["Comp_vacancies"].ToString();
                        //objMemberDetails.NumberOfBeds = Convert.ToInt32(dsNHI.Tables[0].Rows[0]["Comp_registeredbeds"].ToString());
                        objMemberDetails.NursingHomeDesc = dsNHI.Tables[0].Rows[0]["Comp_nursinghomedescription"].ToString();
                        objMemberDetails.HCSCHO = dsNHI.Tables[0].Rows[0]["Comp_hsecho"].ToString();
                        objMemberDetails.NHIRegion = dsNHI.Tables[0].Rows[0]["Comp_nhiregion"].ToString();
                        objMemberDetails.NursingHomeWebSiteAddress = dsNHI.Tables[0].Rows[0]["Comp_website"].ToString();
                        //ViewBag
                        ViewBag.HCSCHOSelected = Convert.ToString(dsNHI.Tables[0].Rows[0]["Comp_hsecho"]);
                        ViewBag.NHIRegionSelected = Convert.ToString(dsNHI.Tables[0].Rows[0]["Comp_nhiregion"]);
                        ViewBag.CompanyStage = Convert.ToString(dsNHI.Tables[0].Rows[0]["Comp_stage"]);
                        //Company Email
                        //objMemberDetails.iNursingHomeEmailID = Convert.ToInt32(dsNHI.Tables[0].Rows[0]["Emai_EmailId"].ToString());
                        //objMemberDetails.NursingHomeEmailAddress = dsNHI.Tables[0].Rows[0]["Emai_EmailAddress"].ToString();
                        ////Company Phone
                        //objMemberDetails.iNursingHomePhoneID = Convert.ToInt32(dsNHI.Tables[0].Rows[0]["Phon_PhoneId"].ToString());
                        //objMemberDetails.NursingHomeTelphoneNo = dsNHI.Tables[0].Rows[0]["Phon_Number"].ToString();                        

                        #endregion
                    }

                    //Person Data(owner and administrator)
                    if (dsNHI.Tables[1].Rows.Count > 0)
                    {
                        #region Person Data(owner and administrator)
                        string persRole = "";

                        for (int i = 0; i < dsNHI.Tables[1].Rows.Count; i++)
                        {
                            int PersId = 0;

                            persRole = dsNHI.Tables[1].Rows[i]["pers_role"].ToString();
                            PersId = Convert.ToInt32(dsNHI.Tables[1].Rows[i]["Pers_PersonId"].ToString());


                            if (persRole != "")
                                if (PersId == DefaultPersonId) //Role: Owner 
                                {
                                    //RawCount++;
                                    objMemberDetails.iDefaultPersonID = PersId;
                                    objMemberDetails.Person1FirstName = dsNHI.Tables[1].Rows[i]["Pers_FirstName"].ToString();
                                    objMemberDetails.Person1LastName = dsNHI.Tables[1].Rows[i]["Pers_LastName"].ToString();
                                    objMemberDetails.Person1Title = dsNHI.Tables[1].Rows[i]["Pers_Title"].ToString();

                                    objMemberDetails.iDefaultPhoneID = Convert.ToInt32(dsNHI.Tables[1].Rows[i]["Phon_PhoneId"].ToString());
                                    objMemberDetails.Person1MobileNo = dsNHI.Tables[1].Rows[i]["Phon_Number"].ToString();
                                    objMemberDetails.iDefaultEmailID = Convert.ToInt32(dsNHI.Tables[1].Rows[i]["Emai_EmailId"].ToString());
                                    objMemberDetails.Person1EmailAddress = dsNHI.Tables[1].Rows[i]["Emai_EmailAddress"].ToString();
                                }
                                else if (persRole.ToLower() == "administrator")
                                {
                                    //RawCount++;
                                    objMemberDetails.iAdminID = PersId;
                                    objMemberDetails.AdminFirstName = dsNHI.Tables[1].Rows[i]["Pers_FirstName"].ToString();
                                    objMemberDetails.AdminlastName = dsNHI.Tables[1].Rows[i]["Pers_LastName"].ToString();

                                    objMemberDetails.iAdminPhoneID = Convert.ToInt32(dsNHI.Tables[1].Rows[i]["Phon_PhoneId"].ToString());
                                    objMemberDetails.AdminPhone = dsNHI.Tables[1].Rows[i]["Phon_Number"].ToString();
                                    objMemberDetails.iAdminEmailID = Convert.ToInt32(dsNHI.Tables[1].Rows[i]["Emai_EmailId"].ToString());
                                    objMemberDetails.AdminEmailAddress = dsNHI.Tables[1].Rows[i]["Emai_EmailAddress"].ToString();
                                }

                            //if (RawCount == 2)
                            //    break;

                            persRole = "";
                        }
                        RawCount = 0;

                        #endregion
                    }

                    //Company and Person Address
                    if (dsNHI.Tables[2].Rows.Count > 0)
                    {
                        #region Address

                        for (int i = 0; i < dsNHI.Tables[2].Rows.Count; i++)
                        {
                            int AddressId = 0;
                            string AdliType = "";
                            AdliType = dsNHI.Tables[2].Rows[i]["AdLi_Type"].ToString();
                            AddressId = Convert.ToInt32(dsNHI.Tables[2].Rows[i]["Addr_AddressId"].ToString());


                            if (AddressId == DefaultAddressId) //AdliType=Registered
                            {
                                RawCount++;
                                //Company Address
                                objMemberDetails.iDefaultAddressID = AddressId;
                                objMemberDetails.Address1 = dsNHI.Tables[2].Rows[i]["Addr_Address1"].ToString();
                                objMemberDetails.Address2 = dsNHI.Tables[2].Rows[i]["Addr_Address2"].ToString();
                                objMemberDetails.Address3 = dsNHI.Tables[2].Rows[i]["Addr_Address3"].ToString();
                                objMemberDetails.Country = dsNHI.Tables[2].Rows[i]["Addr_Country"].ToString();
                                objMemberDetails.County = dsNHI.Tables[2].Rows[i]["Addr_State"].ToString();
                                objMemberDetails.Town = dsNHI.Tables[2].Rows[i]["Addr_City"].ToString();

                                //ViewBag
                                ViewBag.Country = Convert.ToString(dsNHI.Tables[2].Rows[i]["Addr_Country"]);
                                ViewBag.County = Convert.ToString(dsNHI.Tables[2].Rows[i]["Addr_State"]);
                            }
                            if (RawCount == 1)
                                break;
                        }
                        RawCount = 0;
                        #endregion
                    }

                }

                dsNHI.Clear();


                //ToDo
                //return PartialView(objRegisterMember);               


            }
            catch (Exception ex)
            {
                MvcApplication mvc = new MvcApplication();
                mvc.CreateLogFile("Error In HomeSummaryDetails:" + ex.Message + ex.StackTrace);
                DataAccess.Generatelog("Error In HomeSummaryDetails:" + ex.Message + ex.StackTrace);
            }

            return PartialView(objMemberDetails);
        }

        [HttpPost]
        public ActionResult HomeSummaryDetails(int companyid, RegisterMember objRegisterMember)
        {
            try
            {
                //MvcApplication.LogonWebService();
                UpdateCompany(objRegisterMember);

                return PartialView(objRegisterMember);
            }
            catch (Exception)
            {
                throw;
            }
        }

        //2nd View Call
        public ActionResult NursingHomeSummary(RegisterMember objRegisterMember)
        {
            RegisterMember objMemberDetails = new RegisterMember();
            try
            {
                #region Eware Data
                /*
                //MvcApplication.LogonWebService();               

                queryentityresult CRMEntityResult;
                ewarebase CRMBase;
                ewarebase[] CRMBase2 = null;
                ewarebase[] CRMBase3 = null;
                ewarebase[] CRMBase4 = null;
                ewarebase[] CRMBase5 = null;
                ewarebase[] CRMBase6 = null;
                ewarebase[] CRMBase7 = null;
                ewarebaselist CRMCompanyPeople = new ewarebaselist();
                ewarebaselist CRMCompanyEmail = new ewarebaselist();
                ewarebaselist CRMCompanyPhone = new ewarebaselist();

                person CRMPerson;
                ewarebaselist CRMCompanyAddresses = new ewarebaselist();
                address CRMAddress;
                company CRMCompany;
                ewarebaselist CRMPeopleEmail = new ewarebaselist();
                ewarebaselist CRMPeoplePhone = new ewarebaselist();
                ewarebaselist CRMPeopleAddress = new ewarebaselist();
                email CRMEamil;
                phone CRMPhone;
                CRMEntityResult = MvcApplication.CRMWebService.queryentity(int.Parse(Session["companyid"].ToString()), "Company");
                CRMBase = CRMEntityResult.records;
                CRMCompany = (company)CRMBase;
                 */
                #endregion

                #region Group/NH Details.
                /*
                if (!String.IsNullOrEmpty(CRMCompany.partofgroup))
                {
                    if (CRMCompany.partofgroup.ToLower() == "y")
                    {
                        objMemberDetails.PartOfGroup = 1;
                    }
                    else
                    {
                        objMemberDetails.PartOfGroup = 0;
                    }

                    @ViewBag.PartOfGroup = objMemberDetails.PartOfGroup;
                }
                else
                {
                    @ViewBag.PartOfGroup = 0;
                }

                objMemberDetails.CompanyName = CRMCompany.nursinghomename;
                objMemberDetails.GroupName = CRMCompany.name;
                objMemberDetails.Vacanciespresent = CRMCompany.vacancies;
                objMemberDetails.NumberOfBeds = CRMCompany.registeredbeds;
                objMemberDetails.NursingHomeDesc = CRMCompany.nursinghomedescription;
                objMemberDetails.HCSCHO = CRMCompany.hsecho;
                ViewBag.HCSCHOSelected = CRMCompany.hsecho;
                objMemberDetails.NHIRegion = CRMCompany.nhiregion;
                ViewBag.NHIRegionSelected = CRMCompany.nhiregion;
                objMemberDetails.NursingHomeWebSiteAddress = CRMCompany.website;

                //RK:20170119:S:Once Membershp is paid, does not allow user to update No of beds.            
                ViewBag.CompanyStage = CRMCompany.stage;
                //RK:20170119:E:Once Membershp is paid, does not allow user to update No of beds.
                if (CRMCompany.email != null)
                    CRMCompanyEmail = CRMCompany.email;

                if (CRMCompanyEmail.records != null)
                    CRMBase6 = CRMCompanyEmail.records;

                if (CRMBase6 != null)
                {
                    for (int intCount = 0; intCount < CRMBase6.Length; intCount++)
                    {
                        CRMEamil = (email)CRMBase6[intCount];
                        if (CRMEamil != null)
                        {
                            objMemberDetails.NursingHomeEmailAddress = CRMEamil.emailaddress;
                            objMemberDetails.iNursingHomeEmailID = CRMEamil.emailid;
                        }

                    }
                }

                if (CRMCompany.phone != null)
                    CRMCompanyPhone = CRMCompany.phone;

                if (CRMCompanyPhone.records != null)
                    CRMBase7 = CRMCompanyPhone.records;

                if (CRMBase7 != null)
                {
                    for (int intCount = 0; intCount < CRMBase7.Length; intCount++)
                    {
                        CRMPhone = (phone)CRMBase7[intCount];
                        if (CRMPhone != null)
                        {
                            objMemberDetails.NursingHomeTelphoneNo = CRMPhone.number;
                            objMemberDetails.iNursingHomePhoneID = CRMPhone.phoneid;
                        }

                    }
                }
                 */
                #endregion

                #region Company Default Address.

                /*
                //Extract 

                //extract the address records
                if (CRMCompany.address != null)
                    CRMCompanyAddresses = CRMCompany.address;

                if (CRMCompanyAddresses.records != null)
                    CRMBase2 = CRMCompanyAddresses.records;

                if (CRMBase2 != null)
                {
                    for (int intCount = 0; intCount < CRMBase2.Length; intCount++)
                    {
                        CRMAddress = (address)CRMBase2[intCount];
                        if (CRMAddress.addressid == CRMCompany.primaryaddressid)
                        {
                            objMemberDetails.iDefaultAddressID = CRMAddress.addressid;
                            objMemberDetails.Address1 = CRMAddress.address1;
                            objMemberDetails.Address2 = CRMAddress.address2;
                            objMemberDetails.Address3 = CRMAddress.address3;
                            objMemberDetails.Country = CRMAddress.country;
                            ViewBag.Country = CRMAddress.country;
                            objMemberDetails.County = CRMAddress.state;
                            ViewBag.County = CRMAddress.state;
                        }
                        else
                        {
                            DataSet dsAddressType = DataAccess.getDataWithFieldList("Address_link", "adli_addressid= '" + CRMAddress.addressid + "' and adli_type ='NursingHome'", "adli_type", "");
                            if (dsAddressType.Tables.Count > 0)
                            {
                                objMemberDetails.iNursingHomeAddressID = CRMAddress.addressid;
                                objMemberDetails.NursingHomesAddress1 = CRMAddress.address1;
                                objMemberDetails.NursingHomesAddress2 = CRMAddress.address2;
                                objMemberDetails.NursingHomesAddress3 = CRMAddress.address3;
                                objMemberDetails.NursingHomeCounty = CRMAddress.state;
                                //GT:RK:20170113:Nursing Home Town Field.
                                objMemberDetails.NursingHomeTown = CRMAddress.city;

                                ViewBag.NursingHomeCounty = CRMAddress.state;
                            }

                        }
                    }
                }
                 */
                #endregion

                #region Person Records.
                /*
                //extract the person records
                if (CRMCompany.people != null)
                    CRMCompanyPeople = CRMCompany.people;

                if (CRMCompanyPeople.records != null)
                    CRMBase2 = CRMCompanyPeople.records;

                for (int intCount = 0; intCount < CRMBase2.Length; intCount++)
                {
                    CRMPerson = (person)CRMBase2[intCount];

                    if (CRMPerson.email != null)
                    {
                        CRMPeopleEmail = CRMPerson.email;
                        if (CRMPeopleEmail.records != null)
                            CRMBase3 = CRMPeopleEmail.records;
                    }

                    if (CRMPerson.phone != null)
                    {
                        CRMPeoplePhone = CRMPerson.phone;

                        if (CRMPeoplePhone.records != null)
                            CRMBase4 = CRMPeoplePhone.records;
                    }

                    if (CRMPerson.address != null)
                    {
                        CRMPeopleAddress = CRMPerson.address;
                        if (CRMPeopleAddress.records != null)
                            CRMBase5 = CRMPeopleAddress.records;
                    }

                    if (CRMPerson.personid == CRMCompany.primarypersonid)
                    {
                        objMemberDetails.Person1FirstName = CRMPerson.firstname;
                        objMemberDetails.Person1LastName = CRMPerson.lastname;
                        objMemberDetails.Person1Title = CRMPerson.title;
                        objMemberDetails.iDefaultPersonID = CRMPerson.personid;

                        if (CRMBase3 != null)
                        {
                            for (int intCount1 = 0; intCount1 < CRMBase3.Length; intCount1++)
                            {
                                CRMEamil = (email)CRMBase3[intCount1];
                                objMemberDetails.Person1EmailAddress = CRMEamil.emailaddress;
                                objMemberDetails.iDirectorEmailID = CRMEamil.emailid;
                            }
                        }

                        if (CRMBase4 != null)
                        {
                            for (int intCount2 = 0; intCount2 < CRMBase4.Length; intCount2++)
                            {
                                CRMPhone = (phone)CRMBase4[intCount2];
                                objMemberDetails.Person1MobileNo = CRMPhone.number;
                                objMemberDetails.iDefaultPhoneID = CRMPhone.phoneid;
                            }
                        }
                    }
                    else
                    {
                        if (CRMPerson.role.ToLower() == "director of nursing")
                        {
                            objMemberDetails.DirectorFirstName = CRMPerson.firstname;
                            objMemberDetails.DirectorLastName = CRMPerson.lastname;
                            objMemberDetails.iDirectorID = CRMPerson.personid;

                            if (CRMBase3 != null)
                            {
                                for (int intCount1 = 0; intCount1 < CRMBase3.Length; intCount1++)
                                {
                                    CRMEamil = (email)CRMBase3[intCount1];
                                    objMemberDetails.DirectorEmailAddress = CRMEamil.emailaddress;
                                    objMemberDetails.iDirectorEmailID = CRMEamil.emailid;
                                }
                            }

                            if (CRMBase4 != null)
                            {
                                for (int intCount2 = 0; intCount2 < CRMBase4.Length; intCount2++)
                                {
                                    CRMPhone = (phone)CRMBase4[intCount2];
                                    objMemberDetails.DirectorPhone = CRMPhone.number;
                                    objMemberDetails.iDirectorPhoneID = CRMPhone.phoneid;
                                }
                            }
                        }
                        else if (CRMPerson.role.ToLower() == "accounting/invoicing")
                        {
                            objMemberDetails.AccountingFirstName = CRMPerson.firstname;
                            objMemberDetails.AccountingLastName = CRMPerson.lastname;
                            objMemberDetails.iAccountID = CRMPerson.personid;

                            if (CRMBase3 != null)
                            {
                                for (int intCount1 = 0; intCount1 < CRMBase3.Length; intCount1++)
                                {
                                    CRMEamil = (email)CRMBase3[intCount1];
                                    objMemberDetails.AccountingEmailAddress = CRMEamil.emailaddress;
                                    objMemberDetails.iAccountEmailID = CRMEamil.emailid;
                                }
                            }

                            if (CRMBase4 != null)
                            {
                                for (int intCount2 = 0; intCount2 < CRMBase4.Length; intCount2++)
                                {
                                    CRMPhone = (phone)CRMBase4[intCount2];
                                    objMemberDetails.AccountingPhone = CRMPhone.number;
                                    objMemberDetails.iAccountPhoneID = CRMPhone.phoneid;
                                }
                            }


                            if (CRMBase5 != null)
                            {
                                for (int intCount1 = 0; intCount1 < CRMBase5.Length; intCount1++)
                                {
                                    CRMAddress = (address)CRMBase5[intCount1];
                                    objMemberDetails.iAccountAddressID = CRMAddress.addressid;
                                    objMemberDetails.AccountingAddress1 = CRMAddress.address1;
                                    objMemberDetails.AccountingAddress2 = CRMAddress.address2;
                                    objMemberDetails.AccountingAddress3 = CRMAddress.address3;
                                    objMemberDetails.AccountingCounty = CRMAddress.state;
                                    //GT:RK:20170113:Accounting Town Field.
                                    objMemberDetails.AccountingTown = CRMAddress.city;
                                    ViewBag.AccountingCounty = CRMAddress.state;
                                }
                            }
                        }
                        else if (CRMPerson.role.ToLower() == "registered provider")
                        {
                            objMemberDetails.RegisteredProviderFirstName = CRMPerson.firstname;
                            objMemberDetails.RegisteredProviderLastName = CRMPerson.lastname;
                            objMemberDetails.iRegisterProviderID = CRMPerson.personid;

                            if (CRMBase3 != null)
                            {
                                for (int intCount1 = 0; intCount1 < CRMBase3.Length; intCount1++)
                                {
                                    CRMEamil = (email)CRMBase3[intCount1];
                                    objMemberDetails.RegisteredProviderEmailAddress = CRMEamil.emailaddress;
                                    objMemberDetails.iRegisterProviderEmailID = CRMEamil.emailid;
                                }
                            }

                            if (CRMBase4 != null)
                            {
                                for (int intCount2 = 0; intCount2 < CRMBase4.Length; intCount2++)
                                {
                                    CRMPhone = (phone)CRMBase4[intCount2];
                                    objMemberDetails.RegisteredProviderPhone = CRMPhone.number;
                                    objMemberDetails.iRegisterProviderPhoneID = CRMPhone.phoneid;
                                }
                            }
                        }
                    }

                }
                 */
                #endregion

                DataSet dsNHI = MvcApplication.Sp_GetNursingHomeSummary(Convert.ToInt32(objRegisterMember.CompanyID));
                int DefaultPersonId = 0, DefaultAddressId = 0;
                int RawCount = 0;
                string AllowPayment = "";

                if (dsNHI.Tables.Count > 0)
                {
                    //Company
                    if (dsNHI.Tables[0].Rows.Count > 0)
                    {
                        #region Company data,Phone No, Email Id and Address
                        int PartOfGroup = 0;

                        if (dsNHI.Tables[0].Rows[0]["Comp_PartOfgroup"].ToString() == "Y")
                            PartOfGroup = 1;

                        objMemberDetails.PartOfGroup = PartOfGroup;
                        @ViewBag.PartOfGroup = PartOfGroup;

                        //To verify company type. 
                        if (!string.IsNullOrEmpty(dsNHI.Tables[0].Rows[0]["comp_allowPayment"].ToString()))
                            AllowPayment = dsNHI.Tables[0].Rows[0]["comp_allowPayment"].ToString();

                        @ViewBag.AllowPayment = AllowPayment;

                        //Company data
                        objMemberDetails.CompanyID = Convert.ToInt32(dsNHI.Tables[0].Rows[0]["Comp_companyid"].ToString());
                        DefaultPersonId = Convert.ToInt32(dsNHI.Tables[0].Rows[0]["Comp_PrimaryPersonId"].ToString());
                        DefaultAddressId = Convert.ToInt32(dsNHI.Tables[0].Rows[0]["Comp_PrimaryAddressId"].ToString());

                        objMemberDetails.CompanyName = dsNHI.Tables[0].Rows[0]["Comp_nursinghomename"].ToString();
                        //objMemberDetails.GroupName = dsNHI.Tables[0].Rows[0]["Comp_name"].ToString();
                        //objMemberDetails.TradingName = dsNHI.Tables[0].Rows[0]["comp_tradingName"].ToString();
                        //objMemberDetails.Vacanciespresent = dsNHI.Tables[0].Rows[0]["Comp_vacancies"].ToString();
                        objMemberDetails.NumberOfBeds = Convert.ToInt32(dsNHI.Tables[0].Rows[0]["Comp_registeredbeds"].ToString());
                        objMemberDetails.NursingHomeDesc = dsNHI.Tables[0].Rows[0]["Comp_nursinghomedescription"].ToString();
                        //objMemberDetails.HCSCHO = dsNHI.Tables[0].Rows[0]["Comp_hsecho"].ToString();
                        //objMemberDetails.NHIRegion = dsNHI.Tables[0].Rows[0]["Comp_nhiregion"].ToString();

                        //VS
                        objMemberDetails.GNVBReg = dsNHI.Tables[0].Rows[0]["comp_gnvbreg"].ToString();
                        //VS
                        if (objMemberDetails.NursingHomeWebSiteAddress == null)
                            objMemberDetails.NursingHomeWebSiteAddress = dsNHI.Tables[0].Rows[0]["Comp_website"].ToString();
                        ////ViewBag
                        ViewBag.HCSCHOSelected = Convert.ToString(dsNHI.Tables[0].Rows[0]["Comp_hsecho"]);
                        ViewBag.NHIRegionSelected = Convert.ToString(dsNHI.Tables[0].Rows[0]["Comp_nhiregion"]);
                        ViewBag.CompanyStage = Convert.ToString(dsNHI.Tables[0].Rows[0]["Comp_stage"]);
                        //Company Email
                        objMemberDetails.iNursingHomeEmailID = Convert.ToInt32(dsNHI.Tables[0].Rows[0]["Emai_EmailId"].ToString());
                        objMemberDetails.NursingHomeEmailAddress = dsNHI.Tables[0].Rows[0]["Emai_EmailAddress"].ToString();
                        //Company Phone
                        objMemberDetails.iNursingHomePhoneID = Convert.ToInt32(dsNHI.Tables[0].Rows[0]["Phon_PhoneId"].ToString());
                        objMemberDetails.NursingHomeTelphoneNo = dsNHI.Tables[0].Rows[0]["Phon_Number"].ToString();

                        #endregion
                    }

                    //Person Data(owner and administrator)
                    if (dsNHI.Tables[1].Rows.Count > 0)
                    {
                        #region Person Data(owner and administrator)
                        string persRole = "";

                        for (int i = 0; i < dsNHI.Tables[1].Rows.Count; i++)
                        {
                            int PersId = 0;

                            persRole = dsNHI.Tables[1].Rows[i]["pers_role"].ToString();
                            PersId = Convert.ToInt32(dsNHI.Tables[1].Rows[i]["Pers_PersonId"].ToString());


                            if (persRole != "")
                                //if (PersId == DefaultPersonId) //Role: Owner 
                                //{
                                //    objMemberDetails.iDefaultPersonID = PersId;
                                //    objMemberDetails.Person1FirstName = dsNHI.Tables[1].Rows[i]["Pers_FirstName"].ToString();
                                //    objMemberDetails.Person1LastName = dsNHI.Tables[1].Rows[i]["Pers_LastName"].ToString();
                                //    objMemberDetails.Person1Title = dsNHI.Tables[1].Rows[i]["Pers_Title"].ToString();

                                //    objMemberDetails.iDefaultPhoneID = Convert.ToInt32(dsNHI.Tables[1].Rows[i]["Phon_PhoneId"].ToString());
                                //    objMemberDetails.Person1MobileNo = dsNHI.Tables[1].Rows[i]["Phon_Number"].ToString();
                                //    objMemberDetails.iDirectorEmailID = Convert.ToInt32(dsNHI.Tables[1].Rows[i]["Emai_EmailId"].ToString());
                                //    objMemberDetails.Person1EmailAddress = dsNHI.Tables[1].Rows[i]["Emai_EmailAddress"].ToString();
                                //}
                                //else if (persRole.ToLower() == "administrator")
                                //{
                                //    objMemberDetails.iAdminID = PersId;
                                //    objMemberDetails.AdminFirstName = dsNHI.Tables[1].Rows[i]["Pers_FirstName"].ToString();
                                //    objMemberDetails.AdminlastName = dsNHI.Tables[1].Rows[i]["Pers_LastName"].ToString();

                                //    objMemberDetails.iAdminPhoneID = Convert.ToInt32(dsNHI.Tables[1].Rows[i]["Phon_PhoneId"].ToString());
                                //    objMemberDetails.AdminPhone = dsNHI.Tables[1].Rows[i]["Phon_Number"].ToString();
                                //    objMemberDetails.iAdminEmailID = Convert.ToInt32(dsNHI.Tables[1].Rows[i]["Emai_EmailId"].ToString());
                                //    objMemberDetails.AdminEmailAddress = dsNHI.Tables[1].Rows[i]["Emai_EmailAddress"].ToString();
                                //}
                                //   else 
                                if (persRole.ToLower() == "provider") //Register
                                {
                                    //RK:12M2018:
                                    //RawCount++;
                                    objMemberDetails.iRegisterProviderID = PersId;
                                    objMemberDetails.RegisteredProviderFirstName = dsNHI.Tables[1].Rows[i]["Pers_FirstName"].ToString();
                                    objMemberDetails.RegisteredProviderLastName = dsNHI.Tables[1].Rows[i]["Pers_LastName"].ToString();

                                    objMemberDetails.iRegisterProviderPhoneID = Convert.ToInt32(dsNHI.Tables[1].Rows[i]["Phon_PhoneId"].ToString());
                                    objMemberDetails.RegisteredProviderPhone = dsNHI.Tables[1].Rows[i]["Phon_Number"].ToString();
                                    objMemberDetails.iRegisterProviderEmailID = Convert.ToInt32(dsNHI.Tables[1].Rows[i]["Emai_EmailId"].ToString());
                                    objMemberDetails.RegisteredProviderEmailAddress = dsNHI.Tables[1].Rows[i]["Emai_EmailAddress"].ToString();
                                }
                                else if (persRole.ToLower() == "director")
                                {
                                    //RK:12M2018:
                                    //RawCount++;
                                    objMemberDetails.iDirectorID = PersId;
                                    objMemberDetails.DirectorFirstName = dsNHI.Tables[1].Rows[i]["Pers_FirstName"].ToString();
                                    objMemberDetails.DirectorLastName = dsNHI.Tables[1].Rows[i]["Pers_LastName"].ToString();

                                    objMemberDetails.iDirectorPhoneID = Convert.ToInt32(dsNHI.Tables[1].Rows[i]["Phon_PhoneId"].ToString());
                                    objMemberDetails.DirectorPhone = dsNHI.Tables[1].Rows[i]["Phon_Number"].ToString();
                                    objMemberDetails.iDirectorEmailID = Convert.ToInt32(dsNHI.Tables[1].Rows[i]["Emai_EmailId"].ToString());
                                    objMemberDetails.DirectorEmailAddress = dsNHI.Tables[1].Rows[i]["Emai_EmailAddress"].ToString();
                                }
                                else if (persRole.ToLower() == "accounting")
                                {
                                    RawCount++;
                                    objMemberDetails.iAccountID = PersId;
                                    objMemberDetails.AccountingFirstName = dsNHI.Tables[1].Rows[i]["Pers_FirstName"].ToString();
                                    objMemberDetails.AccountingLastName = dsNHI.Tables[1].Rows[i]["Pers_LastName"].ToString();

                                    objMemberDetails.iAccountPhoneID = Convert.ToInt32(dsNHI.Tables[1].Rows[i]["Phon_PhoneId"].ToString());
                                    objMemberDetails.AccountingPhone = dsNHI.Tables[1].Rows[i]["Phon_Number"].ToString();
                                    objMemberDetails.iAccountEmailID = Convert.ToInt32(dsNHI.Tables[1].Rows[i]["Emai_EmailId"].ToString());
                                    objMemberDetails.AccountingEmailAddress = dsNHI.Tables[1].Rows[i]["Emai_EmailAddress"].ToString();
                                }

                            //RK:12M2018:
                            //if (RawCount == 3)
                            //   break;

                            persRole = "";
                        }
                        RawCount = 0;

                        #endregion
                    }

                    //Company and Person Address
                    if (dsNHI.Tables[2].Rows.Count > 0)
                    {
                        #region Address

                        for (int i = 0; i < dsNHI.Tables[2].Rows.Count; i++)
                        {
                            int AddressId = 0;
                            string AdliType = "";
                            AdliType = dsNHI.Tables[2].Rows[i]["AdLi_Type"].ToString();
                            AddressId = Convert.ToInt32(dsNHI.Tables[2].Rows[i]["Addr_AddressId"].ToString());

                            if (AddressId == DefaultAddressId) //AdliType=Registered
                            {
                                //Company Address
                                objMemberDetails.iDefaultAddressID = AddressId;
                                objMemberDetails.Address1 = dsNHI.Tables[2].Rows[i]["Addr_Address1"].ToString();
                                objMemberDetails.Address2 = dsNHI.Tables[2].Rows[i]["Addr_Address2"].ToString();
                                objMemberDetails.Address3 = dsNHI.Tables[2].Rows[i]["Addr_Address3"].ToString();
                                objMemberDetails.Country = dsNHI.Tables[2].Rows[i]["Addr_Country"].ToString();
                                objMemberDetails.County = dsNHI.Tables[2].Rows[i]["Addr_State"].ToString();
                                objMemberDetails.Town = dsNHI.Tables[2].Rows[i]["Addr_City"].ToString();

                                //ViewBag
                                ViewBag.Country = Convert.ToString(dsNHI.Tables[2].Rows[i]["Addr_Country"]);
                                ViewBag.County = Convert.ToString(dsNHI.Tables[2].Rows[i]["Addr_State"]);
                            }

                            if (AdliType.ToLower() == "nursinghome") //NHI
                            {
                                RawCount++;
                                //Company Address
                                objMemberDetails.iNursingHomeAddressID = AddressId;
                                objMemberDetails.NursingHomesAddress1 = dsNHI.Tables[2].Rows[i]["Addr_Address1"].ToString();
                                objMemberDetails.NursingHomesAddress2 = dsNHI.Tables[2].Rows[i]["Addr_Address2"].ToString();
                                objMemberDetails.NursingHomesAddress3 = dsNHI.Tables[2].Rows[i]["Addr_Address3"].ToString();
                                objMemberDetails.NursingHomeCounty = dsNHI.Tables[2].Rows[i]["Addr_State"].ToString();
                                objMemberDetails.NursingHomeTown = dsNHI.Tables[2].Rows[i]["Addr_City"].ToString();
                                ViewBag.NursingHomeCounty = Convert.ToString(dsNHI.Tables[2].Rows[i]["Addr_State"]);
                            }
                            else if (AdliType.ToLower() == "salesledger") //Account
                            {
                                RawCount++;
                                //Company Address
                                objMemberDetails.iAccountAddressID = AddressId;
                                objMemberDetails.AccountingAddress1 = dsNHI.Tables[2].Rows[i]["Addr_Address1"].ToString();
                                objMemberDetails.AccountingAddress2 = dsNHI.Tables[2].Rows[i]["Addr_Address2"].ToString();
                                objMemberDetails.AccountingAddress3 = dsNHI.Tables[2].Rows[i]["Addr_Address3"].ToString();
                                objMemberDetails.AccountingCounty = dsNHI.Tables[2].Rows[i]["Addr_State"].ToString();
                                objMemberDetails.AccountingTown = dsNHI.Tables[2].Rows[i]["Addr_City"].ToString();
                                ViewBag.AccountingCounty = Convert.ToString(dsNHI.Tables[2].Rows[i]["Addr_State"]);
                            }

                            if (RawCount == 2)
                                break;

                        }
                        RawCount = 0;
                        #endregion
                    }

                }

                dsNHI.Clear();


            }
            catch (Exception ex)
            {
                MvcApplication mvc = new MvcApplication();
                mvc.CreateLogFile("Error In NursingHomeSummary:" + ex.Message + ex.StackTrace);
            }
            //RK:12MARCH18-
            return PartialView(objMemberDetails);
        }

        public void UpdateCompany(RegisterMember objRegMember)
        {
            /* Skip Code : 18 Jan 2018 */

            #region Eware data

            int? iCompanyID = objRegMember.CompanyID;
            int? iDefaultAddressID = objRegMember.iDefaultAddressID;
            int? iDefaultPerson = objRegMember.iDefaultPersonID;

            /* 
            //MvcApplication.LogonWebService();
            ewarebase[] CRMBase = new ewarebase[1];
            updateresult CRMUpdateResult;
            company UpdateCompany = new company(); 
             */
            #endregion

            #region Update Company Fields
            /*
            CRMBase = new ewarebase[1];
            UpdateCompany.companyid = iCompanyID.GetValueOrDefault();
            UpdateCompany.companyidSpecified = true;
            UpdateCompany.name = objRegMember.GroupName;
            UpdateCompany.nursinghomename = objRegMember.CompanyName;
            //RK:20170119:ToDo-Update Company Name. 
            //UpdateCompany.name = objRegMember.CompanyName;

            //RK:20170117:S:Nursing Home.
            //if (objRegMember.GroupName != null)
            //{
            //    Session["GroupName"] = objRegMember.GroupName.ToString();
            //}

            //if (objRegMember.CompanyName != null)
            //{
            //    //  Session["NursingHomeName"] = objRegMember.CompanyName.ToString();
            //}

            // Set Session for NH only //
            if (objRegMember.CompanyName != null && objRegMember.GroupName != null)
                Session["NursingHomeName"] = Convert.ToString(objRegMember.CompanyName);

            // Set Session for Group //
            if (objRegMember.CompanyName == null && objRegMember.GroupName != null)
                Session["GroupName"] = Convert.ToString(objRegMember.GroupName);

            //RK:20170117:E:Nursing Home.
            UpdateCompany.nursinghomedescription = objRegMember.NursingHomeDesc;
            UpdateCompany.vacancies = objRegMember.Vacanciespresent;
            UpdateCompany.website = objRegMember.NursingHomeWebSiteAddress;
            UpdateCompany.hsecho = objRegMember.HCSCHO;
            UpdateCompany.nhiregion = objRegMember.NHIRegion;
            UpdateCompany.registeredbeds = objRegMember.NumberOfBeds;
            UpdateCompany.registeredbedsSpecified = true;
            //GT:RK:20161229:Trading Name Field.
            UpdateCompany.tradingname = objRegMember.TradingName;           
            */
            #endregion

            #region update Address Fields
            /*
            //1. Registered
            UpdateCompany.address = new ewarebaselist();
            UpdateCompany.address.records = new ewarebase[2];
            UpdateCompany.address.entityname = "address";

            if (iDefaultAddressID.HasValue)
            {
                address newAddress = new address();
                newAddress.addressid = iDefaultAddressID.GetValueOrDefault();
                newAddress.addressidSpecified = true;

                newAddress.address1 = objRegMember.Address1;
                newAddress.address2 = objRegMember.Address2;
                newAddress.address3 = objRegMember.Address3;
                ViewBag.Country = objRegMember.Country;
                newAddress.country = objRegMember.Country;
                newAddress.state = objRegMember.County;
                //GT:RK:20170113:Town Field.
                newAddress.city = objRegMember.Town;

                UpdateCompany.address.records[0] = newAddress;
            }
            else
            {
                //RK:26Sept2017:New Entry
                //Create new Address (Registered)
                if (objRegMember.Address1 != null)
                {
                    //int pers = MvcApplication.CreatePersonData(Convert.ToInt32(objRegMember.CompanyID), 0, "", "", "", "", "", "Registered",
                    //   objRegMember.Address1, objRegMember.Address2, objRegMember.Address3, objRegMember.Town, objRegMember.County, objRegMember.Country);

                    //RK:26Sept2017:New Entry
                    //Create new Email Address for person

                    int compid = MvcApplication.CreateCompanyData(Convert.ToInt32(objRegMember.CompanyID), "", "",
                        "Registered", objRegMember.Address1, objRegMember.Address2, objRegMember.Address3, objRegMember.Town, objRegMember.County, objRegMember.Country);

                }
            }


            //2. NursingHome Adddress
            if (objRegMember.iNursingHomeAddressID.HasValue)
            {
                address newAddress = new address();
                newAddress.addressid = objRegMember.iNursingHomeAddressID.GetValueOrDefault();
                newAddress.addressidSpecified = true;

                newAddress.address1 = objRegMember.NursingHomesAddress1;
                newAddress.address2 = objRegMember.NursingHomesAddress2;
                newAddress.address3 = objRegMember.NursingHomesAddress3;
                newAddress.state = objRegMember.NursingHomeCounty;
                //GT:RK:20170113:Nursing Home Town Field.
                newAddress.city = objRegMember.NursingHomeTown;

                UpdateCompany.address.records[1] = newAddress;
            }
            else
            {
                //RK:26Sept2017:New Entry
                //Create new Address (NursingHome)

                //int pers = MvcApplication.CreatePersonData(Convert.ToInt32(objRegMember.CompanyID), 0, "", "", "", "", "", "NursingHome",
                //    objRegMember.NursingHomesAddress1, objRegMember.NursingHomesAddress2, objRegMember.NursingHomesAddress3, objRegMember.NursingHomeTown,
                //    objRegMember.NursingHomeCounty, "");

                if (objRegMember.NursingHomesAddress1 != null)
                {
                    int compid = MvcApplication.CreateCompanyData(Convert.ToInt32(objRegMember.CompanyID), "", "", "NursingHome",
                       objRegMember.NursingHomesAddress1, objRegMember.NursingHomesAddress2, objRegMember.NursingHomesAddress3, objRegMember.NursingHomeTown,
                       objRegMember.NursingHomeCounty, "");
                }

            }

            */
            #endregion

            //1. Owner
            #region Update Default Person(Owner)
            /*
            UpdateCompany.people = new ewarebaselist();
            UpdateCompany.people.records = new ewarebase[1];
            UpdateCompany.people.entityname = "person";

            if (iDefaultPerson.HasValue)
            {
                person DefaultPerson = new person();
                DefaultPerson.personid = iDefaultPerson.GetValueOrDefault();
                DefaultPerson.personidSpecified = true;

                DefaultPerson.firstname = objRegMember.Person1FirstName;
                DefaultPerson.lastname = objRegMember.Person1LastName;
                DefaultPerson.title = objRegMember.Person1Title;

                DefaultPerson.email = new ewarebaselist();
                DefaultPerson.email.records = new ewarebase[1];
                DefaultPerson.email.entityname = "email";

                if (objRegMember.iDefaultEmailID.HasValue)
                {
                    email PersonEmail = new email();
                    PersonEmail.emailid = objRegMember.iDefaultEmailID.GetValueOrDefault();
                    PersonEmail.emailidSpecified = true;
                    PersonEmail.emailaddress = objRegMember.Person1EmailAddress;
                    DefaultPerson.email.records[0] = PersonEmail;
                }
                else
                {
                    //RK:26Sept2017:New Entry
                    //Create new Phone (Default)
                    if (objRegMember.Person1EmailAddress != null)
                    {
                        int pid = iDefaultPerson.GetValueOrDefault();
                        int pers = MvcApplication.CreatePersonData(Convert.ToInt32(objRegMember.CompanyID), pid, "", "", "", objRegMember.Person1EmailAddress, "", "",
                            "", "", "", "", "", "");
                    }
                }

                DefaultPerson.phone = new ewarebaselist();
                DefaultPerson.phone.records = new ewarebase[1];
                DefaultPerson.phone.entityname = "phone";

                if (objRegMember.iDefaultPhoneID.HasValue)
                {
                    phone PersonPhone = new phone();
                    PersonPhone.phoneid = objRegMember.iDefaultPhoneID.GetValueOrDefault();
                    PersonPhone.phoneidSpecified = true;
                    PersonPhone.number = objRegMember.Person1MobileNo;
                    DefaultPerson.phone.records[0] = PersonPhone;
                }
                else
                {
                    //RK:26Sept2017:New Entry
                    //Create new Phone (Default)
                    if (objRegMember.Person1MobileNo != null)
                    {
                        int pid = iDefaultPerson.GetValueOrDefault();
                        int pers = MvcApplication.CreatePersonData(Convert.ToInt32(objRegMember.CompanyID), pid, "", "", "", "", objRegMember.Person1MobileNo, "",
                            "", "", "", "", "", "");
                    }
                }


                UpdateCompany.people.records[0] = DefaultPerson;
            }
            else
            {
                //RK:26Sept2017:New Entry
                //Create new person
                if (objRegMember.Person1FirstName != null)
                {
                    int pers = MvcApplication.CreatePersonData(Convert.ToInt32(objRegMember.CompanyID), 0, objRegMember.Person1FirstName, objRegMember.Person1LastName, "Owner",
                        objRegMember.Person1EmailAddress, objRegMember.Person1MobileNo, "", "", "", "", "", "", "");
                }
            }
            */

            #endregion

            #region Update Phone and Email
            /*
            UpdateCompany.email = new ewarebaselist();
            UpdateCompany.email.records = new ewarebase[1];
            UpdateCompany.email.entityname = "email";

            if (objRegMember.iNursingHomeEmailID.HasValue)
            {
                email NursingHomeEmail = new email();
                NursingHomeEmail.emailid = objRegMember.iNursingHomeEmailID.GetValueOrDefault();
                NursingHomeEmail.emailidSpecified = true;
                NursingHomeEmail.emailaddress = objRegMember.NursingHomeEmailAddress;
                UpdateCompany.email.records[0] = NursingHomeEmail;
            }
            else
            {
                //RK:26Sept2017:New Entry
                //Create new Email Address for company
                if (objRegMember.NursingHomeEmailAddress != null)
                {
                    int compid = MvcApplication.CreateCompanyData(Convert.ToInt32(objRegMember.CompanyID), objRegMember.NursingHomeEmailAddress, "", "", "", "", "", "", "", "");
                }
            }

            UpdateCompany.phone = new ewarebaselist();
            UpdateCompany.phone.records = new ewarebase[1];
            UpdateCompany.phone.entityname = "phone";

            if (objRegMember.iNursingHomePhoneID.HasValue)
            {
                phone NursingHomePhone = new phone();
                NursingHomePhone.phoneid = objRegMember.iNursingHomePhoneID.GetValueOrDefault();
                NursingHomePhone.phoneidSpecified = true;
                NursingHomePhone.number = objRegMember.NursingHomeTelphoneNo;
                UpdateCompany.phone.records[0] = NursingHomePhone;
            }
            else
            {
                //RK:26Sept2017:New Entry
                //Create new Email Address for person
                if (objRegMember.NursingHomeTelphoneNo != null)
                {
                    int compid = MvcApplication.CreateCompanyData(Convert.ToInt32(objRegMember.CompanyID), "", objRegMember.NursingHomeTelphoneNo, "", "", "", "", "", "", "");
                }
            }

            #endregion

            CRMBase[0] = UpdateCompany;
            CRMUpdateResult = MvcApplication.CRMWebService.update("company", CRMBase);


            #region Update Admin Person(Administrator)
             
            UpdateCompany.people = new ewarebaselist();
            UpdateCompany.people.records = new ewarebase[1];
            UpdateCompany.people.entityname = "person";

            if (objRegMember.iAdminID.HasValue)
            {
                person DefaultPerson = new person();
                DefaultPerson.personid = objRegMember.iAdminID.GetValueOrDefault();
                DefaultPerson.personidSpecified = true;

                DefaultPerson.firstname = objRegMember.AdminFirstName;
                DefaultPerson.lastname = objRegMember.AdminlastName;

                DefaultPerson.email = new ewarebaselist();
                DefaultPerson.email.records = new ewarebase[1];
                DefaultPerson.email.entityname = "email";

                if (objRegMember.iAdminEmailID.HasValue)
                {
                    email PersonEmail = new email();
                    PersonEmail.emailid = objRegMember.iAdminEmailID.GetValueOrDefault();
                    PersonEmail.emailidSpecified = true;
                    PersonEmail.emailaddress = objRegMember.AdminEmailAddress;
                    DefaultPerson.email.records[0] = PersonEmail;
                }
                else
                {
                    //RK:26Sept2017:New Entry
                    //Create new Phone (Default)
                    if (objRegMember.AdminEmailAddress != null)
                    {
                        int pid = objRegMember.iAdminID.GetValueOrDefault();
                        int pers = MvcApplication.CreatePersonData(Convert.ToInt32(objRegMember.CompanyID), pid, "", "", "", objRegMember.AdminEmailAddress, "", "",
                            "", "", "", "", "", "");
                    }
                }

                DefaultPerson.phone = new ewarebaselist();
                DefaultPerson.phone.records = new ewarebase[1];
                DefaultPerson.phone.entityname = "phone";

                if (objRegMember.iAdminPhoneID.HasValue)
                {
                    phone PersonPhone = new phone();
                    PersonPhone.phoneid = objRegMember.iAdminPhoneID.GetValueOrDefault();
                    PersonPhone.phoneidSpecified = true;
                    PersonPhone.number = objRegMember.AdminPhone;
                    DefaultPerson.phone.records[0] = PersonPhone;
                }
                else
                {
                    //RK:26Sept2017:New Entry
                    //Create new Phone (Default)
                    if (objRegMember.AdminPhone != null)
                    {
                        int pid = objRegMember.iAdminID.GetValueOrDefault();
                        int pers = MvcApplication.CreatePersonData(Convert.ToInt32(objRegMember.CompanyID), pid, "", "", "", "", objRegMember.AdminPhone, "",
                            "", "", "", "", "", "");
                    }
                }

                CRMBase[0] = DefaultPerson;
                CRMUpdateResult = MvcApplication.CRMWebService.update("person", CRMBase);

            }
            else
            {
                //RK:26Sept2017:New Entry
                if (objRegMember.AdminFirstName != null)
                {
                    int pers = MvcApplication.CreatePersonData(Convert.ToInt32(objRegMember.CompanyID), 0, objRegMember.AdminFirstName, objRegMember.AdminlastName, "Administrator",
                        objRegMember.AdminEmailAddress, objRegMember.AdminPhone, "", "", "", "", "", "", "");

                    //RK:2017Dec21: Set Person Policy
                    int iSetPolicy = MvcApplication.SetDefaultPersonPolicy(Convert.ToInt32(objRegMember.CompanyID));
                }
            }
            */
            #endregion

            #region Update Reg Person(Provider)
            /*
            UpdateCompany.people = new ewarebaselist();
            UpdateCompany.people.records = new ewarebase[1];
            UpdateCompany.people.entityname = "person";

            if (objRegMember.iRegisterProviderID.HasValue)
            {
                person DefaultPerson = new person();
                DefaultPerson.personid = objRegMember.iRegisterProviderID.GetValueOrDefault();
                DefaultPerson.personidSpecified = true;

                DefaultPerson.firstname = objRegMember.RegisteredProviderFirstName;
                DefaultPerson.lastname = objRegMember.RegisteredProviderLastName;

                DefaultPerson.email = new ewarebaselist();
                DefaultPerson.email.records = new ewarebase[1];
                DefaultPerson.email.entityname = "email";

                if (objRegMember.iRegisterProviderEmailID.HasValue)
                {
                    email PersonEmail = new email();
                    PersonEmail.emailid = objRegMember.iRegisterProviderEmailID.GetValueOrDefault();
                    PersonEmail.emailidSpecified = true;
                    PersonEmail.emailaddress = objRegMember.RegisteredProviderEmailAddress;
                    DefaultPerson.email.records[0] = PersonEmail;
                }
                else
                {
                    if (objRegMember.RegisteredProviderEmailAddress != null)
                    {
                        int pid = objRegMember.iRegisterProviderID.GetValueOrDefault();
                        int pers = MvcApplication.CreatePersonData(Convert.ToInt32(objRegMember.CompanyID), pid, "", "", "", objRegMember.RegisteredProviderEmailAddress, "", "",
                            "", "", "", "", "", "");
                    }
                }

                DefaultPerson.phone = new ewarebaselist();
                DefaultPerson.phone.records = new ewarebase[1];
                DefaultPerson.phone.entityname = "phone";

                if (objRegMember.iRegisterProviderPhoneID.HasValue)
                {
                    phone PersonPhone = new phone();
                    PersonPhone.phoneid = objRegMember.iRegisterProviderPhoneID.GetValueOrDefault();
                    PersonPhone.phoneidSpecified = true;
                    PersonPhone.number = objRegMember.RegisteredProviderPhone;
                    DefaultPerson.phone.records[0] = PersonPhone;
                }
                else
                {
                    if (objRegMember.RegisteredProviderPhone != null)
                    {
                        int pid = objRegMember.iRegisterProviderID.GetValueOrDefault();
                        int pers = MvcApplication.CreatePersonData(Convert.ToInt32(objRegMember.CompanyID), pid, "", "", "", "", objRegMember.RegisteredProviderPhone, "",
                            "", "", "", "", "", "");
                    }
                }

                CRMBase[0] = DefaultPerson;
                CRMUpdateResult = MvcApplication.CRMWebService.update("person", CRMBase);
            }
            else
            {
                //RK:26Sept2017:New Entry
                if (objRegMember.RegisteredProviderFirstName != null)
                {
                    int pers = MvcApplication.CreatePersonData(Convert.ToInt32(objRegMember.CompanyID), 0, objRegMember.RegisteredProviderFirstName, objRegMember.RegisteredProviderLastName, "Provider",
                       objRegMember.RegisteredProviderEmailAddress, objRegMember.RegisteredProviderPhone, "", "", "", "", "", "", "");
                }
            }

            */
            #endregion

            #region Update Director Person(Director)
            /*
            UpdateCompany.people = new ewarebaselist();
            UpdateCompany.people.records = new ewarebase[1];
            UpdateCompany.people.entityname = "person";

            if (objRegMember.iDirectorID.HasValue)
            {
                person DefaultPerson = new person();
                DefaultPerson.personid = objRegMember.iDirectorID.GetValueOrDefault();
                DefaultPerson.personidSpecified = true;

                DefaultPerson.firstname = objRegMember.DirectorFirstName;
                DefaultPerson.lastname = objRegMember.DirectorLastName;

                DefaultPerson.email = new ewarebaselist();
                DefaultPerson.email.records = new ewarebase[1];
                DefaultPerson.email.entityname = "email";

                if (objRegMember.iDirectorID.HasValue)
                {
                    email PersonEmail = new email();
                    PersonEmail.emailid = objRegMember.iDirectorEmailID.GetValueOrDefault();
                    PersonEmail.emailidSpecified = true;
                    PersonEmail.emailaddress = objRegMember.DirectorEmailAddress;
                    DefaultPerson.email.records[0] = PersonEmail;
                }
                else
                {
                    if (objRegMember.DirectorEmailAddress != null)
                    {
                        int pid = objRegMember.iDirectorID.GetValueOrDefault();
                        int pers = MvcApplication.CreatePersonData(Convert.ToInt32(objRegMember.CompanyID), pid, "", "", "", objRegMember.DirectorEmailAddress, "", "",
                            "", "", "", "", "", "");
                    }
                }

                DefaultPerson.phone = new ewarebaselist();
                DefaultPerson.phone.records = new ewarebase[1];
                DefaultPerson.phone.entityname = "phone";

                if (objRegMember.iDirectorPhoneID.HasValue)
                {
                    phone PersonPhone = new phone();
                    PersonPhone.phoneid = objRegMember.iDirectorPhoneID.GetValueOrDefault();
                    PersonPhone.phoneidSpecified = true;
                    PersonPhone.number = objRegMember.DirectorPhone;
                    DefaultPerson.phone.records[0] = PersonPhone;
                }
                else
                {
                    if (objRegMember.DirectorPhone != null)
                    {
                        int pid = objRegMember.iDirectorID.GetValueOrDefault();
                        int pers = MvcApplication.CreatePersonData(Convert.ToInt32(objRegMember.CompanyID), pid, "", "", "", "", objRegMember.DirectorPhone, "",
                            "", "", "", "", "", "");
                    }
                }
                CRMBase[0] = DefaultPerson;
                CRMUpdateResult = MvcApplication.CRMWebService.update("person", CRMBase);
            }
            else
            {
                //RK:26Sept2017:New Entry
                if (objRegMember.DirectorFirstName != null)
                {
                    int pers = MvcApplication.CreatePersonData(Convert.ToInt32(objRegMember.CompanyID), 0, objRegMember.DirectorFirstName, objRegMember.DirectorLastName, "Director",
                       objRegMember.DirectorEmailAddress, objRegMember.DirectorPhone, "", "", "", "", "", "", "");
                }
            }
            */
            #endregion

            #region Update Accounts Person(Accounting)
            /*
            UpdateCompany.people = new ewarebaselist();
            UpdateCompany.people.records = new ewarebase[1];
            UpdateCompany.people.entityname = "person";

            if (objRegMember.iAccountID.HasValue)
            {
                person DefaultPerson = new person();
                DefaultPerson.personid = objRegMember.iAccountID.GetValueOrDefault();
                DefaultPerson.personidSpecified = true;

                DefaultPerson.firstname = objRegMember.AccountingFirstName;
                DefaultPerson.lastname = objRegMember.AccountingLastName;

                DefaultPerson.address = new ewarebaselist();
                DefaultPerson.address.records = new ewarebase[1];
                DefaultPerson.address.entityname = "address";

                if (objRegMember.iAccountAddressID.HasValue)
                {
                    address PersonAddress = new address();
                    PersonAddress.addressid = objRegMember.iAccountAddressID.GetValueOrDefault();
                    PersonAddress.addressidSpecified = true;
                    PersonAddress.address1 = objRegMember.AccountingAddress1;
                    PersonAddress.address2 = objRegMember.AccountingAddress2;
                    PersonAddress.address3 = objRegMember.AccountingAddress3;
                    PersonAddress.state = objRegMember.AccountingCounty;
                    //GT:RK:20170113:Accounting Home Town Field.
                    PersonAddress.city = objRegMember.AccountingTown;
                    DefaultPerson.address.records[0] = PersonAddress;
                }
                else
                {
                    if (objRegMember.AccountingAddress1 != null)
                    {
                        int pid = objRegMember.iAccountID.GetValueOrDefault();
                        int pers = MvcApplication.CreatePersonData(Convert.ToInt32(objRegMember.CompanyID), pid, "", "",
                            "Accounting", "", "", "SalesLedger",
                            objRegMember.AccountingAddress1, objRegMember.AccountingAddress2, objRegMember.AccountingAddress3, objRegMember.AccountingTown, objRegMember.AccountingCounty, "");
                    }
                }


                DefaultPerson.email = new ewarebaselist();
                DefaultPerson.email.records = new ewarebase[1];
                DefaultPerson.email.entityname = "email";

                if (objRegMember.iAccountEmailID.HasValue)
                {
                    email PersonEmail = new email();
                    PersonEmail.emailid = objRegMember.iAccountEmailID.GetValueOrDefault();
                    PersonEmail.emailidSpecified = true;
                    PersonEmail.emailaddress = objRegMember.AccountingEmailAddress;
                    DefaultPerson.email.records[0] = PersonEmail;
                }
                else
                {
                    if (objRegMember.AccountingEmailAddress != null)
                    {
                        int pid = objRegMember.iAccountID.GetValueOrDefault();
                        int pers = MvcApplication.CreatePersonData(Convert.ToInt32(objRegMember.CompanyID), pid, "", "", "", objRegMember.AccountingEmailAddress, "", "",
                            "", "", "", "", "", "");
                    }
                }

                DefaultPerson.phone = new ewarebaselist();
                DefaultPerson.phone.records = new ewarebase[1];
                DefaultPerson.phone.entityname = "phone";

                if (objRegMember.iAccountPhoneID.HasValue)
                {
                    phone PersonPhone = new phone();
                    PersonPhone.phoneid = objRegMember.iAccountPhoneID.GetValueOrDefault();
                    PersonPhone.phoneidSpecified = true;
                    PersonPhone.number = objRegMember.AccountingPhone;
                    DefaultPerson.phone.records[0] = PersonPhone;
                }
                else
                {
                    if (objRegMember.AccountingPhone != null)
                    {
                        int pid = objRegMember.iAccountID.GetValueOrDefault();
                        int pers = MvcApplication.CreatePersonData(Convert.ToInt32(objRegMember.CompanyID), pid, "", "", "", "", objRegMember.AccountingPhone, "",
                            "", "", "", "", "", "");
                    }
                }
                CRMBase[0] = DefaultPerson;
                CRMUpdateResult = MvcApplication.CRMWebService.update("person", CRMBase);
            }
            else
            {
                //RK:26Sept2017:New Entry
                if (objRegMember.AccountingFirstName != null)
                {
                    int pers = MvcApplication.CreatePersonData(Convert.ToInt32(objRegMember.CompanyID), 0, objRegMember.AccountingFirstName, objRegMember.AccountingLastName,
                        "Accounting", objRegMember.AccountingEmailAddress, objRegMember.AccountingPhone, "SalesLedger",
                        objRegMember.AccountingAddress1, objRegMember.AccountingAddress2, objRegMember.AccountingAddress3, objRegMember.AccountingTown, objRegMember.AccountingCounty, "");
                }
            }

            */
            #endregion

            //S:RK:18 Jan 2018:New code
            #region Declaration
            int NHITelphoneID = 0, NHIEmailAddressId = 0, NHIAddrId = 0;
            int CompPersId = 0, CompMobileId = 0, CompEmailAddressId = 0, CompAddrId = 0;
            int AdmPersId = 0, AdmMobileId = 0, AdmEmailAddressId = 0;
            int RegPersId = 0, RegMobileId = 0, RegEmailAddressId = 0;
            int DirPersId = 0, DirMobileId = 0, DirEmailAddressId = 0;
            int AccPersId = 0, AccMobileId = 0, AccEmailAddressId = 0, AccAddrId = 0;
            int PartOfgroup = 0;
            #endregion

            #region Declarations
            string TradingName = "";
            string compAddr1 = "", compAddr2 = "", compAddr3 = "", compCity = "", compState = "", compCountry = "";
            string compTitle = "", compFirstName = "", compLastName = "", compMibileno = "";
            string AdmFirstName = "", AdmLastName = "", AdmMibileno = "", UserName = "", Password = "";
            string NHIDesc = "", NHIPhoneNo = "", NHIwebAddress = "", NHIAddr1 = "", NHIAddr2 = "", NHIAddr3 = "", NHICity = "", NHIState = "";
            string RegFirstName = "", RegLastName = "", RegMobileno = "", DirFirstName = "", DirLastName = "", DirMibileno = "";
            string AccFirstName = "", AccLastName = "", AccMobileno = "", AccAddr1 = "", AccAddr2 = "", AccAddr3 = "", AccCity = "", AccState = "";
            string Acceptpolicycharter = "N", Invoicebygroup = "Y", Vacanciespresent = "";

            string NHIEmailAddress = "", AdmEmailAddress = "", RegEmailAddress = "", DirEmailAddress = "", AccEmailAddress = "";
            #endregion

            //Company Phone Number and Email Adress//
            #region Company Phone Number and Email Adress
            if (objRegMember.iNursingHomeAddressID.HasValue)
                NHIAddrId = CompAddrId = Convert.ToInt32(objRegMember.iNursingHomeAddressID.GetValueOrDefault());

            if (objRegMember.iNursingHomeEmailID.HasValue)
                NHIEmailAddressId = Convert.ToInt32(objRegMember.iNursingHomeEmailID.GetValueOrDefault());

            if (objRegMember.iNursingHomePhoneID.HasValue)
                NHITelphoneID = Convert.ToInt32(objRegMember.iNursingHomePhoneID.GetValueOrDefault());

            #endregion
            //Default Person,Phone Number and Email Adress//
            #region Default Perosn,Phone Number and Email Adress
            if (objRegMember.iDefaultPersonID.HasValue)
                CompPersId = Convert.ToInt32(objRegMember.iDefaultPersonID.GetValueOrDefault());

            if (objRegMember.iDefaultEmailID.HasValue)
                CompEmailAddressId = Convert.ToInt32(objRegMember.iDefaultEmailID.GetValueOrDefault());

            if (objRegMember.iDefaultPhoneID.HasValue)
                CompMobileId = Convert.ToInt32(objRegMember.iDefaultPhoneID.GetValueOrDefault());

            if (objRegMember.iDefaultAddressID.HasValue)
                CompAddrId = Convert.ToInt32(objRegMember.iDefaultAddressID.GetValueOrDefault());

            #endregion
            //Admin Person,Phone Number and Email Adress//
            #region Admin Person , Phone Number and Email Adress
            if (objRegMember.iAdminID.HasValue)
                AdmPersId = Convert.ToInt32(objRegMember.iAdminID.GetValueOrDefault());
            if (objRegMember.iAdminEmailID.HasValue)
                AdmEmailAddressId = Convert.ToInt32(objRegMember.iAdminEmailID.GetValueOrDefault());
            if (objRegMember.iAdminPhoneID.HasValue)
                AdmMobileId = Convert.ToInt32(objRegMember.iAdminPhoneID.GetValueOrDefault());
            #endregion

            //Register Person, Phone Number and Email Adress//
            #region Register Person , Phone Number and Email Adress
            if (objRegMember.iRegisterProviderID.HasValue)
                RegPersId = Convert.ToInt32(objRegMember.iRegisterProviderID.GetValueOrDefault());
            if (objRegMember.iRegisterProviderEmailID.HasValue)
                RegEmailAddressId = Convert.ToInt32(objRegMember.iRegisterProviderEmailID.GetValueOrDefault());
            if (objRegMember.iRegisterProviderPhoneID.HasValue)
                RegMobileId = Convert.ToInt32(objRegMember.iRegisterProviderPhoneID.GetValueOrDefault());
            #endregion

            //Register Person, Phone Number and Email Adress//
            #region Register Person , Phone Number and Email Adress
            if (objRegMember.iDirectorID.HasValue)
                DirPersId = Convert.ToInt32(objRegMember.iDirectorID.GetValueOrDefault());
            if (objRegMember.iDirectorEmailID.HasValue)
                DirEmailAddressId = Convert.ToInt32(objRegMember.iDirectorEmailID.GetValueOrDefault());
            if (objRegMember.iDirectorPhoneID.HasValue)
                DirMobileId = Convert.ToInt32(objRegMember.iDirectorPhoneID.GetValueOrDefault());
            #endregion

            //Account Person,Phone Number and Email Adress//
            #region Account Person,Phone Number and Email Adress
            if (objRegMember.iAccountID.HasValue)
                AccPersId = Convert.ToInt32(objRegMember.iAccountID.GetValueOrDefault());
            if (objRegMember.iAccountEmailID.HasValue)
                AccEmailAddressId = Convert.ToInt32(objRegMember.iAccountEmailID.GetValueOrDefault());
            if (objRegMember.iAccountPhoneID.HasValue)
                AccMobileId = Convert.ToInt32(objRegMember.iAccountPhoneID.GetValueOrDefault());
            if (objRegMember.iAccountAddressID.HasValue)
                AccAddrId = Convert.ToInt32(objRegMember.iAccountAddressID.GetValueOrDefault());
            #endregion



            #region Validations

            /* NHI Address */

            if (!string.IsNullOrEmpty(objRegMember.NursingHomeDesc))
                NHIDesc = objRegMember.NursingHomeDesc;

            if (!string.IsNullOrEmpty(objRegMember.NursingHomesAddress1))
                NHIAddr1 = objRegMember.NursingHomesAddress1;
            if (!string.IsNullOrEmpty(objRegMember.NursingHomesAddress2))
                NHIAddr2 = objRegMember.NursingHomesAddress2;
            if (!string.IsNullOrEmpty(objRegMember.NursingHomesAddress3))
                NHIAddr3 = objRegMember.NursingHomesAddress3;
            if (!string.IsNullOrEmpty(objRegMember.NursingHomeTown))
                NHICity = objRegMember.NursingHomeTown;
            if (!string.IsNullOrEmpty(objRegMember.NursingHomeCounty))
                NHIState = objRegMember.NursingHomeCounty;

            /* Company NHI */
            if (!string.IsNullOrEmpty(objRegMember.TradingName))
                TradingName = objRegMember.TradingName.Trim();

            if (!string.IsNullOrEmpty(objRegMember.NursingHomeTelphoneNo))
                NHIPhoneNo = objRegMember.NursingHomeTelphoneNo;

            if (!string.IsNullOrEmpty(objRegMember.NursingHomeEmailAddress))
                NHIEmailAddress = objRegMember.NursingHomeEmailAddress;

            if (!string.IsNullOrEmpty(objRegMember.NursingHomeWebSiteAddress))
                NHIwebAddress = objRegMember.NursingHomeWebSiteAddress;

            if (!string.IsNullOrEmpty(objRegMember.Address1))
                compAddr1 = objRegMember.Address1;
            if (!string.IsNullOrEmpty(objRegMember.Address2))
                compAddr2 = objRegMember.Address2;
            if (!string.IsNullOrEmpty(objRegMember.Address3))
                compAddr3 = objRegMember.Address3;
            if (!string.IsNullOrEmpty(objRegMember.Town))
                compCity = objRegMember.Town;
            if (!string.IsNullOrEmpty(objRegMember.County))
                compState = objRegMember.County;
            if (!string.IsNullOrEmpty(objRegMember.Country))
                compCountry = objRegMember.Country;

            /* Owner */
            if (!string.IsNullOrEmpty(objRegMember.Person1Title))
                compTitle = objRegMember.Person1Title;

            if (!string.IsNullOrEmpty(objRegMember.Person1FirstName))
                compFirstName = objRegMember.Person1FirstName;

            if (!string.IsNullOrEmpty(objRegMember.Person1LastName))
                compLastName = objRegMember.Person1LastName;

            if (!string.IsNullOrEmpty(objRegMember.Person1MobileNo))
                compMibileno = objRegMember.Person1MobileNo;

            //if (!string.IsNullOrEmpty(objRegMember.Person1EmailAddress))
            //   RegEmailAddress = objRegMember.Person1EmailAddress;

            /* Portal Administrator  */
            if (!string.IsNullOrEmpty(objRegMember.AdminFirstName))
                AdmFirstName = objRegMember.AdminFirstName.Trim();

            if (!string.IsNullOrEmpty(objRegMember.AdminlastName))
                AdmLastName = objRegMember.AdminlastName.Trim();

            if (!string.IsNullOrEmpty(objRegMember.AdminPhone))
                AdmMibileno = objRegMember.AdminPhone;

            if (!string.IsNullOrEmpty(objRegMember.AdminEmailAddress))
                AdmEmailAddress = objRegMember.AdminEmailAddress;

            /* Registered Provider */
            if (!string.IsNullOrEmpty(objRegMember.RegisteredProviderFirstName))
                RegFirstName = objRegMember.RegisteredProviderFirstName.Trim();

            if (!string.IsNullOrEmpty(objRegMember.RegisteredProviderLastName))
                RegLastName = objRegMember.RegisteredProviderLastName.Trim();

            if (!string.IsNullOrEmpty(objRegMember.RegisteredProviderPhone))
                RegMobileno = objRegMember.RegisteredProviderPhone;

            if (!string.IsNullOrEmpty(objRegMember.RegisteredProviderEmailAddress))
                RegEmailAddress = objRegMember.RegisteredProviderEmailAddress;

            /* Director of Nursing/Person */
            if (!string.IsNullOrEmpty(objRegMember.DirectorFirstName))
                DirFirstName = objRegMember.DirectorFirstName.Trim();

            if (!string.IsNullOrEmpty(objRegMember.DirectorLastName))
                DirLastName = objRegMember.DirectorLastName.Trim();

            if (!string.IsNullOrEmpty(objRegMember.DirectorPhone))
                DirMibileno = objRegMember.DirectorPhone;

            if (!string.IsNullOrEmpty(objRegMember.DirectorEmailAddress))
                DirEmailAddress = objRegMember.DirectorEmailAddress;

            /* Accounting/Invoicing  */
            if (!string.IsNullOrEmpty(objRegMember.AccountingFirstName))
                AccFirstName = objRegMember.AccountingFirstName.Trim();

            if (!string.IsNullOrEmpty(objRegMember.AccountingLastName))
                AccLastName = objRegMember.AccountingLastName.Trim();

            if (!string.IsNullOrEmpty(objRegMember.AccountingPhone))
                AccMobileno = objRegMember.AccountingPhone;

            if (!string.IsNullOrEmpty(objRegMember.AccountingEmailAddress))
                AccEmailAddress = objRegMember.AccountingEmailAddress;

            if (!string.IsNullOrEmpty(objRegMember.AccountingAddress1))
                AccAddr1 = objRegMember.AccountingAddress1;
            if (!string.IsNullOrEmpty(objRegMember.AccountingAddress2))
                AccAddr2 = objRegMember.AccountingAddress2;
            if (!string.IsNullOrEmpty(objRegMember.AccountingAddress3))
                AccAddr3 = objRegMember.AccountingAddress3;
            if (!string.IsNullOrEmpty(objRegMember.AccountingTown))
                AccCity = objRegMember.AccountingTown;

            if (!string.IsNullOrEmpty(objRegMember.AccountingCounty))
                AccState = objRegMember.AccountingCounty;


            //if (!objRegMember.TermsAndCondition != null)
                if (objRegMember.TermsAndCondition == true)
                    Acceptpolicycharter = "Y";
            //newCompany.acceptpolicycharter = "True";

            //Null the set =N
            if (objRegMember.InvoicingByGroup == null)
                Invoicebygroup = "N";

            if (objRegMember.Vacanciespresent != null)
            {
                Vacanciespresent = objRegMember.Vacanciespresent;
                if (Vacanciespresent.ToLower() == "no")
                    Vacanciespresent = "N";
                if (Vacanciespresent.ToLower() == "yes")
                    Vacanciespresent = "Y";
            }

            //MyNursingHomesController onjNHI = new MyNursingHomesController();
            //UserName = onjNHI.GetUserName(objRegMember.AdminFirstName.Trim(), objRegMember.AdminlastName.Trim());
            //Password = MyNursingHomesController.GeneratePassword(8, 4);
            #endregion

            #region Call Function
            int grpCompanyId = 0;
            string comp_InvoiceByGroup = "", comp_Partofgroup = "", comp_IsGroupCompany = "N";
            //Convert.ToInt32(MvcApplication.GetColumnValue("Select ISNULL(comp_groupcompany,0) From Company(Nolock) Where comp_companyid=" + Convert.ToInt32(objRegMember.CompanyID)));

            DataTable dtTemp = MvcApplication.GetDataTable("Select ISNULL(comp_groupcompany,0)comp_groupcompany,ISNULL(comp_InvoiceByGroup,'N')comp_InvoiceByGroup,comp_partofgroup,ISNULL(comp_IsGroupCompany,'N')comp_IsGroupCompany From Company(Nolock) Where comp_companyid=" + Convert.ToInt32(objRegMember.CompanyID));
            if (dtTemp.Rows.Count > 0)
            {

                grpCompanyId = Convert.ToInt32(dtTemp.Rows[0]["comp_groupcompany"]);
                comp_InvoiceByGroup = Convert.ToString(dtTemp.Rows[0]["comp_InvoiceByGroup"]);
                comp_Partofgroup = Convert.ToString(dtTemp.Rows[0]["comp_partofgroup"]);
                comp_IsGroupCompany = Convert.ToString(dtTemp.Rows[0]["comp_IsGroupCompany"]);
            }
            dtTemp.Clear();

            if (grpCompanyId > 0)
            {

                //NHI under GRP
                iCompanyID = MvcApplication.CreateNHI(Convert.ToInt32(objRegMember.CompanyID), grpCompanyId, objRegMember.CompanyName.Trim(), NHIDesc, Vacanciespresent, NHIwebAddress,
                 objRegMember.HCSCHO, objRegMember.NHIRegion, objRegMember.NumberOfBeds, Acceptpolicycharter, NHITelphoneID, NHIPhoneNo,
                 NHIEmailAddressId, NHIEmailAddress, CompAddrId, compAddr1, compAddr2, compAddr3, compCity, compState, AdmPersId, AdmFirstName, AdmLastName, AdmMobileId,
                 AdmMibileno, AdmEmailAddressId, AdmEmailAddress, UserName, Password, RegPersId, RegFirstName, RegLastName, RegMobileId, RegMobileno,
                 RegEmailAddressId, RegEmailAddress, DirPersId, DirFirstName, DirLastName, DirMobileId, DirMibileno, DirEmailAddressId,
                 DirEmailAddress, AccPersId, AccFirstName, AccLastName, AccMobileId, AccMobileno, AccEmailAddressId, AccEmailAddress,
                 AccAddrId, AccAddr1, AccAddr2, AccAddr3, AccCity, AccState);
            }
            else
            {

                //if (@ViewBag.IsGroupCompany == "N")
                //string comp_InvoiceByGroup = MvcApplication.GetColumnValue("Select comp_InvoiceByGroup From Company(Nolock) Where comp_companyid=" + Convert.ToInt32(objRegMember.CompanyID));

                if (comp_InvoiceByGroup == "N" && comp_Partofgroup == "N" && comp_IsGroupCompany != "Y")
                {
                    //Group Invoice by NH
                    iCompanyID = MvcApplication.CreateGroupNHI(Convert.ToInt32(objRegMember.CompanyID), objRegMember.GroupName.Trim(), objRegMember.CompanyName.Trim(), NHIDesc, Vacanciespresent, NHIwebAddress,
                  objRegMember.HCSCHO, objRegMember.NHIRegion, objRegMember.NumberOfBeds, TradingName, Invoicebygroup, Acceptpolicycharter, NHITelphoneID, NHIPhoneNo,
                  NHIEmailAddressId, NHIEmailAddress, CompAddrId, compAddr1, compAddr2, compAddr3, compCity, compState, compCountry,
                  NHIAddrId, NHIAddr1, NHIAddr2, NHIAddr3, NHICity, NHIState, CompPersId, compFirstName, compLastName, compTitle, CompMobileId, compMibileno, CompEmailAddressId, objRegMember.Person1EmailAddress,
                  AdmPersId, AdmFirstName, AdmLastName, AdmMobileId, AdmMibileno, AdmEmailAddressId, objRegMember.AdminEmailAddress, UserName, Password, RegPersId, RegFirstName, RegLastName, RegMobileId, RegMobileno,
                  RegEmailAddressId, objRegMember.RegisteredProviderEmailAddress, DirPersId, DirFirstName, DirLastName, DirMobileId, DirMibileno, DirEmailAddressId, objRegMember.DirectorEmailAddress, AccPersId, AccFirstName,
                  AccLastName, AccMobileId, AccMobileno, AccEmailAddressId, objRegMember.AccountingEmailAddress, AccAddrId, AccAddr1, AccAddr2, AccAddr3, AccCity, AccState);
                }
                else
                {
                    //Group Invoice by Group
                    iCompanyID = MvcApplication.CreateGroup(Convert.ToInt32(objRegMember.CompanyID), objRegMember.GroupName, Invoicebygroup, objRegMember.TradingName, Acceptpolicycharter,
                                     CompAddrId, compAddr1, compAddr2, compAddr3, compCountry, compState, compCity, compTitle, CompPersId, compFirstName, compLastName,
                                     CompMobileId, compMibileno, CompEmailAddressId, objRegMember.Person1EmailAddress.Trim(), AdmPersId, AdmFirstName,
                                     AdmLastName, AdmMobileId, AdmMibileno, AdmEmailAddressId, objRegMember.AdminEmailAddress.Trim(), "", "");
                }
            }
            #endregion

            //TempData["updtStatus"] = "Record updated successfully.";
            //E:RK:18 Jan 2018:New code
        }

    }
}
