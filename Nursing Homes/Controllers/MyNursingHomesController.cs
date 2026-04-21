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
using System.Net.Mail;
using System.Net;
using System.Text.RegularExpressions;

namespace Nursing_Homes.Controllers
{
    [SessionExpireFilter]
    public class MyNursingHomesController : Controller
    {
        //
        // GET: /MyNursingHomes/

        public ActionResult Index()
        {
            return View();
        }

        //
        // GET: /MyNursingHomes/Details/5

        public ActionResult Details(int id)
        {
            return View();
        }

        //
        // GET: /MyNursingHomes/Create

        public ActionResult Create(int companyid)
        {
            @ViewBag.GroupCompanyID = companyid;
            return View();
        }

        public ActionResult NursingHomeDetails(RegisterMember objRegisterMember)
        {
            return View(objRegisterMember);
        }

        //
        // POST: /MyNursingHomes/Create

        [HttpPost]
        public ActionResult Create(RegisterMember objRegisterMember)
        {
            //MvcApplication.LogonWebService();
            try
            {
                #region validations and Variable declaration
                // TODO: Add insert logic here
                RegisterMemberController objReg = new RegisterMemberController();

                this.ModelState.Remove("InvoicingByGroup");
                this.ModelState.Remove("PartOfGroup");
                this.ModelState.Remove("GroupName");

                // Create Group Company
                bool IsLoginCreated = false;
                string sPortalUserName = "", sPortalPassword = "";
                string sPaymentType = "";
                int iGroupCompanyID = Convert.ToInt32(Request.QueryString["companyid"].ToString());
                @ViewBag.GroupCompanyID = iGroupCompanyID;
                #endregion

                if (ModelState.IsValid)
                {

                    /*
                    DataSet dtGroupCompany = DataAccess.Search("Company", "comp_companyid='" + iGroupCompanyID + "'");
                    string sPaymentType = "";
                    if (dtGroupCompany.Tables.Count > 0)
                    {
                        sPaymentType = dtGroupCompany.Tables[0].Rows[0]["InvoiceByGroup"].ToString();
                    }
                    */



                    //int iCompanyID = CreateNursingHomeCompany(objRegisterMember, iGroupCompanyID, sPaymentType);
                    int iCompanyID = CreateNursingHomeCompany(objRegisterMember, iGroupCompanyID);

                    /*
                    if (iCompanyID > 0)
                        isPersonCreated = CreateRelatedPerson(iCompanyID, objRegisterMember, ref iAdminPersonID);
                     */

                    if (iCompanyID > 0)
                        IsLoginCreated = objReg._CreatePortalLogin(iCompanyID, ref sPortalUserName, ref sPortalPassword, objRegisterMember.AdminEmailAddress);
                    //IsLoginCreated = CreatePortalLogin(iCompanyID, ref sPortalUserName, ref sPortalPassword, objRegisterMember.AdminEmailAddress, iAdminPersonID.ToString());


                    if (IsLoginCreated == true)
                    {
                        #region update
                        /*
                        //Update Portal Credentails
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

                    try
                    {
                        bool isPaymentByGroup = false;

                        sPaymentType = MvcApplication.GetColumnValue("Select comp_InvoiceByGroup From Company(Nolock) Where comp_companyId=" + iGroupCompanyID);

                        if (sPaymentType.ToLower() == "y")// "group")
                            isPaymentByGroup = true;

                        HomeController objHome = new HomeController();

                        //RK:20170120:ToDo
                        //double dAmount = objHome.CalculateMembershipAmount(true, isPaymentByGroup, iGroupCompanyID);
                        double dAmount = objHome._CalculateMembershipAmount(true, isPaymentByGroup, iGroupCompanyID);

                        if (dAmount != 0)
                            Session["Status"] = "Payment is Pending - Membership Fee = € " + " " + Convert.ToString(dAmount);
                        //Session["Status"] = "Payment is Pending - Membership Fee = € " + " " + objHome.CalculateMembershipAmount(true, isPaymentByGroup, iGroupCompanyID);
                        //RK:20170120:ToDo

                        //RK:2017Dec21: Set Person Policy.
                        int iSetPolicy = MvcApplication.SetDefaultPersonPolicy(iCompanyID);

                    }
                    catch (Exception ex)
                    {
                        return RedirectToAction("MyNursingHomesList", new { companyid = iGroupCompanyID });

                    }

                    return RedirectToAction("MyNursingHomesList", new { companyid = iGroupCompanyID });
                }
                else
                {
                    return View(objRegisterMember);
                }
                //return RedirectToAction("MyNursingHomesList");
            }
            catch
            {
                return View();
            }
        }

        //
        // GET: /MyNursingHomes/Edit/5

        [HttpGet]
        public ActionResult Edit(int companyid)
        {
            //MvcApplication.LogonWebService();
            RegisterMember objMemberDetails = new RegisterMember();

            try
            {

                queryentityresult CRMEntityResult;
                ewarebase CRMBase;
                ewarebase[] CRMBase2 = null;
                ewarebase[] CRMBase3 = null;
                ewarebase[] CRMBase4 = null;
                ewarebase[] CRMBase5 = null;
                ewarebaselist CRMCompanyPeople = new ewarebaselist();
                person CRMPerson;
                ewarebaselist CRMCompanyAddresses = new ewarebaselist();
                address CRMAddress;
                company CRMCompany;
                ewarebaselist CRMPeopleEmail = new ewarebaselist();
                ewarebaselist CRMPeoplePhone = new ewarebaselist();
                ewarebaselist CRMPeopleAddress = new ewarebaselist();
                email CRMEamil;
                phone CRMPhone;
                CRMEntityResult = MvcApplication.CRMWebService.queryentity(int.Parse(companyid.ToString()), "Company");
                CRMBase = CRMEntityResult.records;
                CRMCompany = (company)CRMBase;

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


                //Extract Company Default Address

                //extract the address records
                CRMCompanyAddresses = CRMCompany.address;
                CRMBase2 = CRMCompanyAddresses.records;
                for (int intCount = 0; intCount < CRMBase2.Length; intCount++)
                {
                    CRMAddress = (address)CRMBase2[intCount];
                    if (CRMAddress.addressid == CRMCompany.primaryaddressid)
                    {
                        objMemberDetails.Address1 = CRMAddress.address1;
                        objMemberDetails.Address2 = CRMAddress.address2;
                        objMemberDetails.Address3 = CRMAddress.address3;
                        objMemberDetails.Country = CRMAddress.country;
                        objMemberDetails.County = CRMAddress.state;

                        //labeladdr_address1.Text = CRMAddress.address1;
                        //labeladdr_city.Text = CRMAddress.city;
                        //labeladdr_postcode.Text = CRMAddress.postcode;
                        //labeladdr_country.Text = CRMAddress.country.ToString();
                        //break;
                    }
                    else
                    {

                        DataSet dsAddressType = DataAccess.getDataWithFieldList("Address_link", "adli_addressid= '" + CRMAddress.addressid + "' and adli_type ='NursingHome'", "adli_type", "");
                        if (dsAddressType.Tables.Count > 0)
                        {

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

                //extract the person records
                CRMCompanyPeople = CRMCompany.people;
                CRMBase2 = CRMCompanyPeople.records;


                for (int intCount = 0; intCount < CRMBase2.Length; intCount++)
                {
                    CRMPerson = (person)CRMBase2[intCount];


                    if (CRMPerson.email != null)
                    {
                        CRMPeopleEmail = CRMPerson.email;
                        CRMBase3 = CRMPeopleEmail.records;
                    }


                    if (CRMPerson.phone != null)
                    {
                        CRMPeoplePhone = CRMPerson.phone;
                        CRMBase4 = CRMPeoplePhone.records;
                    }



                    if (CRMPerson.address != null)
                    {
                        CRMPeopleAddress = CRMPerson.address;
                        CRMBase5 = CRMPeopleAddress.records;
                    }

                    if (CRMPerson.personid == CRMCompany.primarypersonid)
                    {
                        objMemberDetails.Person1FirstName = CRMPerson.firstname;
                        objMemberDetails.Person1LastName = CRMPerson.lastname;
                        objMemberDetails.Person1Title = CRMPerson.title;

                        for (int intCount1 = 0; intCount1 < CRMBase3.Length; intCount1++)
                        {
                            CRMEamil = (email)CRMBase3[intCount1];
                            objMemberDetails.Person1EmailAddress = CRMEamil.emailaddress;
                        }

                        for (int intCount2 = 0; intCount2 < CRMBase4.Length; intCount2++)
                        {
                            CRMPhone = (phone)CRMBase4[intCount2];
                            objMemberDetails.Person1MobileNo = CRMPhone.number;
                        }
                    }
                    else
                    {
                        if (CRMPerson.role.ToLower() == "director of nursing")
                        {
                            objMemberDetails.DirectorFirstName = CRMPerson.firstname;
                            objMemberDetails.DirectorLastName = CRMPerson.lastname;

                            for (int intCount1 = 0; intCount1 < CRMBase3.Length; intCount1++)
                            {
                                CRMEamil = (email)CRMBase3[intCount1];
                                objMemberDetails.DirectorEmailAddress = CRMEamil.emailaddress;
                            }

                            for (int intCount2 = 0; intCount2 < CRMBase4.Length; intCount2++)
                            {
                                CRMPhone = (phone)CRMBase4[intCount2];
                                objMemberDetails.DirectorPhone = CRMPhone.number;
                            }
                        }
                        else if (CRMPerson.role.ToLower() == "accounting/invoicing")
                        {
                            objMemberDetails.AccountingFirstName = CRMPerson.firstname;
                            objMemberDetails.AccountingLastName = CRMPerson.lastname;

                            for (int intCount1 = 0; intCount1 < CRMBase3.Length; intCount1++)
                            {
                                CRMEamil = (email)CRMBase3[intCount1];
                                objMemberDetails.AccountingEmailAddress = CRMEamil.emailaddress;
                            }

                            for (int intCount2 = 0; intCount2 < CRMBase4.Length; intCount2++)
                            {
                                CRMPhone = (phone)CRMBase4[intCount2];
                                objMemberDetails.AccountingPhone = CRMPhone.number;
                            }

                            for (int intCount1 = 0; intCount1 < CRMBase5.Length; intCount1++)
                            {
                                CRMAddress = (address)CRMBase5[intCount1];
                                objMemberDetails.AccountingAddress1 = CRMAddress.address1;
                                objMemberDetails.AccountingAddress2 = CRMAddress.address2;
                                objMemberDetails.AccountingAddress3 = CRMAddress.address3;
                                objMemberDetails.AccountingCounty = CRMAddress.state;
                                //GT:RK:20170113:Accounting Town Field.
                                objMemberDetails.AccountingTown = CRMAddress.city;
                            }
                        }
                        else if (CRMPerson.role.ToLower() == "registered provider")
                        {
                            objMemberDetails.RegisteredProviderFirstName = CRMPerson.firstname;
                            objMemberDetails.RegisteredProviderLastName = CRMPerson.lastname;

                            for (int intCount1 = 0; intCount1 < CRMBase3.Length; intCount1++)
                            {
                                CRMEamil = (email)CRMBase3[intCount1];
                                objMemberDetails.RegisteredProviderEmailAddress = CRMEamil.emailaddress;
                            }

                            for (int intCount2 = 0; intCount2 < CRMBase4.Length; intCount2++)
                            {
                                CRMPhone = (phone)CRMBase4[intCount2];
                                objMemberDetails.RegisteredProviderPhone = CRMPhone.number;
                            }
                        }
                    }
                }

                return View(objMemberDetails);
            }
            catch (Exception ex)
            {

                DataAccess.Generatelog("Error In Edit");
                DataAccess.Generatelog("Error Details : " + ex.StackTrace);

                return View(objMemberDetails);

            }
        }

        //
        // POST: /MyNursingHomes/Edit/5

        [HttpPost]
        public ActionResult Edit(int companyid, RegisterMember objReg)
        {
            try
            {
                // TODO: Add update logic here
                return View(objReg);
            }
            catch
            {
                return View();
            }
        }

        //
        // GET: /MyNursingHomes/Delete/5

        public ActionResult Delete(int id)
        {
            return View();
        }

        //
        // POST: /MyNursingHomes/Delete/5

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

        [HttpGet]
        public ActionResult MyNursingHomesList(int Companyid)
        {
            //MvcApplication.LogonWebService();
            try
            {
                //S-RK
                Session["ButtonStatus"] = "N";
                //string PayId = Convert.ToString(DataAccess.GetIDValue("Payment", " paym_deleted is null and paym_companyid = " + Companyid + " and paym_description='Membership Payment'", "paym_PaymentId", "PaymentId"));
                string PayId = "0";
                PayId = MvcApplication.GetColumnValue("Select ISNULL(paym_PaymentId,'0')paym_PaymentId From Payment(Nolock) Where paym_deleted is null and paym_companyid = " + Companyid + " and paym_description='Membership Payment'");

                if (PayId == "0" || PayId == "")
                    Session["ButtonStatus"] = "Y";

                //E-RK


                // TODO: Add delete logic here
                List<RegisterMember> NursingHomeGrid = new List<RegisterMember>();
                @ViewBag.GroupCompanyID = Companyid;
                var objNursingHomeModel = new List<RegisterMember>();

                //DataSet ds = DataAccess.getDataWithFieldList("Company", "comp_groupcompany='" + Companyid + "'", "comp_name,comp_companyid", "");

                DataTable dt = MvcApplication.GetDataTable("Select Comp_name,Comp_companyId From Company(Nolock) Where comp_groupcompany=" + Companyid);

                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow RowData in dt.Rows)
                    {
                        objNursingHomeModel.Add(new RegisterMember { CompanyName = RowData["Comp_Name"].ToString(), CompanyID = Convert.ToInt32(RowData["Comp_companyid"].ToString()) });
                    }
                }

                dt.Clear();


                //RK:05M2018:Display Membership Amount.
                #region Display Membership Amount.
                string _InvoiceBy = MvcApplication.GetColumnValue("Select ISNULL(comp_InvoiceByGroup,'N')comp_InvoiceByGroup from Company(Nolock) Where comp_companyId=" + Companyid);
                if (_InvoiceBy == "Y")
                {
                    double dblMembershipAmt = 0;
                    HomeController objHome = new HomeController();
                    dblMembershipAmt = objHome._DisplayMembershipAmount(Companyid);
                    if (dblMembershipAmt > 0)
                        Session["Status"] = "Payment is Pending - Membership Fee = € " + " " + dblMembershipAmt + " Click here to Make Payment ";
                }
                #endregion

                return View(objNursingHomeModel);

            }
            catch (Exception ex)
            {
                DataAccess.Generatelog("Error In MyNursingHomesList");
                DataAccess.Generatelog("Error Details : " + ex.StackTrace);

                return View();
            }
        }

        //(RegisterMember objRegisterMember, int iGroupCompanyID, string sAllowPayment)
        public int CreateNursingHomeCompany(RegisterMember objRegisterMember, int iGroupCompanyID)
        {
            /*
            //MvcApplication.LogonWebService();
            //RK:20170119:ToDo
            //Its used for update address Type.
            RegisterMemberController objUpdateType = new RegisterMemberController();

            int iCompanyID = 0;
            ewarebase[] CRMBase = new ewarebase[1];
            company newCompany = new company();
            email companyEmail = new email();
            phone companyPhone = new phone();
            crmid newRecordID = new crmid();

            if (sAllowPayment.ToLower().ToString() == "nursing home")
            {
                sAllowPayment = "N";
            }
            else if (sAllowPayment.ToLower().ToString() == "group")
            {
                sAllowPayment = "Y";
            }
            */

            #region Group Company
            /*
            newCompany.ces_partofgroup = "Y";
            newCompany.partofgroup = "Y";
            newCompany.groupcompany = iGroupCompanyID;
            newCompany.membershipstatus = "Non-Member";
            newCompany.name = objRegisterMember.CompanyName;
            newCompany.nursinghomename = objRegisterMember.CompanyName;
            newCompany.nursinghomedescription = objRegisterMember.NursingHomeDesc;
            newCompany.vacancies = objRegisterMember.Vacanciespresent;

            newCompany.groupcompanySpecified = true;
            newCompany.stage = "PendingPayment";

            newCompany.invoicebygroup = sAllowPayment;
            if (sAllowPayment.ToString().ToLower() == "y")
            {
                newCompany.allowpayment = "N";
            }
            else if (sAllowPayment.ToString().ToLower() == "n")
            {
                newCompany.allowpayment = "Y";
            }

            newCompany.registeredbeds = objRegisterMember.NumberOfBeds;
            newCompany.registeredbedsSpecified = true;
            newCompany.website = objRegisterMember.NursingHomeWebSiteAddress;
            newCompany.nhiregion = objRegisterMember.NHIRegion;
            newCompany.hsecho = objRegisterMember.HCSCHO;

            if (objRegisterMember.TermsAndCondition != null)
            {
                if (objRegisterMember.TermsAndCondition == true)
                {
                    newCompany.acceptpolicycharter = "True";
                }
                else
                {
                    newCompany.acceptpolicycharter = "False";
                }
            }
            else
            {
                newCompany.acceptpolicycharter = "False";
            }
            #endregion

            #region Company Address
            newCompany.address = new ewarebaselist();
            newCompany.address.records = new ewarebase[1];
            newCompany.address.entityname = "address";

            address newAddress = new address();
            newAddress.address1 = objRegisterMember.NursingHomesAddress1;
            newAddress.address2 = objRegisterMember.NursingHomesAddress2;
            newAddress.address3 = objRegisterMember.NursingHomesAddress3;
            newAddress.state = objRegisterMember.NursingHomeCounty;
            //GT:RK:20170113:Nursing Home Town Field.
            newAddress.city = objRegisterMember.NursingHomeTown;

            newAddress.country = "";
            newCompany.address.records[0] = newAddress;

            //address newAddressNursingHomes = new address();
            //newAddressNursingHomes.address1 = objRegisterMember.NursingHomesAddress1;
            //newAddressNursingHomes.address2 = objRegisterMember.NursingHomesAddress2;
            //newAddressNursingHomes.address3 = objRegisterMember.NursingHomesAddress3;
            //newAddressNursingHomes.state = objRegisterMember.NursingHomeCounty;
            //newCompany.address.records[1] = newAddressNursingHomes;
            */
            #endregion

            #region Company Phone and Email
            /*
            newCompany.email = new ewarebaselist();
            newCompany.email.records = new ewarebase[1];
            newCompany.email.entityname = "email";

            email newCompanyEmail = new email();
            newCompanyEmail.emailaddress = objRegisterMember.NursingHomeEmailAddress;
            newCompanyEmail.type = "Business";
            newCompany.email.records[0] = newCompanyEmail;

            newCompany.phone = new ewarebaselist();
            newCompany.phone.records = new ewarebase[1];
            newCompany.phone.entityname = "Phone";

            phone newCompanyPhone = new phone();
            newCompanyPhone.number = objRegisterMember.NursingHomeTelphoneNo;
            newCompanyPhone.type = "Business";
            newCompany.phone.records[0] = newCompanyPhone;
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

            //newCompany.people.records[0] = newPerson;

            CRMBase[0] = newCompany;
            addresult CRMAddResult = MvcApplication.CRMWebService.add("company", CRMBase);
            newRecordID = (crmid)CRMAddResult.records[0];
            iCompanyID = Convert.ToInt32(((Nursing_Homes.CRMWebService.crmid)(CRMAddResult.records[0])).crmid1.ToString());

            //RK:20170119:Update Address Type as a Nursing Home.
            objUpdateType.UpdateAddressType(iCompanyID, "GRP", "");
            */
            #endregion

            //S:RK:21Jan2018
            #region Declarations

            string AdmFirstName = "", AdmLastName = "", AdmMibileno = "", UserName = "", Password = "";
            string NHIDesc = "", NHIPhoneNo = "", NHIwebAddress = "", NHIAddr1 = "", NHIAddr2 = "", NHIAddr3 = "", NHICity = "", NHIState = "";
            string RegFirstName = "", RegLastName = "", RegMobileno = "", DirFirstName = "", DirLastName = "", DirMibileno = "";
            string AccFirstName = "", AccLastName = "", AccMobileno = "", AccAddr1 = "", AccAddr2 = "", AccAddr3 = "", AccCity = "", AccState = "";
            string Acceptpolicycharter = "N", Vacanciespresent = "";

            int iCompanyID = 0;
            int NHITelphoneID = 0, NHIEmailAddressId = 0, NHIAddrId = 0;
            int AdmPersId = 0, AdmMobileId = 0, AdmEmailAddressId = 0;
            int RegPersId = 0, RegMobileId = 0, RegEmailAddressId = 0;
            int DirPersId = 0, DirMobileId = 0, DirEmailAddressId = 0;
            int AccPersId = 0, AccMobileId = 0, AccEmailAddressId = 0, AccAddrId = 0;

            string NHIemailAddress = "", AdmEmailAddress = "", RegEmailAddress = "", DirEmailAddress = "", AccEmailAddress = "";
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

            if (!string.IsNullOrEmpty(objRegisterMember.NursingHomeTelphoneNo))
                NHIPhoneNo = objRegisterMember.NursingHomeTelphoneNo;

            if (!string.IsNullOrEmpty(objRegisterMember.NursingHomeEmailAddress))
                NHIemailAddress = objRegisterMember.NursingHomeEmailAddress;

            if (!string.IsNullOrEmpty(objRegisterMember.NursingHomeWebSiteAddress))
                NHIwebAddress = objRegisterMember.NursingHomeWebSiteAddress;

            /* Portal Administrator  */
            if (!string.IsNullOrEmpty(objRegisterMember.AdminFirstName))
                AdmFirstName = objRegisterMember.AdminFirstName.Trim();

            if (!string.IsNullOrEmpty(objRegisterMember.AdminlastName))
                AdmLastName = objRegisterMember.AdminlastName.Trim();

            if (!string.IsNullOrEmpty(objRegisterMember.AdminPhone))
                AdmMibileno = objRegisterMember.AdminPhone;

            if (!string.IsNullOrEmpty(objRegisterMember.AdminEmailAddress))
                AdmEmailAddress = objRegisterMember.AdminEmailAddress;

            /* Registered Provider */
            if (!string.IsNullOrEmpty(objRegisterMember.RegisteredProviderFirstName))
                RegFirstName = objRegisterMember.RegisteredProviderFirstName.Trim();

            if (!string.IsNullOrEmpty(objRegisterMember.RegisteredProviderLastName))
                RegLastName = objRegisterMember.RegisteredProviderLastName.Trim();

            if (!string.IsNullOrEmpty(objRegisterMember.RegisteredProviderPhone))
                RegMobileno = objRegisterMember.RegisteredProviderPhone;

            if (!string.IsNullOrEmpty(objRegisterMember.RegisteredProviderEmailAddress))
                RegEmailAddress = objRegisterMember.RegisteredProviderEmailAddress;

            /* Director of Nursing/Person */
            if (!string.IsNullOrEmpty(objRegisterMember.DirectorFirstName))
                DirFirstName = objRegisterMember.DirectorFirstName.Trim();

            if (!string.IsNullOrEmpty(objRegisterMember.DirectorLastName))
                DirLastName = objRegisterMember.DirectorLastName.Trim();

            if (!string.IsNullOrEmpty(objRegisterMember.DirectorPhone))
                DirMibileno = objRegisterMember.DirectorPhone;

            if (!string.IsNullOrEmpty(objRegisterMember.DirectorEmailAddress))
                DirEmailAddress = objRegisterMember.DirectorEmailAddress;

            /* Accounting/Invoicing  */
            if (!string.IsNullOrEmpty(objRegisterMember.AccountingFirstName))
                AccFirstName = objRegisterMember.AccountingFirstName.Trim();

            if (!string.IsNullOrEmpty(objRegisterMember.AccountingLastName))
                AccLastName = objRegisterMember.AccountingLastName.Trim();

            if (!string.IsNullOrEmpty(objRegisterMember.AccountingPhone))
                AccMobileno = objRegisterMember.AccountingPhone;

            if (!string.IsNullOrEmpty(objRegisterMember.AccountingEmailAddress))
                AccEmailAddress = objRegisterMember.AccountingEmailAddress;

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

            if (objRegisterMember.Vacanciespresent != null)
                Vacanciespresent = objRegisterMember.Vacanciespresent;


            MyNursingHomesController onjNHI = new MyNursingHomesController();
            UserName = onjNHI.GetUserName(objRegisterMember.AdminFirstName.Trim(), objRegisterMember.AdminlastName.Trim());
            Password = MyNursingHomesController.GeneratePassword(8, 4);
            #endregion

            #region Call Method
            iCompanyID = MvcApplication.CreateNHI(0, iGroupCompanyID, objRegisterMember.CompanyName.Trim(), NHIDesc, Vacanciespresent, NHIwebAddress,
             objRegisterMember.HCSCHO, objRegisterMember.NHIRegion, objRegisterMember.NumberOfBeds, Acceptpolicycharter, NHITelphoneID, NHIPhoneNo,
             NHIEmailAddressId, NHIemailAddress, NHIAddrId, NHIAddr1, NHIAddr2, NHIAddr3, NHICity, NHIState, AdmPersId, AdmFirstName, AdmLastName, AdmMobileId,
             AdmMibileno, AdmEmailAddressId, AdmEmailAddress, UserName, Password, RegPersId, RegFirstName, RegLastName, RegMobileId, RegMobileno,
             RegEmailAddressId, RegEmailAddress, DirPersId, DirFirstName, DirLastName, DirMobileId, DirMibileno, DirEmailAddressId,
            DirEmailAddress, AccPersId, AccFirstName, AccLastName, AccMobileId, AccMobileno, AccEmailAddressId, AccEmailAddress,
             AccAddrId, AccAddr1, AccAddr2, AccAddr3, AccCity, AccState);
            #endregion
            //E:RK:21Jan2018
            return iCompanyID;
        }

        public bool CreatePortalLogin(int iCompanyID, ref string sPortalUserName, ref string sPortalPassword, string sAdminEmailAddress, string sAdminPersonID)
        {
            //MvcApplication.LogonWebService();
            bool IsLoginCreated = false;
            try
            {

                string sEmailTemplate = "";
                string sSubject = "";
                string sToEmailAddress = "";

                GetEmailTemplate("PortalLogin", ref sEmailTemplate, ref sSubject);
                BuildEmailBody(iCompanyID, ref sEmailTemplate, ref sToEmailAddress, ref sPortalUserName, ref sPortalPassword, sAdminPersonID);
                SendEmail(sAdminEmailAddress, "other", sEmailTemplate, sSubject, iCompanyID, Convert.ToInt32(sAdminPersonID), 0);//0:Use for GardaVetting Only. 
                IsLoginCreated = true;
            }
            catch (Exception ex)
            {
                IsLoginCreated = false;
                DataAccess.Generatelog("Error In CreatePortalLogin");
                DataAccess.Generatelog("Error Details : " + ex.StackTrace);
            }
            return IsLoginCreated;
        }

        public bool CreateRelatedPerson(int iCompanyID, RegisterMember objRegisterMember, ref int iAdminPersonID)
        {
            //MvcApplication.LogonWebService();
            bool IsPersonCreated = true;
            try
            {
                ewarebase[] CRMBasePerson = new ewarebase[4];
                person newRegisteredProvider = new person();
                person newDirector = new person();
                person newAccounting = new person();
                person newAdmin = new person();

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

                #endregion

                #region Add Portal Admin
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
                #endregion

                CRMBasePerson[0] = newRegisteredProvider;
                CRMBasePerson[1] = newDirector;
                CRMBasePerson[2] = newAccounting;
                CRMBasePerson[3] = newAdmin;

                addresult CRMAddPersonResult = MvcApplication.CRMWebService.add("Person", CRMBasePerson);

                iAdminPersonID = Convert.ToInt32(((Nursing_Homes.CRMWebService.crmid)(CRMAddPersonResult.records[3])).crmid1.ToString());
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
                IsPersonCreated = false;
                DataAccess.Generatelog("Error In CreateRelatedPerson");
                DataAccess.Generatelog("Error Details : " + ex.StackTrace);
            }

            return IsPersonCreated;
        }

        public string BuildEmailBody(int sCompanyID, ref string sEmailTemplate, ref string sToEmailAddress, ref string sPortalUserName, ref string sPortalPassword, string sAdminPersonID)
        {
            //RK:20170321: Update User Name (last name + First character of first name and personid).
            //MvcApplication.LogonWebService();
            string sPersonFullName = "";
            string sUserName = "";
            string sPersonID = "";
            string _sTemplate = "";
            string sCompanyName = "";
            string sLastName = "", sFirstname = "";

            string sNursingHome = "";
            try
            {

                DataSet dsPerson = DataAccess.getDataWithFieldList("Person", " pers_personid = '" + sAdminPersonID + "'", "pers_companyid,pers_personid, pers_firstname, pers_lastname", "personid");
                if (dsPerson.Tables.Count > 0)
                {
                    sLastName = dsPerson.Tables[0].Rows[0]["lastname"].ToString();
                    sFirstname = dsPerson.Tables[0].Rows[0]["firstname"].ToString();

                    //Remove special char if exists.
                    if (sFirstname != "")
                        sFirstname = RemoveSpecialChar(sFirstname);
                    //Remove special char if exists.
                    if (sLastName != "")
                        sLastName = RemoveSpecialChar(sLastName);

                    sPersonFullName = sFirstname + " " + sLastName;

                    sPersonID = dsPerson.Tables[0].Rows[0]["personid"].ToString();
                    sCompanyID = Convert.ToInt32(dsPerson.Tables[0].Rows[0]["companyid"].ToString());

                }

                DataSet dsEmail = DataAccess.getDataWithFieldList("CRMEmailPhoneData", " epd_recordid='" + sAdminPersonID + "' and epd_entityid='13'", "epd_EmailAddress", "epd_EmailAddress");
                if (dsEmail.Tables.Count > 0)
                {
                    //RK:
                    //sUserName = dsEmail.Tables[0].Rows[0]["EmailAddress"].ToString();
                    //sToEmailAddress = sUserName;
                    //RK
                    //sPortalUserName = sUserName;
                    sPortalUserName = sLastName + sFirstname[0] + sPersonID;

                }

                if (string.IsNullOrEmpty(sPortalPassword))
                    sPortalPassword = GeneratePassword(8, 4);

                DataSet dsCompany = DataAccess.getDataWithFieldList("Company", "comp_companyid='" + sCompanyID + "'", "comp_nursinghomename,comp_name,comp_companyid", "");
                if (dsCompany.Tables.Count > 0)
                {
                    sCompanyName = dsCompany.Tables[0].Rows[0]["name"].ToString();
                    sNursingHome = dsCompany.Tables[0].Rows[0]["nursinghomename"].ToString();
                }

                sEmailTemplate = sEmailTemplate.Replace("#PersonName#", sPersonFullName);
                //RK
                //sEmailTemplate = sEmailTemplate.Replace("#username#", sUserName);
                sEmailTemplate = sEmailTemplate.Replace("#username#", sPortalUserName);

                sEmailTemplate = sEmailTemplate.Replace("#password#", sPortalPassword);
                sEmailTemplate = sEmailTemplate.Replace("#CompanyName#", sCompanyName);
                sEmailTemplate = sEmailTemplate.Replace("#NursingHomeName#", sNursingHome);

            }
            catch (Exception ex)
            {

                DataAccess.Generatelog("Error In BuildEmailBody");
                DataAccess.Generatelog("Error Details : " + ex.StackTrace);
            }


            return _sTemplate;
        }

        public string _BuildEmailBody(int sCompanyID, ref string sEmailTemplate, ref int iAdminPersonID)
        {
            //RK:20170321: Update User Name (last name + First character of first name and personid).
            //MvcApplication.LogonWebService();
            string sPersonFullName = "", sUserName = "", _sTemplate = "", sCompanyName = "", sPassword = "", sNursingHome = "";

            try
            {
                string _query = " Select pers_personId,pers_username,pers_password,Pers_FirstName + ' ' +Pers_LastName as FullName, Comp_Name,ISNULL(comp_nursinghomename,'')NHI ";
                //RK:15Feb2018.
                if (iAdminPersonID == 0)
                    _query += " From Person(Nolock) Inner Join Company(Nolock) ON Comp_CompanyId=Pers_CompanyId and pers_role='administrator' ";
                else
                    _query += " From Person(Nolock) Inner Join Company(Nolock) ON Comp_CompanyId=Pers_CompanyId and pers_PersonId=" + iAdminPersonID;

                _query += " Where Comp_CompanyId=" + sCompanyID;

                DataTable dt = MvcApplication.GetDataTable(_query);
                if (dt.Rows.Count > 0)
                {
                    if (!string.IsNullOrEmpty(dt.Rows[0]["FullName"].ToString()))
                        sPersonFullName = dt.Rows[0]["FullName"].ToString();

                    if (!string.IsNullOrEmpty(dt.Rows[0]["pers_username"].ToString()))
                        sUserName = dt.Rows[0]["pers_username"].ToString();

                    if (!string.IsNullOrEmpty(dt.Rows[0]["Comp_Name"].ToString()))
                        sCompanyName = dt.Rows[0]["Comp_Name"].ToString();

                    if (!string.IsNullOrEmpty(dt.Rows[0]["NHI"].ToString()))
                        sNursingHome = dt.Rows[0]["NHI"].ToString();

                    if (!string.IsNullOrEmpty(dt.Rows[0]["pers_password"].ToString()))
                        sPassword = dt.Rows[0]["pers_password"].ToString();

                    if (!string.IsNullOrEmpty(dt.Rows[0]["pers_personId"].ToString()))
                        iAdminPersonID = Convert.ToInt32(dt.Rows[0]["pers_personId"].ToString());
                }

                sEmailTemplate = sEmailTemplate.Replace("#PersonName#", sPersonFullName);
                sEmailTemplate = sEmailTemplate.Replace("#username#", sUserName);
                sEmailTemplate = sEmailTemplate.Replace("#password#", sPassword);
                sEmailTemplate = sEmailTemplate.Replace("#CompanyName#", sCompanyName);
                sEmailTemplate = sEmailTemplate.Replace("#NursingHomeName#", sNursingHome);

                dt.Clear();
            }
            catch (Exception ex)
            {

                DataAccess.Generatelog("Error In BuildEmailBody");
                DataAccess.Generatelog("Error Details : " + ex.StackTrace);
            }


            return _sTemplate;
        }

        public void GetEmailTemplate(string sTemplateName, ref string sTemplate, ref string sSubject)
        {
            //MvcApplication.LogonWebService();
            #region Create Email template

            //SendNotification
            try
            {
                //DataSet dsEmail = DataAccess.getDataWithFieldList("EmailTemplates", " Emte_name = '" + sTemplateName + "' ", "EmTe_Comm_Note,EmTe_Comm_Email", "Comm_Email");
                string _query = "Select EmTe_Comm_Note,EmTe_Comm_Email From EmailTemplates(Nolock) Where Emte_name = '" + sTemplateName + "'";
                DataTable dtTemplate = MvcApplication.GetDataTable(_query);

                if (dtTemplate.Rows.Count > 0)
                {
                    sSubject = dtTemplate.Rows[0]["EmTe_Comm_Note"].ToString();
                    sTemplate = dtTemplate.Rows[0]["EmTe_Comm_Email"].ToString();
                }

                dtTemplate.Clear();
            }
            catch (Exception ex)
            {
                DataAccess.Generatelog("Error In GetEmailTemplate");
                DataAccess.Generatelog("Error Details : " + ex.StackTrace);
            }
            #endregion
        }
        //VS
        public void GetEmailNotification(string sTemplateName, ref string sTemplate, ref string sSubject)
        {
            //MvcApplication.LogonWebService();
            #region Create Email template

            //SendNotification
            try
            {
               // sTemplateName = "AcknowledgeofEmailConfirmation";
               // sTemplateName = "";
                //DataSet dsEmail = DataAccess.getDataWithFieldList("EmailTemplates", " Emte_name = '" + sTemplateName + "' ", "EmTe_Comm_Note,EmTe_Comm_Email", "Comm_Email");
                string _query = "select * From EmailTemplates where emte_name = '" + sTemplateName + "'";
                DataTable dtTemplate = MvcApplication.GetDataTable(_query);

                if (dtTemplate.Rows.Count > 0)
                {
                    sSubject = dtTemplate.Rows[0]["EmTe_Comm_Note"].ToString();
                    sTemplate = dtTemplate.Rows[0]["EmTe_Comm_Email"].ToString();
                }

                dtTemplate.Clear();
            }
            catch (Exception ex)
            {
                DataAccess.Generatelog("Error In GetEmailTemplate");
                DataAccess.Generatelog("Error Details : " + ex.StackTrace);
            }
            #endregion
        }
        //VS
        public bool SendEmail(string sTomailid, string sEmailType, string sTempalteBody, string sMailSubject, int CompanyID, int PersonID, int iVettingId)
        {
            //MvcApplication.LogonWebService();
            bool IsSucess = false;
            try
            {
                DataAccess.Generatelog($"Security Protocol: {ServicePointManager.SecurityProtocol.ToString()}");

                string sPassword = "", sServerName = "", sUserName = "", sFromEmailAddress = "", sUseSecureSMTP = "";
                string iPortNo = "";

                #region Get SMTP Password

                //DataSet dsSMTPDetails = DataAccess.getDataWithFieldList("custom_captions", "capt_family='smtpemail' and capt_familytype ='Tags'", "capt_code, capt_us,capt_uk", "");
                //if (dsSMTPDetails.Tables.Count > 0)
                //    sPassword = dsSMTPDetails.Tables[0].Rows[0]["us"].ToString();                
                sPassword = MvcApplication.GetColumnValue(" Select capt_us From custom_captions(Nolock) Where capt_family='smtpemail' and capt_familytype ='Tags'");
                #endregion

                #region Get Email Credentails
                DataTable dtSMTP = MvcApplication.GetDataTable(" Select parm_name,parm_value From Custom_SysParams(Nolock) Where Parm_Name IN('SMTPServer','SMTPPort','SMTPPassword','SMTPUserName','UseSecureSMTP') Order By Parm_Name asc");

                if (dtSMTP.Rows.Count > 0)
                {
                    iPortNo = dtSMTP.Rows[1]["parm_value"].ToString();
                    sServerName = dtSMTP.Rows[2]["parm_value"].ToString();
                    sUserName = dtSMTP.Rows[3]["parm_value"].ToString();
                    sUseSecureSMTP = dtSMTP.Rows[4]["parm_value"].ToString();

                    if (iPortNo == "")
                        iPortNo = "25";

                }

                //S:RK:27Feb2018:Based on email Type, get From Email Address
                if (sEmailType != "")
                    sFromEmailAddress = MvcApplication.GetColumnValue("Select ISNULL(EmSe_EmailAddress,'')EmSe_EmailAddress from Custom_EmailAddress Where EmSe_Deleted Is null and emse_displayname='" + sEmailType + "'");

                if (sFromEmailAddress == "")
                    sFromEmailAddress = sUserName;
                //E:RK:27Feb2018:Based on email Type, get From Email Address
                #endregion

                MailMessage message = new MailMessage();

                SmtpClient client = new SmtpClient(sServerName);
                client.Port = Convert.ToInt32(iPortNo);
                client.Timeout = 100000;
                client.DeliveryMethod = SmtpDeliveryMethod.Network;
                client.UseDefaultCredentials = false;
                client.Credentials = new NetworkCredential(sUserName, sPassword);
                if(sUseSecureSMTP == "on")
                {
                    client.EnableSsl = true;
                }
                //client.Credentials = new NetworkCredential(sUserName, "Dec2013");

                foreach (var address in sTomailid.Split(new[] { "," }, StringSplitOptions.RemoveEmptyEntries))
                {
                    message.To.Add(address);
                    DataAccess.Generatelog($"Sending Email To: {address}");
                }

                //RK:27Feb2018:Based on email Type, get From Email Address
                //message.From = new MailAddress(sUserName);

                message.From = new MailAddress(sFromEmailAddress);
                message.Subject = sMailSubject;
                message.IsBodyHtml = true;
                message.Body = sTempalteBody;

                DataAccess.Generatelog("Email Constructed - Attempting Send");

                client.Send(message);

                DataAccess.Generatelog("Email Sent Successfully - creating Communication");

                IsSucess = true;

                if (CompanyID != 0 || PersonID != 0 || iVettingId != 0)
                {
                    #region Create Communication
                    try
                    {
                        #region Old Code
                        /*
                        ewarebase[] CRMBaseCommunication = new ewarebase[1];
                        communication objCommunication = new communication();
                        objCommunication.from = sUserName;
                        objCommunication.to = sTomailid;
                        objCommunication.action = "EmailOut";
                        objCommunication.subject = sMailSubject;
                        objCommunication.note = sTempalteBody;//Regex.Replace(sTempalteBody, "<.*?>", String.Empty);
                        objCommunication.email = sTempalteBody;
                        objCommunication.status = "Complete";
                        objCommunication.priority = "Normal";
                        objCommunication.datetime = DateTime.Now;
                        objCommunication.datetimeSpecified = true;
                        objCommunication.type = "Email";
                        objCommunication.companyid = CompanyID;
                        objCommunication.companyidSpecified = true;
                        objCommunication.personid = PersonID;
                        objCommunication.personidSpecified = true;
                        //RK:20170110:S:Use for Garda Vetting Communication.
                        if (iVettingId != 0)
                        {
                            objCommunication.gardavetting = iVettingId;
                            objCommunication.gardavettingSpecified = true;
                        }
                        //RK:20170110:E:Use for Garda Vetting Communication.
                        //iVettingId
                        CRMBaseCommunication[0] = objCommunication;
                        addresult CRMAddPersonResult = MvcApplication.CRMWebService.add("Communication", CRMBaseCommunication);
                        */
                        #endregion

                        #region  New Code
                        //CreateEmailCommunication(string From, string To, string Subject, string Notes, int CompanyId, int PersonId, string VettingId)
                        int CommId = MvcApplication.CreateEmailCommunication(sUserName, sTomailid, sMailSubject, sTempalteBody, CompanyID, PersonID, iVettingId);
                        #endregion
                    }
                    catch (Exception ex)
                    {

                        DataAccess.Generatelog("Error While Createing Communication");
                        DataAccess.Generatelog("Error Details: " + ex.StackTrace);
                    }
                    #endregion
                }

                DataAccess.Generatelog("Communication Created Successfully");

                return IsSucess;
            }
            catch (SmtpException smtpEx)
            {
                DataAccess.Generatelog("SMTP Error In SendEmail");
                DataAccess.Generatelog("SMTP Error Details : " + smtpEx.Message);
                DataAccess.Generatelog("SMTP Error Details : " + smtpEx.StackTrace);
                return IsSucess;
            }
            catch (Exception ex)
            {
                DataAccess.Generatelog("Error In SendEmail");
                DataAccess.Generatelog("Error Details : " + ex.Message);
                DataAccess.Generatelog("Error Details : " + ex.StackTrace);
                return IsSucess;
            }
        }

        public static string GeneratePassword(int length, int complexity)
        {
            //MvcApplication.LogonWebService();
            System.Security.Cryptography.RNGCryptoServiceProvider csp =
            new System.Security.Cryptography.RNGCryptoServiceProvider();
            // Define the possible character classes where complexity defines the number
            // of classes to include in the final output.
            char[][] classes =
            {
                @"abcdefghijklmnopqrstuvwxyz".ToCharArray(),
                @"ABCDEFGHIJKLMNOPQRSTUVWXYZ".ToCharArray(),
                @"0123456789".ToCharArray(),
                @"!#$%&()*+,./:?@[\]^_{|}~".ToCharArray(),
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

        public ActionResult NursingHomeSummary(int companyid)
        {
            // MvcApplication.LogonWebService();
            RegisterMember objMemberDetails = new RegisterMember();


            #region old code
            /*

            #region Eware
            queryentityresult CRMEntityResult;
            ewarebase CRMBase;
            ewarebase[] CRMBase2 = null;
            ewarebase[] CRMBase3 = null;
            ewarebase[] CRMBase4 = null;
            ewarebase[] CRMBase5 = null;
            ewarebaselist CRMCompanyPeople = new ewarebaselist();
            person CRMPerson;
            ewarebaselist CRMCompanyAddresses = new ewarebaselist();
            ewarebaselist CRMCompanyPhone = new ewarebaselist();
            ewarebaselist CRMCompanyEmail = new ewarebaselist();
            address CRMAddress;
            company CRMCompany;
            ewarebaselist CRMPeopleEmail = new ewarebaselist();
            ewarebaselist CRMPeoplePhone = new ewarebaselist();
            ewarebaselist CRMPeopleAddress = new ewarebaselist();
            email CRMEamil;
            phone CRMPhone;
            CRMEntityResult = MvcApplication.CRMWebService.queryentity(companyid, "Company");
            CRMBase = CRMEntityResult.records;
            CRMCompany = (company)CRMBase;
            #endregion

            #region Company data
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
            objMemberDetails.CompanyID = CRMCompany.companyid;
            objMemberDetails.NursingHomeDesc = CRMCompany.nursinghomedescription;
            objMemberDetails.GroupName = CRMCompany.name;
            objMemberDetails.Vacanciespresent = CRMCompany.vacancies;
            objMemberDetails.NumberOfBeds = CRMCompany.registeredbeds;
            objMemberDetails.NursingHomeDesc = CRMCompany.nursinghomedescription;
            objMemberDetails.HCSCHO = CRMCompany.hsecho;
            ViewBag.HCSCHOSelected = CRMCompany.hsecho;
            objMemberDetails.NHIRegion = CRMCompany.nhiregion;
            ViewBag.NHIRegionSelected = CRMCompany.nhiregion;
            objMemberDetails.NursingHomeWebSiteAddress = CRMCompany.website;
            //RK:20170120:S:Once Membershp is paid, does not allow user to update No of beds.            
            ViewBag.CompanyStage = CRMCompany.stage;
            //RK:20170120:E:Once Membershp is paid, does not allow user to update No of beds.

            ViewBag.AllowPayment = CRMCompany.allowpayment;
            //Extract Company Default Address
            #endregion

            #region Address.
            //extract the address records
            CRMCompanyAddresses = CRMCompany.address;
            CRMBase2 = CRMCompanyAddresses.records;

            DataSet dsEmail = DataAccess.getDataWithFieldList("CRMEmailPhoneData", " epd_recordid='" + companyid + "' and epd_entityid='5'", "epd_PhoneFullNumber,epd_EmailAddress,epd_emailid, epd_phoneid", "epd_EmailAddress");
            if (dsEmail.Tables.Count > 0)
            {
                objMemberDetails.NursingHomeTelphoneNo = dsEmail.Tables[0].Rows[0]["PhoneFullNumber"].ToString().Trim();

                if (!string.IsNullOrEmpty(dsEmail.Tables[0].Rows[0]["phoneid"].ToString()))
                    objMemberDetails.iNursingHomePhoneID = Convert.ToInt32(dsEmail.Tables[0].Rows[0]["phoneid"].ToString());

                objMemberDetails.NursingHomeEmailAddress = dsEmail.Tables[0].Rows[0]["EmailAddress"].ToString();

                if (!string.IsNullOrEmpty(dsEmail.Tables[0].Rows[0]["emailid"].ToString()))
                    objMemberDetails.iNursingHomeEmailID = Convert.ToInt32(dsEmail.Tables[0].Rows[0]["emailid"].ToString());
            }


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
                    //GT:RK:20170113:Town Field.
                    objMemberDetails.Town = CRMAddress.city;

                    ViewBag.Country = CRMAddress.country;
                    objMemberDetails.County = CRMAddress.state;
                    ViewBag.County = CRMAddress.state;

                    //labeladdr_address1.Text = CRMAddress.address1;
                    //labeladdr_city.Text = CRMAddress.city;
                    //labeladdr_postcode.Text = CRMAddress.postcode;
                    //labeladdr_country.Text = CRMAddress.country.ToString();
                    //break;
                }
                else
                {
                    if (CRMCompany.partofgroup.ToString().ToLower() != "yes")
                    {
                        objMemberDetails.iDefaultAddressID = CRMAddress.addressid;
                        objMemberDetails.Address1 = CRMAddress.address1;
                        objMemberDetails.Address2 = CRMAddress.address2;
                        objMemberDetails.Address3 = CRMAddress.address3;
                        objMemberDetails.Country = CRMAddress.country;
                        //GT:RK:20170113:Trading Name Field.
                        objMemberDetails.Town = CRMAddress.city;

                        ViewBag.Country = CRMAddress.country;
                        objMemberDetails.County = CRMAddress.state;
                        ViewBag.County = CRMAddress.state;
                    }

                    //objMemberDetails.iNursingHomeAddressID = CRMAddress.addressid;
                    //objMemberDetails.NursingHomesAddress1 = CRMAddress.address1;
                    //objMemberDetails.NursingHomesAddress2 = CRMAddress.address2;
                    //objMemberDetails.NursingHomesAddress3 = CRMAddress.address3;
                    //objMemberDetails.NursingHomeCounty = CRMAddress.state;
                    //ViewBag.NursingHomeCounty = CRMAddress.state;
                }
            }

            #endregion

            #region Person and Phone
            //extract the person records
            CRMCompanyPeople = CRMCompany.people;
            CRMBase2 = CRMCompanyPeople.records;


            for (int intCount = 0; intCount < CRMBase2.Length; intCount++)
            {
                CRMPerson = (person)CRMBase2[intCount];


                if (CRMPerson.email != null)
                {
                    CRMPeopleEmail = CRMPerson.email;
                    CRMBase3 = CRMPeopleEmail.records;
                }


                if (CRMPerson.phone != null)
                {
                    CRMPeoplePhone = CRMPerson.phone;
                    CRMBase4 = CRMPeoplePhone.records;
                }



                if (CRMPerson.address != null)
                {
                    CRMPeopleAddress = CRMPerson.address;
                    CRMBase5 = CRMPeopleAddress.records;
                }


                if (CRMPerson.personid == CRMCompany.primarypersonid)
                {
                    #region Default Person / Owner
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
                            objMemberDetails.iDefaultEmailID = CRMEamil.emailid;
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
                    #endregion
                }
                else
                {
                    if (CRMPerson.role.ToLower() == "director of nursing")
                    {
                        #region Director Person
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
                        #endregion
                    }
                    else if (CRMPerson.role.ToLower() == "accounting/invoicing")
                    {
                        #region Account User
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
                                objMemberDetails.AccountingAddress1 = CRMAddress.address1;
                                objMemberDetails.AccountingAddress2 = CRMAddress.address2;
                                objMemberDetails.AccountingAddress3 = CRMAddress.address3;
                                objMemberDetails.AccountingCounty = CRMAddress.state;
                                //GT:RK:20170113:Accounting Town Field.
                                objMemberDetails.AccountingTown = CRMAddress.city;
                                ViewBag.AccountingCounty = CRMAddress.state;
                                objMemberDetails.iAccountAddressID = CRMAddress.addressid;
                            }
                        }
                        #endregion
                    }
                    else if (CRMPerson.role.ToLower() == "registered provider")
                    {
                        #region Registered Provider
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
                        #endregion
                    }
                    else if (CRMPerson.role.ToLower() == "portal administrator" || CRMPerson.role.ToLower() == "administrator")
                    {
                        objMemberDetails.AdminFirstName = CRMPerson.firstname;
                        objMemberDetails.AdminlastName = CRMPerson.lastname;
                        objMemberDetails.iAdminID = CRMPerson.personid;
                        if (CRMBase3 != null)
                        {
                            for (int intCount1 = 0; intCount1 < CRMBase3.Length; intCount1++)
                            {
                                CRMEamil = (email)CRMBase3[intCount1];
                                objMemberDetails.AdminEmailAddress = CRMEamil.emailaddress;
                                objMemberDetails.iAdminEmailID = CRMEamil.emailid;
                            }
                        }
                        if (CRMBase4 != null)
                        {
                            for (int intCount2 = 0; intCount2 < CRMBase4.Length; intCount2++)
                            {
                                CRMPhone = (phone)CRMBase4[intCount2];
                                objMemberDetails.AdminPhone = CRMPhone.number;
                                objMemberDetails.iAdminPhoneID = CRMPhone.phoneid;
                            }
                        }
                    }
                }

            }

            #endregion


            */
            #endregion
            //ToDO:Rk:23Jan
            DataSet dsNHI = MvcApplication.Sp_GetNursingHomeSummary(Convert.ToInt32(companyid));
            int DefaultPersonId = 0, DefaultAddressId = 0;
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
                    if (!string.IsNullOrEmpty(dsNHI.Tables[0].Rows[0]["Comp_PrimaryPersonId"].ToString()))
                        DefaultPersonId = Convert.ToInt32(dsNHI.Tables[0].Rows[0]["Comp_PrimaryPersonId"].ToString());

                    DefaultAddressId = Convert.ToInt32(dsNHI.Tables[0].Rows[0]["Comp_PrimaryAddressId"].ToString());

                    objMemberDetails.CompanyName = dsNHI.Tables[0].Rows[0]["Comp_nursinghomename"].ToString();
                    objMemberDetails.GroupName = dsNHI.Tables[0].Rows[0]["Comp_name"].ToString();
                    objMemberDetails.TradingName = dsNHI.Tables[0].Rows[0]["comp_tradingName"].ToString();

                    if (dsNHI.Tables[0].Rows[0]["Comp_vacancies"].ToString().ToLower()=="n")
                        objMemberDetails.Vacanciespresent = "No";

                    if (dsNHI.Tables[0].Rows[0]["Comp_vacancies"].ToString().ToLower() == "y")
                        objMemberDetails.Vacanciespresent = "Yes";   
                    
                    objMemberDetails.NumberOfBeds = Convert.ToInt32(dsNHI.Tables[0].Rows[0]["Comp_registeredbeds"].ToString());
                    objMemberDetails.NursingHomeDesc = dsNHI.Tables[0].Rows[0]["Comp_nursinghomedescription"].ToString();
                    objMemberDetails.HCSCHO = dsNHI.Tables[0].Rows[0]["Comp_hsecho"].ToString();
                  
                    objMemberDetails.NHIRegion = dsNHI.Tables[0].Rows[0]["Comp_nhiregion"].ToString();
                    objMemberDetails.NursingHomeWebSiteAddress = dsNHI.Tables[0].Rows[0]["Comp_website"].ToString();
                    //ViewBag
                    ViewBag.HCSCHOSelected = Convert.ToString(dsNHI.Tables[0].Rows[0]["Comp_hsecho"]);
                    ViewBag.NHIRegionSelected = Convert.ToString(dsNHI.Tables[0].Rows[0]["Comp_nhiregion"]);
                    ViewBag.CompanyStage = Convert.ToString(dsNHI.Tables[0].Rows[0]["Comp_stage"]);

                    //Company Email
                    objMemberDetails.iNursingHomeEmailID = Convert.ToInt32(dsNHI.Tables[0].Rows[0]["Emai_EmailId"].ToString());
                    objMemberDetails.NursingHomeEmailAddress = dsNHI.Tables[0].Rows[0]["Emai_EmailAddress"].ToString();
                    //VS
                    objMemberDetails.GNVBReg = dsNHI.Tables[0].Rows[0]["comp_gnvbreg"].ToString();
                    //VS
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
                            if (PersId == DefaultPersonId) //Role: Owner 
                            {
                                objMemberDetails.iDefaultPersonID = PersId;
                                objMemberDetails.Person1FirstName = dsNHI.Tables[1].Rows[i]["Pers_FirstName"].ToString();
                                objMemberDetails.Person1LastName = dsNHI.Tables[1].Rows[i]["Pers_LastName"].ToString();
                                objMemberDetails.Person1Title = dsNHI.Tables[1].Rows[i]["Pers_Title"].ToString();

                                objMemberDetails.iDefaultPhoneID = Convert.ToInt32(dsNHI.Tables[1].Rows[i]["Phon_PhoneId"].ToString());
                                objMemberDetails.Person1MobileNo = dsNHI.Tables[1].Rows[i]["Phon_Number"].ToString();
                                objMemberDetails.iDirectorEmailID = Convert.ToInt32(dsNHI.Tables[1].Rows[i]["Emai_EmailId"].ToString());
                                objMemberDetails.Person1EmailAddress = dsNHI.Tables[1].Rows[i]["Emai_EmailAddress"].ToString();
                                //VS
                             //   objMemberDetails.GNVBReg = dsNHI.Tables[1].Rows[i]["Comp_Gnvbreg"].ToString();
                                //VS
                            }
                            else if (persRole.ToLower() == "administrator")
                            {
                                objMemberDetails.iAdminID = PersId;
                                objMemberDetails.AdminFirstName = dsNHI.Tables[1].Rows[i]["Pers_FirstName"].ToString();
                                objMemberDetails.AdminlastName = dsNHI.Tables[1].Rows[i]["Pers_LastName"].ToString();

                                objMemberDetails.iAdminPhoneID = Convert.ToInt32(dsNHI.Tables[1].Rows[i]["Phon_PhoneId"].ToString());
                                objMemberDetails.AdminPhone = dsNHI.Tables[1].Rows[i]["Phon_Number"].ToString();
                                objMemberDetails.iAdminEmailID = Convert.ToInt32(dsNHI.Tables[1].Rows[i]["Emai_EmailId"].ToString());
                                objMemberDetails.AdminEmailAddress = dsNHI.Tables[1].Rows[i]["Emai_EmailAddress"].ToString();
                            }
                            else if (persRole.ToLower() == "provider") //Register
                            {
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
                                objMemberDetails.iDirectorID = PersId;
                                objMemberDetails.DirectorFirstName = dsNHI.Tables[1].Rows[i]["Pers_FirstName"].ToString();
                                objMemberDetails.DirectorLastName = dsNHI.Tables[1].Rows[i]["Pers_LastName"].ToString();

                                objMemberDetails.iDefaultPhoneID = Convert.ToInt32(dsNHI.Tables[1].Rows[i]["Phon_PhoneId"].ToString());
                                objMemberDetails.DirectorPhone = dsNHI.Tables[1].Rows[i]["Phon_Number"].ToString();
                                objMemberDetails.iDirectorEmailID = Convert.ToInt32(dsNHI.Tables[1].Rows[i]["Emai_EmailId"].ToString());
                                objMemberDetails.DirectorEmailAddress = dsNHI.Tables[1].Rows[i]["Emai_EmailAddress"].ToString();
                            }
                            else if (persRole.ToLower() == "accounting")
                            {
                                objMemberDetails.iAccountID = PersId;
                                objMemberDetails.AccountingFirstName = dsNHI.Tables[1].Rows[i]["Pers_FirstName"].ToString();
                                objMemberDetails.AccountingLastName = dsNHI.Tables[1].Rows[i]["Pers_LastName"].ToString();

                                objMemberDetails.iAccountPhoneID = Convert.ToInt32(dsNHI.Tables[1].Rows[i]["Phon_PhoneId"].ToString());
                                objMemberDetails.AccountingPhone = dsNHI.Tables[1].Rows[i]["Phon_Number"].ToString();
                                objMemberDetails.iAccountEmailID = Convert.ToInt32(dsNHI.Tables[1].Rows[i]["Emai_EmailId"].ToString());
                                objMemberDetails.AccountingEmailAddress = dsNHI.Tables[1].Rows[i]["Emai_EmailAddress"].ToString();
                            }

                        persRole = "";
                    }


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

                            //Company Address
                            objMemberDetails.iAccountAddressID = AddressId;
                            objMemberDetails.AccountingAddress1 = dsNHI.Tables[2].Rows[i]["Addr_Address1"].ToString();
                            objMemberDetails.AccountingAddress2 = dsNHI.Tables[2].Rows[i]["Addr_Address2"].ToString();
                            objMemberDetails.AccountingAddress3 = dsNHI.Tables[2].Rows[i]["Addr_Address3"].ToString();
                            objMemberDetails.AccountingCounty = dsNHI.Tables[2].Rows[i]["Addr_State"].ToString();
                            objMemberDetails.AccountingTown = dsNHI.Tables[2].Rows[i]["Addr_City"].ToString();
                            ViewBag.AccountingCounty = Convert.ToString(dsNHI.Tables[2].Rows[i]["Addr_State"]);
                        }

                    }

                    #endregion
                }

            }

            dsNHI.Clear();

            return View(objMemberDetails);
        }

