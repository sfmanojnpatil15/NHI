/*********************************************************************** 
* Filename: Sage Payment Process 
* Original Author: RK
* File Creation Date: 01/03/2017
* Development Group: CRM Global
* Description: Sage Payment Process
* Modification History: 
   	* Date 			Developer 			Action          Description
	* 01/04/2017	RK		            Modification    Add New View to get Person Details.	
************************************************************************/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Hosting;
using System.Web.Mvc;
using System.Data;
using GT.SagePay;
using GT.SagePay.Request;
using GT.SagePay.Request.Payment;
using System.Net;

namespace Nursing_Homes.Repository
{
    public class SagePayProcess
    {
        public DataTable SagepPayProcessData(string CardType, string CardHolderName, string CardNumber, string CVV, string Description, string ExpiryDate, string FirstName, string LastName, string Address, string City, string State, string Country, string PostCode, double ListPrice)
        {
            #region Payment Headers.
            DataTable dtReturn = new DataTable();
            DataRow dr = dtReturn.NewRow();

            dtReturn.Columns.Add(new DataColumn("PaymentStatus", typeof(string)));
            dtReturn.Columns.Add(new DataColumn("StatusDetail", typeof(string)));
            dtReturn.Columns.Add(new DataColumn("TransactionKey", typeof(string)));
            dtReturn.Columns.Add(new DataColumn("SecurityKey", typeof(string)));
            dtReturn.Columns.Add(new DataColumn("VendorTxCode", typeof(string)));
            dtReturn.Columns.Add(new DataColumn("TxAuthNo", typeof(string)));
            #endregion

            try
            {
                // Place this line at the start of your application (e.g., Global.asax or Main)
                System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;
                //ToDo Payment Process
                #region SagePay Transaction Request.

                var _request = SagePayFactory.Payment.Fetch(); // Load default type

                //PIBHO -14MAY2018 - CHANGE SAGE PAY TO LIVE URL 
                string strSagePayProviderType = System.Configuration.ConfigurationManager.AppSettings["SagePayProviderType"];
                if (strSagePayProviderType.ToLower() == "test")
                    _request = SagePayFactory.Payment.Fetch(ProviderTypes.Test); // Load live type
                else
                    _request = SagePayFactory.Payment.Fetch(ProviderTypes.Live); // Load live type

                //PIBHO -14MAY2018 - CHANGE SAGE PAY TO LIVE URL
                _request.Transaction = new PaymentRequest(); // You may want to populate the transaction
                
                _request.Transaction.Amount = Convert.ToDecimal(ListPrice);
                _request.Transaction.CardHolderName = CardHolderName;
                _request.Transaction.CardNumber = CardNumber;
                _request.Transaction.CardType = (CardType)Enum.Parse(typeof(CardType), CardType);
                _request.Transaction.CV2 = CVV;
                _request.Transaction.Description = Description = Description.Replace("–", " - "); //&#45;
                _request.Transaction.ExpiryDate = ExpiryDate;
                _request.Transaction.VendorTxCode = Guid.NewGuid().ToString();
                _request.Transaction.Currency = Currency.EUR; //RK:20170202:Added currency 

                TransactionAddress oDelivery = new TransactionAddress();
                if (Country == "UK")
                    Country = "GB";  //Great Britain.

                oDelivery.Firstnames = FirstName;
                oDelivery.Surname = LastName;
                oDelivery.Address1 = Address;
                oDelivery.City = City;
                oDelivery.Country = Country;
                oDelivery.PostCode = PostCode;
                oDelivery.State = State;

                _request.Transaction.Delivery = oDelivery;
                _request.Transaction.Billing = oDelivery;
                _request.Transaction.TxType = PaymentRequest.PaymentType.Payment;


                //PIBHO - 27NOV2017 Get the error messages- B
                _request.Validate(); // Non validated transactions will throw on send.
                List<ValidationError> oError = _request.Validate(); // Non validated transactions will throw on send.
                #endregion

                #region SagePay Response old.
                //var response = _request.Send();
                //    //Add Response for future use. 
                //    dr["PaymentStatus"] = Convert.ToString(response.Status);
                //    dr["StatusDetail"] = Convert.ToString(response.StatusDetail);
                //    dr["TransactionKey"] = Convert.ToString(response.VPSTxId);
                //    dr["SecurityKey"] = Convert.ToString(response.SecurityKey);
                //    dr["VendorTxCode"] = Convert.ToString(_request.Transaction.VendorTxCode);
                //    dr["TxAuthNo"] = Convert.ToString(response.TxAuthNo);
                #endregion

                #region SagePay Response.
                if (oError.Count == 0)
                {

                    //RK:30Jan2018:Added Service Protocol for TLS 1.2
                    ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;
                    var response = _request.Send();
                    //Add Response for future use. 
                    dr["PaymentStatus"] = Convert.ToString(response.Status);
                    dr["StatusDetail"] = Convert.ToString(response.StatusDetail);
                    dr["TransactionKey"] = Convert.ToString(response.VPSTxId);
                    dr["SecurityKey"] = Convert.ToString(response.SecurityKey);
                    dr["VendorTxCode"] = Convert.ToString(_request.Transaction.VendorTxCode);
                    dr["TxAuthNo"] = Convert.ToString(response.TxAuthNo);

                    dtReturn.Rows.Add(dr);
                }
                else
                {
                    string strFieldCaption = "";
                    string strErrorMsg = "";
                    string strReturnMsg = "";

                    for (int i = 0; i < oError.Count; i++)
                    {
                        strFieldCaption = getFieldCaption(oError[i].Field.ToString());
                        strErrorMsg = oError[i].Message.ToString();
                        strReturnMsg += "<div>" + strFieldCaption + " : " + strErrorMsg + "</div>";
                    }

                    dr["PaymentStatus"] = "invalid";
                    dr["StatusDetail"] = strReturnMsg;
                    dr["TransactionKey"] = "";
                    dr["VendorTxCode"] = "";
                    dr["TxAuthNo"] = "";
                    dtReturn.Rows.Add(dr);
                }
                #endregion
                //PIBHO - 27NOV2017 Get the error messages - E
            }
            catch (Exception ex)
            {
                dr["PaymentStatus"] = "invalid";
                dr["StatusDetail"] = ex.Message;
                dr["TransactionKey"] = "";
                dr["SecurityKey"] = "";
                dr["VendorTxCode"] = "";
                dr["TxAuthNo"] = "";
                dtReturn.Rows.Add(dr);
            }

            return dtReturn;
        }

        private string getFieldCaption(string pmFieldName)
        {
            string strFieldCaption = "";
            try
            {

                switch (pmFieldName)
                {
                    case "CardNumber":
                        strFieldCaption = "Card Number";
                        break;
                    case "CV2":
                        strFieldCaption = "Card Verification Value";
                        break;
                    case "ExpiryDate":
                        strFieldCaption = "Expiry Date";
                        break;
                    case "CardType":
                        strFieldCaption = "Card Type";
                        break;

                    default:
                        strFieldCaption = pmFieldName;
                        break;
                }

            }
            catch (Exception ex)
            {

                throw;
            }

            return strFieldCaption;

        }
    }
}