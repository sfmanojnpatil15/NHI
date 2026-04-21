/*********************************************************************** 
* Filename: ClientFunc.js 
* Original Author: Abhijeet 
* File Creation Date: 2016
* Development Group: CRM Global
* Description: Event handling, animating, and Ajax interactions.
* Modification History: 
   	* Date 			Developer 			Action 			Description
	* 10/01/2017 	Rakesh Kadav 		Modification	Add new functions for payment module														 
************************************************************************/

function ValidateSignUpForm() {
    var IsValid = true;
    var sErrorMsg = "";

    var IsGroup = $("#PartOfGroup").val();
    if ($("#AdminFirstName").length > 0) {
        var sAdminFirstName = $("#AdminFirstName").val();
        if (sAdminFirstName == "") {
            sErrorMsg += "Please Select Admin First Name\n";
            IsValid = false
        }
    }


    if ($("#AdminlastName").length > 0) {
        var sAdminlastName = $("#AdminlastName").val();
        if (sAdminlastName == "") {
            sErrorMsg += "Please Enter Admin last Name\n";
            IsValid = false;
        }
    }


    if ($("#AdminEmailAddress").length > 0) {
        var sAdminEmailAddress = $("#AdminEmailAddress").val();
        if (sAdminEmailAddress == "") {
            sErrorMsg += "Please Enter Admin Email Address\n";
            IsValid = false;
        }
        else {
            if (!isValidEmailAddress(sAdminEmailAddress)) {
                sErrorMsg += "Please Enter Valid Admin Email Address\n";
                IsValid = false;
            }
        }
    }


    if (IsGroup == "") {
        alert('Please Select Group First');
        return false;
    }
    else if (IsGroup == "1") {

        if ($("#GroupName").length > 0) {
            var sGroupName = $("#GroupName").val();
            if (sGroupName == "") {
                sErrorMsg += "Please Enter Group Name\n";
                IsValid = false;
            }
        }


        if ($("#InvoicingByGroup").length > 0) {
            var sInVoicingMethod = $("#InvoicingByGroup").val();
            if (sInVoicingMethod == "") {
                sErrorMsg += "Please Select Invoicing By Group\n";
                IsValid = false;
            }
        }


        if ($("#Address1").length > 0) {
            var sAddress1 = $("#Address1").val();
            if (sAddress1 == "") {
                sErrorMsg += "Please Enter Address 1\n";
                IsValid = false;
            }
        }


        if ($("#Person1FirstName").length > 0) {
            var sPerson1FirstName = $("#Person1FirstName").val();
            if (sPerson1FirstName == "") {
                sErrorMsg += "Please Enter First Name\n";
                IsValid = false;
            }
        }


        if ($("#Person1LastName").length > 0) {
            var sPerson1LastName = $("#Person1LastName").val();
            if (sPerson1LastName == "") {
                sErrorMsg += "Please Enter Last Name\n";
                IsValid = false;
            }
        }


        if ($("#Person1EmailAddress").length > 0) {
            var sPerson1EmailAddress = $("#Person1EmailAddress").val();
            if (sPerson1EmailAddress == "") {
                sErrorMsg += "Please Enter Owner Email Address\n";
                IsValid = false;
            }
            else {
                if (!isValidEmailAddress(sPerson1EmailAddress)) {
                    sErrorMsg += "Please Enter Valid Owner Email Address\n";
                    IsValid = false;
                }
            }
        }

        if ($("#TermsAndCondition").length > 0) {

            if (!$("#TermsAndCondition").is(':checked')) {
                sErrorMsg += "Please Accept Terms and Conditions\n";
                IsValid = false;
            }
        }

    }
    else if (IsGroup == "0") {
        if ($("#Address1").length > 0) {
            var sAddress1 = $("#Address1").val();
            if (sAddress1 == "") {
                sErrorMsg += "Please Enter Address 1\n";
                IsValid = false;
            }
        }


        if ($("#Person1FirstName").length > 0) {
            var sPerson1FirstName = $("#Person1FirstName").val();
            if (sPerson1FirstName == "") {
                sErrorMsg += "Please Enter First Name\n";
                IsValid = false;
            }
        }


        if ($("#Person1LastName").length > 0) {
            var sPerson1LastName = $("#Person1LastName").val();
            if (sPerson1LastName == "") {
                sErrorMsg += "Please Enter Last Name\n";
                IsValid = false;
            }
        }


        if ($("#Person1EmailAddress").length > 0) {
            var sPerson1EmailAddress = $("#Person1EmailAddress").val();
            if (sPerson1EmailAddress == "") {
                sErrorMsg += "Please Enter Owner Email Address\n";
                IsValid = false;
            }
            else {
                if (!isValidEmailAddress(sPerson1EmailAddress)) {
                    sErrorMsg += "Please Enter Owner Valid Email Address\n";
                    IsValid = false;
                }
            }
        }

        if ($("#TermsAndCondition").length > 0) {

            if (!$("#TermsAndCondition").is(':checked')) {
                sErrorMsg += "Please Accept Terms and Conditions\n";
                IsValid = false;
            }
        }


        if ($("#CompanyName").length > 0) {
            var sCompanyName = $("#CompanyName").val();
            if (sCompanyName == "") {
                sErrorMsg += "Please Enter Nursing Home Name\n";
                IsValid = false;
            }
        }


        if ($("#NursingHomesAddress1").length > 0) {
            var sNursingHomesAddress1 = $("#NursingHomesAddress1").val();
            if (sNursingHomesAddress1 == "") {
                sErrorMsg += "Please Enter Nursing Home Address1\n";
                IsValid = false;
            }

        }

        //RK:S:24Oct2017:Added validation for Reg bed.
        if ($("#NumberOfBeds")) {
            var _NoOfBeds = 0;
            _NoOfBeds = $("#NumberOfBeds").val();

            if (_NoOfBeds == "") _NoOfBeds = 0;

            _NoOfBeds = parseInt(_NoOfBeds, 10);
            if (_NoOfBeds < 10 || _NoOfBeds > 300) {
                sErrorMsg += "Please Enter Valid Number Of Beds(Range Between 10 to 300).\n";
                IsValid = false;
            }
        }
        //RK:E:24Oct2017:Added validation for Reg bed.

        if ($("#RegisteredProviderFirstName").length > 0) {
            var sRegisteredProviderFirstName = $("#RegisteredProviderFirstName").val();
            if (sRegisteredProviderFirstName == "") {
                sErrorMsg += "Please Enter Registered Provider First Name\n";
                IsValid = false;
            }
        }


        if ($("#RegisteredProviderLastName").length > 0) {
            var sRegisteredProviderLastName = $("#RegisteredProviderLastName").val();
            if (sRegisteredProviderLastName == "") {
                sErrorMsg += "Please Enter Registered Provider Last Name\n";
                IsValid = false;
            }
        }


        if ($("#DirectorFirstName").length > 0) {
            var sDirectorFirstName = $("#DirectorFirstName").val();
            if (sDirectorFirstName == "") {
                sErrorMsg += "Please Enter Director First Name\n";
                IsValid = false;
            }
        }


        if ($("#DirectorLastName").length > 0) {
            var sDirectorLastName = $("#DirectorLastName").val();
            if (sDirectorLastName == "") {
                sErrorMsg += "Please Enter Director Last Name\n";
                IsValid = false;
            }
        }


        if ($("#AccountingFirstName").length > 0) {
            var sAccountingFirstName = $("#AccountingFirstName").val();
            if (sAccountingFirstName == "") {
                sErrorMsg += "Please Enter Accounting First Name\n";
                IsValid = false;
            }
        }


        if ($("#AccountingLastName").length > 0) {
            var sAccountingLastName = $("#AccountingLastName").val();
            if (sAccountingLastName == "") {
                sErrorMsg += "Please Enter Accounting Last Name\n";
                IsValid = false;
            }
        }


        if ($("#AccountingAddress1").length > 0) {
            var sAccountingAddress1 = $("#AccountingAddress1").val();
            if (sAccountingAddress1 == "") {
                sErrorMsg += "Please Enter Accounting Address1\n";
                IsValid = false;
            }

        }

        if ($("#NursingHomeWebSiteAddress").length > 0) {
            var NursingHomeWebSiteAddress = $("#NursingHomeWebSiteAddress").val();
            if (NursingHomeWebSiteAddress != "") {
                if (ValidateURL(NursingHomeWebSiteAddress) == false) {
                    sErrorMsg += "Please Enter Correct Website URL\n";
                    IsValid = false;
                }
            }
        }


        if ($("#NursingHomeEmailAddress").length > 0) {
            var NursingHomeEmailAddress = $("#NursingHomeEmailAddress").val();
            /*
            if (NursingHomeEmailAddress != "") {
                if (isValidEmailAddress(NursingHomeEmailAddress) == false) {
                    sErrorMsg += "Please Enter Valid Nursing Home Email Address\n";
                    IsValid = false;
                }
            }
            */
            if (NursingHomeEmailAddress == "") {
                sErrorMsg += "Please Enter Valid Nursing Home Email Address\n";
                IsValid = false;
            }
            else {
                if (!isValidEmailAddress(NursingHomeEmailAddress)) {
                    sErrorMsg += "Please Enter Valid Nursing Home Email Address\n";
                    IsValid = false;
                }
            }
        }


        if ($("#RegisteredProviderEmailAddress").length > 0) {
            var RegisteredProviderEmailAddress = $("#RegisteredProviderEmailAddress").val();
            /*
            if (RegisteredProviderEmailAddress != "") {
                if (isValidEmailAddress(RegisteredProviderEmailAddress) == false) {
                    sErrorMsg += "Please Enter Valid RegisteredProvider Email Address\n";
                    IsValid = false;
                }
            }
            */
            if (RegisteredProviderEmailAddress == "") {
                sErrorMsg += "Please Enter Valid RegisteredProvider Email Address\n";
                IsValid = false;
            }
            else {
                if (!isValidEmailAddress(RegisteredProviderEmailAddress)) {
                    sErrorMsg += "Please Enter Valid RegisteredProvider Email Address\n";
                    IsValid = false;
                }
            }
        }


        if ($("#DirectorEmailAddress").length > 0) {
            var DirectorEmailAddress = $("#DirectorEmailAddress").val();
            /*
            if (DirectorEmailAddress != "") {
                if (isValidEmailAddress(DirectorEmailAddress) == false) {
                    sErrorMsg += "Please Valid Director Email Address\n";
                    IsValid = false;
                }
            }
            */
            if (DirectorEmailAddress == "") {
                sErrorMsg += "Please Valid Director Email Address\n";
                IsValid = false;
            }
            else {
                if (!isValidEmailAddress(DirectorEmailAddress)) {
                    sErrorMsg += "Please Valid Director Email Address\n";
                    IsValid = false;
                }
            }
        }


        if ($("#AccountingEmailAddress").length > 0) {
            var AccountingEmailAddress = $("#AccountingEmailAddress").val();
            /*
            if (AccountingEmailAddress != "") {
                if (isValidEmailAddress(AccountingEmailAddress) == false) {
                    sErrorMsg += "Please Valid Accounting Email Address\n";
                    IsValid = false;
                }
            }
            */
            if (AccountingEmailAddress == "") {
                sErrorMsg += "Please Valid Accounting Email Address\n";
                IsValid = false;
            }
            else {
                if (!isValidEmailAddress(AccountingEmailAddress)) {
                    sErrorMsg += "Please Valid Accounting Email Address\n";
                    IsValid = false;
                }
            }
        }

    }
    else {
        alert('Please Select Group First');

        IsValid = false;
    }
    if (sErrorMsg != "") {
        alert(sErrorMsg);
    }

    return IsValid;
}
function ValidateURL(url) {
    //var url = document.getElementById("url").value;

    var pattern = /^(http[s]?:\/\/){0,1}(www\.){0,1}[a-zA-Z0-9\.\-]+\.[a-zA-Z]{2,5}[\.]{0,1}/;
    if (pattern.test(url)) {

        return true;
    }

    return false;

}