        [HttpPost]
        public ActionResult NursingHomeSummary(int companyid, RegisterMember objRegMember)
        {
            int iGroupCompanyID = 0;
            bool IsGroupCompany = false;
            bool IsPaymentByGroup = false;
            string _Comp_Stage = "";

            //RK:24Oct2017            
            this.ModelState.Remove("InvoicingByGroup");
            this.ModelState.Remove("PartOfGroup");
            this.ModelState.Remove("GroupName");

            if (ModelState.IsValid)
            {
                //MvcApplication.LogonWebService();
                MyAccountController objMyAccount = new MyAccountController();
                objMyAccount.UpdateCompany(objRegMember);

                //DataSet ds = DataAccess.getDataWithFieldList("Company", "comp_companyid='" + companyid + "'", "comp_groupcompany,comp_name,comp_stage,comp_isgroupcompany,comp_companyid,comp_InvoiceByGroup,comp_nursinghomename", "");

                string _Query = "Select  comp_groupcompany,comp_name,comp_stage,comp_isgroupcompany,comp_companyid,comp_InvoiceByGroup,comp_nursinghomename From Company(Nolock) Where comp_companyid=" + companyid;
                DataTable dtComp = MvcApplication.GetDataTable(_Query);

                if (dtComp.Rows.Count > 0)
                {

                    if (!String.IsNullOrEmpty(dtComp.Rows[0]["comp_stage"].ToString()))
                        _Comp_Stage = dtComp.Rows[0]["comp_stage"].ToString();

                    if (!String.IsNullOrEmpty(dtComp.Rows[0]["comp_isgroupcompany"].ToString()))
                    {
                        #region Login For Group Company
                        Session["comp_GroupCompany"] = dtComp.Rows[0]["comp_isgroupcompany"].ToString();
                        companyid = Convert.ToInt32(dtComp.Rows[0]["comp_companyid"].ToString());

                        IsGroupCompany = true;

                        if (!String.IsNullOrEmpty(dtComp.Rows[0]["comp_InvoiceByGroup"].ToString()))
                            if (dtComp.Rows[0]["comp_InvoiceByGroup"].ToString().ToLower() == "y") //group
                                IsPaymentByGroup = true;

                        #endregion
                    }
                    else
                    {
                        #region Nursing Home Part Of Group

                        if (!string.IsNullOrEmpty(dtComp.Rows[0]["comp_groupcompany"].ToString()))
                            iGroupCompanyID = Convert.ToInt32(dtComp.Rows[0]["comp_groupcompany"].ToString());

                        if (iGroupCompanyID > 0)
                        {
                            //DataSet dsGroupName = DataAccess.getDataWithFieldList("company", "comp_companyid='" + Session["companyid"] + "'", "comp_InvoiceByGroup,comp_companyid,comp_name,comp_nursinghomename", "");
                            DataTable dtGroupName = MvcApplication.GetDataTable("Select comp_InvoiceByGroup,comp_companyid,comp_name,comp_nursinghomename From Company(Nolock) Where comp_companyid='" + Session["companyid"] + "'");

                            if (dtGroupName.Rows.Count > 0)
                            {

                                if (!String.IsNullOrEmpty(dtGroupName.Rows[0]["comp_InvoiceByGroup"].ToString()))
                                {
                                    if (dtGroupName.Rows[0]["comp_InvoiceByGroup"].ToString().ToLower() == "y") //group
                                        IsPaymentByGroup = true;

                                    //RK:20170117:S:Set Session for Group With NH.
                                    Session["NursingHomeName"] = Convert.ToString(dtGroupName.Rows[0]["comp_nursinghomename"]);
                                    //RK:20170117:E:Set Session for Group With NH.
                                }
                            }
                            dtGroupName.Clear();
                        }

                        #endregion
                    }

                    dtComp.Clear();

                }

                try
                {
                    HomeController objHome = new HomeController();
                    //RK:20170120:ToDO
                    //double dAmount = objHome.CalculateMembershipAmount(true, IsPaymentByGroup, iGroupCompanyID);
                    double dAmount = objHome._CalculateMembershipAmount(true, IsPaymentByGroup, iGroupCompanyID);

                    if (dAmount != 0)
                        Session["Status"] = "Payment is Pending - Membership Fee = € " + " " + Convert.ToString(dAmount);
                    //if (dAmount!=0)
                    //Session["Status"] = "Payment is Pending - Membership Fee = € " + " " + objHome.CalculateMembershipAmount(true, IsPaymentByGroup, iGroupCompanyID);
                    //RK:20170120:ToDO
                }
                catch (Exception ex)
                {
                    return RedirectToAction("Dashboard", "Dashboard", new { companyid = Session["companyid"].ToString(), personid = Session["personid"].ToString() });
                }

                TempData["UpdtStatus"] = "Record updated successfully.";
                return RedirectToAction("Dashboard", "Dashboard", new { companyid = Session["companyid"].ToString(), personid = Session["personid"].ToString() });
            }
            else
            {
                return View(objRegMember);
            }
        }

