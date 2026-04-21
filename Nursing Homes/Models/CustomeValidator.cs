using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Nursing_Homes.Models
{
    public class CustomeValidatorforContact1Email : ValidationAttribute
    {
        protected override  ValidationResult IsValid(object value,ValidationContext vc)
        {
            var vetting = (Vetting)vc.ObjectInstance;
            if (vetting.Contact1Email != null && vetting.Contact1ConfirmEmail != null)
                return (vetting.Contact1Email.ToLower() == vetting.Contact1ConfirmEmail.ToLower())? ValidationResult.Success: new ValidationResult("The Email and Confirmation Email do not match.");
            return ValidationResult.Success;
        }
    }

    public class CustomeValidatorforContact2Email : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext vc)
        {
            var vetting = (Vetting)vc.ObjectInstance;
            if(vetting.Contact2Email!=null && vetting.Contact2ConfirmEmail != null)
            {
                return (vetting.Contact2Email.ToLower() == vetting.Contact2ConfirmEmail.ToLower()) ? ValidationResult.Success : new ValidationResult("The Email and Confirmation Email do not match.");
            }
            return ValidationResult.Success;
        }
    }
}