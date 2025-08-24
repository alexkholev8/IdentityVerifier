using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace IdentityVerifier
{
    class UserInfo
    {
#region accessors
        public string UserCode
        {
            get;
            set;
        }

        public string FileName
        {
            get;
            set;
        }

        public string UserName
        {
            get;
            set;
        }

        public string LastName
        {
            get;
            set;
        }

        public string Identity
        {
            get;
            set;
        }

        public string ClinicId
        {
            get;
            set;
        }

        public string LicenseN
        {
            get;
            set;
        }

        // added on 18/02/2014 :
        public string SickFund
        {
            get;
            set;
        }

        // added on 11/10/2015 :
        public string Comments
        {
            get;
            set;
        }
        // end added ///////////
#endregion accessors

#region constructors
        public UserInfo()
        { 
        
        }

        public UserInfo(string userCode, string fileName, string userName="", string lastName="", string identity="", string clinicId="", string licenseN="", string comments="")
        {
            UserCode = userCode;
            FileName = fileName;
            UserName = userName;
            LastName = lastName;
            Identity = identity;
            ClinicId = clinicId;
            LicenseN = licenseN;
            Comments = comments;
        }
#endregion constructors
    }
    
    class Users : List<UserInfo>
    { 
    
    }
}