function isValidEmailAddress(emailAddress) {
    var pattern = /^([a-z\d!#$%&'*+\-\/=?^_`{|}~\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF]+(\.[a-z\d!#$%&'*+\-\/=?^_`{|}~\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF]+)*|"((([ \t]*\r\n)?[ \t]+)?([\x01-\x08\x0b\x0c\x0e-\x1f\x7f\x21\x23-\x5b\x5d-\x7e\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF]|\\[\x01-\x09\x0b\x0c\x0d-\x7f\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF]))*(([ \t]*\r\n)?[ \t]+)?")@(([a-z\d\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF]|[a-z\d\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF][a-z\d\-._~\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF]*[a-z\d\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])\.)+([a-z\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF]|[a-z\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF][a-z\d\-._~\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF]*[a-z\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])\.?$/i;
    return pattern.test(emailAddress);
};

function HideShowContactInfo(sDate) {
    var iAge = getAge(sDate);
    if (iAge >= 18) {

    }
}

function getAge(dateString) {
    var today = new Date();
    //var birthDate = new Date(dateString);
    //get Date in yy/MM/dd format
    var dateParts = dateString.split("/");
    var birthDate = new Date(dateParts[2], (dateParts[1] - 1), dateParts[0]);

    var age = today.getFullYear() - birthDate.getFullYear();
    var m = today.getMonth() - birthDate.getMonth();
    if (m < 0 || (m === 0 && today.getDate() < birthDate.getDate())) {
        age--;
    }

    return age;
}

function ValidateNursingHome() {
    var IsValid = true;
    var sErrorMsg = "";
    if ($("#CompanyName").length > 0) {

        var sCompanyName = $("#CompanyName").val();
        if (sCompanyName == "") {
            sErrorMsg += "Please Enter Nursing Home Name\n";
            IsValid = false;
        }
    }

    if ($("#NursingHomesAddress1").length > 0) {
        var sNursingHomesAddress1 = $("#NursingHomesAddress1").val();
        if (sNursingHomesAddress1 == "") {
            sErrorMsg += "Please Enter Nursing Home Address1\n";
            IsValid = false;
        }
    }
    if ($("#AdminFirstName").length > 0) {

        var sAdminFirstName = $("#AdminFirstName").val();
        if (sAdminFirstName == "") {
            sErrorMsg += "Please Select Admin First Name\n";
            IsValid = false
        }
    }

    if ($("#AdminlastName").length > 0) {
        var sAdminlastName = $("#AdminlastName").val();
        if (sAdminlastName == "") {
            sErrorMsg += "Please Enter Admin last Name\n";
            IsValid = false;
        }

    }

    if ($("#AdminEmailAddress").length > 0) {
        var sAdminEmailAddress = $("#AdminEmailAddress").val();
        if (sAdminEmailAddress == "") {
            sErrorMsg += "Please Enter Admin Email Address\n";
            IsValid = false;
        }
        else {
            if (!isValidEmailAddress(sAdminEmailAddress)) {
                sErrorMsg += "Please Enter Valid Admin Email Address\n";
                IsValid = false;
            }
        }
    }

    if ($("#Address1").length > 0) {
        var sAddress1 = $("#Address1").val();
        if (sAddress1 == "") {
            sErrorMsg += "Please Enter Address 1\n";
            IsValid = false;
        }
    }


    if ($("#Person1FirstName").length > 0) {
        var sPerson1FirstName = $("#Person1FirstName").val();
        if (sPerson1FirstName == "") {
            sErrorMsg += "Please Enter First Name\n";
            IsValid = false;
        }
    }


    if ($("#Person1LastName").length > 0) {
        var sPerson1LastName = $("#Person1LastName").val();
        if (sPerson1LastName == "") {
            sErrorMsg += "Please Enter Last Name\n";
            IsValid = false;
        }
    }

    //RK:S:24Oct2017:Added validation for Reg bed.
    if ($("#NumberOfBeds")) {
        var _NoOfBeds = 0;
        _NoOfBeds = $("#NumberOfBeds").val();

        if (_NoOfBeds == "") _NoOfBeds = 0;

        _NoOfBeds = parseInt(_NoOfBeds, 10);
        if (_NoOfBeds < 10 || _NoOfBeds > 300) {
            sErrorMsg += "Please Enter Valid Number Of Beds(Range Between 10 to 300).\n";
            IsValid = false;
        }
    }
    //RK:E:24Oct2017:Added validation for Reg bed.

    if ($("#RegisteredProviderFirstName").length > 0) {
        var sRegisteredProviderFirstName = $("#RegisteredProviderFirstName").val();
        if (sRegisteredProviderFirstName == "") {
            sErrorMsg += "Please Enter Registered Provider First Name\n";
            IsValid = false;
        }
    }


    if ($("#RegisteredProviderLastName").length > 0) {
        var sRegisteredProviderLastName = $("#RegisteredProviderLastName").val();
        if (sRegisteredProviderLastName == "") {
            sErrorMsg += "Please Enter Registered Provider Last Name\n";
            IsValid = false;
        }
    }


    if ($("#DirectorFirstName").length > 0) {
        var sDirectorFirstName = $("#DirectorFirstName").val();
        if (sDirectorFirstName == "") {
            sErrorMsg += "Please Enter Director First Name\n";
            IsValid = false;
        }
    }


    if ($("#DirectorLastName").length > 0) {
        var sDirectorLastName = $("#DirectorLastName").val();
        if (sDirectorLastName == "") {
            sErrorMsg += "Please Enter Director Last Name\n";
            IsValid = false;
        }
    }


    if ($("#AccountingFirstName").length > 0) {
        var sAccountingFirstName = $("#AccountingFirstName").val();
        if (sAccountingFirstName == "") {
            sErrorMsg += "Please Enter Accounting First Name\n";
            IsValid = false;
        }
    }


    if ($("#AccountingLastName").length > 0) {
        var sAccountingLastName = $("#AccountingLastName").val();
        if (sAccountingLastName == "") {
            sErrorMsg += "Please Enter Accounting Last Name\n";
            IsValid = false;
        }
    }


    if ($("#AccountingAddress1").length > 0) {
        var sAccountingAddress1 = $("#AccountingAddress1").val();
        if (sAccountingAddress1 == "") {
            sErrorMsg += "Please Enter Accounting Address1\n";
            IsValid = false;
        }
    }


    if ($("#NursingHomeEmailAddress").length > 0) {
        var NursingHomeEmailAddress = $("#NursingHomeEmailAddress").val();
        /*
        if (NursingHomeEmailAddress != "") {
            if (isValidEmailAddress(NursingHomeEmailAddress) == false) {
                sErrorMsg += "Please Enter Valid Nursing Home Email Address\n";
                IsValid = false;
            }
        }
        */
        if (NursingHomeEmailAddress == "") {
            sErrorMsg += "Please Enter Valid Nursing Home Email Address\n";
            IsValid = false;
        }
        else {
            if (!isValidEmailAddress(NursingHomeEmailAddress)) {
                sErrorMsg += "Please Enter Valid Nursing Home Email Address\n";
                IsValid = false;
            }
        }
    }

    if ($("#Person1EmailAddress").length > 0) {


        var Person1EmailAddress = $("#Person1EmailAddress").val();
        if (Person1EmailAddress == "") {
            sErrorMsg += "Please Enter Owner Email Name\n";
            IsValid = false;
        }


        if (Person1EmailAddress != "") {
            if (isValidEmailAddress(Person1EmailAddress) == false) {
                sErrorMsg += "Please Enter Valid Owner Email Address\n";
                IsValid = false;
            }
        }
    }


    if ($("#RegisteredProviderEmailAddress").length > 0) {
        var RegisteredProviderEmailAddress = $("#RegisteredProviderEmailAddress").val();
        /*
        if (RegisteredProviderEmailAddress != "") {
            if (isValidEmailAddress(RegisteredProviderEmailAddress) == false) {
                sErrorMsg += "Please Enter Valid RegisteredProvider Email Address\n";
                IsValid = false;
            }
        }
        */
        if (RegisteredProviderEmailAddress == "") {
            sErrorMsg += "Please Enter Valid RegisteredProvider Email Address\n";
            IsValid = false;
        }
        else {
            if (!isValidEmailAddress(RegisteredProviderEmailAddress)) {
                sErrorMsg += "Please Enter Valid RegisteredProvider Email Address\n";
                IsValid = false;
            }
        }
    }


    if ($("#DirectorEmailAddress").length > 0) {
        var DirectorEmailAddress = $("#DirectorEmailAddress").val();
        /*
        if (DirectorEmailAddress != "") {
            if (isValidEmailAddress(DirectorEmailAddress) == false) {
                sErrorMsg += "Please Valid Director Email Address\n";
                IsValid = false;
            }
        }
        */
        if (DirectorEmailAddress == "") {
            sErrorMsg += "Please Valid Director Email Address\n";
            IsValid = false;
        }
        else {
            if (!isValidEmailAddress(DirectorEmailAddress)) {
                sErrorMsg += "Please Valid Director Email Address\n";
                IsValid = false;
            }
        }
    }


    if ($("#AccountingEmailAddress").length > 0) {
        var AccountingEmailAddress = $("#AccountingEmailAddress").val();
        /*
        if (AccountingEmailAddress != "") {
            if (isValidEmailAddress(AccountingEmailAddress) == false) {
                sErrorMsg += "Please Valid Accounting Email Address\n";
                IsValid = false;
            }
        }
        */
        if (AccountingEmailAddress == "") {
            sErrorMsg += "Please Valid Accounting Email Address\n";
            IsValid = false;
        }
        else {
            if (!isValidEmailAddress(AccountingEmailAddress)) {
                sErrorMsg += "Please Valid Accounting Email Address\n";
                IsValid = false;
            }
        }
    }

    if ($("#NursingHomeWebSiteAddress").length > 0) {
        var NursingHomeWebSiteAddress = $("#NursingHomeWebSiteAddress").val();
        if (NursingHomeWebSiteAddress != "") {
            if (ValidateURL(NursingHomeWebSiteAddress) == false) {
                sErrorMsg += "Please Enter Correct Website URL\n";
                IsValid = false;
            }
        }
    }

    if ($("#TermsAndCondition").length > 0) {

        if (!$("#TermsAndCondition").is(':checked')) {
            sErrorMsg += "Please Accept Terms and Conditions\n";
            IsValid = false;
        }
    }


    if (sErrorMsg != "") {
        alert(sErrorMsg);
    }

    return IsValid;
}

//RK:20170718:[DBC925-D]Open new pop up window click on I agreed. 
function OpenNewWindow() {
    try {
        var myWindow = window.open("http://www.nhi.ie/wp-content/uploads/2019/07/NHI-PROCESSING-OF-GARDA-VETTING-APPLICATIONS-ON-BEHALF-OF-AFFILIATES.pdf", "_Blank", "width=950,height=400;resizable=yes,top=150,left=200");

    }
    catch (e) {

    }

}

function GardaVetting_Load() {
    try {
        if ($("#NursingHomeId option").length == 1)
            $("#divNursingHomeId").attr("Style", "display:none");

        $("#NursingHomeId").on("change", function (e) {

            SetAffiliateOrganisation(this.options[e.target.selectedIndex].text);
        });
    } catch (e) {

    }
}

//Used for Bulk Payment
function SetAffiliateOrganisation(sCompName) {
    try {
        if (sCompName != "Please Select")
            $("#AffiliateOrganisation").val(sCompName)
        else {


            //$("#AffiliateOrganisation").val($("#hdnAffiliateOrganisation").val());
            var GroupName = $("[class='alert-dismissible']").text();
            if (GroupName != "") {
                GroupName = GroupName.split('Group Name:')[1].split('Nursing Home Name:')[0];
                $("#AffiliateOrganisation").val(GroupName);
            }

        }

    } catch (e) {
    }

}


///Bulk Payment for Garda Vetting
function MakePaymentCheckBox() {
    try {
        var iCount = 0;
        $("[data-name='MakePayment']").find("a").each(function () {
            //if ($(this).text().trim() == "" || $(this).text().trim() == "Download PDF")
            if ($(this).text().trim() != "Make Payment")
                $(this).parent('td').find("[name='chkBulkPayment']").hide()
            else
                iCount++;
        });

        if (iCount == 0) {
            $("#BulkPaymentId").attr("style", "display:none");
            $("#chkBulkPaymentActionId").attr("style", "display:none");
        }
    }
    catch (e) {
    }
}



function SelectAll(sValue) {
    try {
       
        
        if ($("#OfNoFixedAbode,#chkBulkPaymentActionId").is(':checked'))        
            $("input[type=checkbox][name='chkBulkPayment']:visible").prop('checked', true);
        else
            $("input[type=checkbox][name='chkBulkPayment']:visible").prop('checked', false);

        //get all checked values 
        //_spearate 1_2_3
        //hiddenfield set 1_2_3

    }
    catch (e) {
    }
}

/* Vetting NoOf Abode validation for Address */

//RK:19Feb2018:Validate the Address based on No of Abode. 
function NoOfAbode() {
    try {
        $("[name='OfNoFixedAbode']").change(function () {
            if ($(this).is(':checked'))
                SetVettingAddress();
            else {
                Address();
                $("#Line1").removeAttr("readonly");
                $("#Line1,#Line2").val('');

            }
        });

        if ($("[name = 'OfNoFixedAbode']").is(':checked'))
            SetVettingAddress();
        else {
            Address();
        }

    } catch (e) {

    }
}
function Address() {
    $('#Line1').on('input change', function () {
        if ($(this).val() != '') {
            $('#Line2').prop('readonly', false);
        }
        else {
            $('#Line2').prop('readonly', true);
        }
    });
    $('#Line2').on('input change', function () {
        if ($(this).val() != '') {
            $('#Line3').prop('readonly', false);
        }
        else {
            $('#Line3').prop('readonly', true);
        }
    });
    $('#Line3').on('input change', function () {
        if ($(this).val() != '') {
            $('#Line4').prop('readonly', false);
        }
        else {
            $('#Line4').prop('readonly', true);
        }
    });
    $('#Line4').on('input change', function () {
        if ($(this).val() != '') {
            $('#Line5').prop('readonly', false);
        }
        else {
            $('#Line5').prop('readonly', true);
        }
    });
}

function SetVettingAddress() {
    try {
        var _address = ["Line1", "Line2", "Line3", "Line4", "Line5"];
        for (var i = 0 ; i <= _address.length - 1; i++) {
            //clear existing value
            $("#" + _address[i]).val('');

            //Set value for Line 1 and Line 2 only
            if (i == 0 || i == 1) {
                $("#" + _address[i]).val("No Fixed Abode");
            }

            //Set read only format
            $("#" + _address[i]).attr("readonly", "readonly");
        }
    } catch (e) {

    }
}
/*********************************************************************************/
/*************************Validate Payment Module********************************/

function ValidatePaymentModule(CardType, sType) {
    try {
        if (sType == "click") {
            if (CardType == "CP" || CardType == "Paybycard") {
                var _ErrorCount = 0;

                /* Common Fields Validation*/
                var _Fields = "CardType,CardNumber,CardHolderName,ExpiryDate,CardVerificationValue,FirstName,LastName,paymAddress1,paymPostCode,paymCity";
                var str_array = _Fields.split(',');
                for (var i = 0; i < str_array.length; i++) {
                    if ($('#' + str_array[i]).val() == "") {
                        DisplayValue("Required" + str_array[i]);
                        _ErrorCount++;
                    }
                    else
                        HideValue("Required" + str_array[i]);
                }
                /* Country field validation */
                var sCountryvalue = $("#paymCountry option:selected").val();
                if (sCountryvalue == "" || sCountryvalue == "Select Country") {
                    DisplayValue("RequiredpaymCountry");
                    _ErrorCount++;
                }
                else if ($("#paymCountry option:selected").val() == "US")
                    if ($("#paymState").val() == "") {
                        DisplayValue("RequiredpaymState");
                        _ErrorCount++;
                    }

                /* Return Value */
                if (_ErrorCount == 0)
                    return true;
                else
                    return false;
            }
            else
                return true;
        }
        if (sType == "onchange") {
            if ($("#" + CardType).val() == "" || $("#" + CardType).val() == "Select Country")
                DisplayValue("Required" + CardType);
            else
                HideValue("Required" + CardType);
        }
    }
    catch (e) {

        return false;
    }
    var ErrorCount = 0;
}

/* Hide Field */
function HideValue(_field) {
    $('#' + _field).attr("style", "display:none; width=10px;");
}

/* Display Field */
function DisplayValue(_field) {
    $('#' + _field).removeAttr("style");
}

function isNumberKey(evt) {
    var charCode = (evt.which) ? evt.which : event.keyCode
    var target = event.target ? event.target : event.srcElement;
    if (charCode > 31 && (charCode < 48 || charCode > 57))
        return false;

    return true;
}

function SetValidateField() {

    if (document.getElementById("GroupName")) {
        document.getElementById("GroupName").className = 'form-control'
    }

    if (document.getElementById("CompanyName")) {
        document.getElementById("CompanyName").className = 'form-control'
    }
}


/* Rakesh K-Script */
//'Accept only Number
function isNumberKey(e, sValue) {
    if (e.which != 8 && e.which != 0 && (e.which < 48 || e.which > 57)) {
        $("#error" + sValue).html("<br>Please enter numbers only.").show().fadeOut("slow");
        e.preventDefault()
        return false;
    }
    return true;
}

/* Payment Module */
function HideShowState(sValue) {
    try {
        $("#paymState").val('');

        if (sValue == "US")
            DisplayValue("dState");
        else
            HideValue("dState");

    } catch (e) {

    }
}

//Get URL value by passing paramater name.
//example.com?param1=name&param2=&id=1991
//$.urlParam('id');        // 1991
$.urlParam = function (name) {
    var results = new RegExp('[\?&]' + name + '=([^&#]*)').exec(window.location.href);
    return results[1] || 0;
}

/*********************************************************************************/
/**********************Validate Garda Vetting Module******************************/
//function ValidategardaVetting(sType) {
//    var Result = false;
//    var _ErrorCount = 0;
//    try {

//        if (sType == "click") {
//            /* Validation for Job titile field */
//            if ($("#JobTitle option:selected").val() == "")
//                _ErrorCount++;
//        }
//        /* Return Value */
//        if (_ErrorCount == 0)
//            return true;
//        else
//            return false;
//    }
//    catch (e) {

//    }
//    return Result;
//}