        /// <summary>
        /// Remove special character from string
        /// </summary>
        /// <param name="_str"></param>
        /// <returns></returns>
        public string RemoveSpecialChar(string _str)
        {
            string _sReturn = "";
            try
            {
                _sReturn = Regex.Replace(_str, "[^0-9A-Za-z]+", "");
            }
            catch (Exception)
            {

                throw;
            }
            return _sReturn;
        }

        /// <summary>
        /// Create standard User Name.
        /// </summary>
        /// <param name="PersId"></param>
        /// <param name="FirstName"></param>
        /// <param name="LastName"></param>
        /// <returns></returns>
        public string CreateUserName(int PersId, string FirstName, string LastName)
        {
            string _UserName = "";
            try
            {
                string sLastName = "", sFirstname = "";

                if (PersId > 0)
                {
                    #region Get Person Details
                    DataSet dsPerson = DataAccess.getDataWithFieldList("Person", " pers_personid = '" + PersId + "'", "pers_companyid,pers_personid, pers_firstname, pers_lastname", "personid");
                    if (dsPerson.Tables.Count > 0)
                    {
                        sLastName = dsPerson.Tables[0].Rows[0]["lastname"].ToString();
                        sFirstname = dsPerson.Tables[0].Rows[0]["firstname"].ToString();

                        //Remove special char if exists.
                        if (sFirstname != "")
                            sFirstname = RemoveSpecialChar(sFirstname);
                        //Remove special char if exists.
                        if (sLastName != "")
                            sLastName = RemoveSpecialChar(sLastName);
                    }
                    #endregion
                }
                else
                {
                    sLastName = RemoveSpecialChar(LastName);
                    sFirstname = RemoveSpecialChar(FirstName);
                }

                _UserName = sLastName + sFirstname[0] + PersId;

            }
            catch (Exception)
            {

                throw;
            }
            return _UserName;
        }
        public string GetUserName(string FirstName, string LastName)
        {
            string _UserName = "";
            try
            {
                _UserName = RemoveSpecialChar(LastName) + RemoveSpecialChar(FirstName)[0];
                //add person Id 
            }
            catch (Exception)
            {

                throw;
            }
            return _UserName;
        }

        //ToDo
        /// <summary>
        /// Create New Person
        /// </summary>
        /// <param name="_Entity"></param>
        /// <returns></returns>        
        //public int CreateNewPerson(string _Entity)
        //{
        //    int _PersId = 0;
        //    ewarebase[] CRMBase = new ewarebase[1];
        //    crmid newRecordID = new crmid();
        //    person objPerson = new person();

        //    try
        //    {

        //    }
        //    catch (Exception)
        //    {
        //        throw;
        //    }
        //    return _PersId;
        //}
    }
}
