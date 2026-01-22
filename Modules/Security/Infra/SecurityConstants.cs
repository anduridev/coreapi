namespace NeoBankContainers.Services.Core.API.CardsModule.Security.Infra
{
    public static class SecurityConstants
    {
        public const string ErrorMessage = "An error occured. Exception : {ex}; {ErrorCode} ";
        public const string RolesLookupMethodended = "RolesLookup method ended";
        public const string UserNameorEmailalreadyexists = "User Name or Email already exists";
        public const string Active = "Active";


        //validation messages
        public const string Duplicate_questions_and_answers_are_not_allowed = "Duplicate questions and answers are not allowed.";
        public const string Questions_already_existed = "Questions already existed.";
        public const string Please_provide_the_valid_id = "Please provide the valid id.";
        public const string Select_atleast_three_questions = "Select atleast three questions.";
        public const string There_is_no_Account_Found = "There is no Account Found";
        public const string Role_Name_is_already_exist = "Role Name is already exist";
        public const string Role_does_not_exists = "Role does not exists.";
        public const string You_cannot_InActive_Customer_Role = "You can not InActive Customer Role";
        public const string There_is_no_Customer_With_this_Id = "There is no Customer With this Id";





        public const string EmailVerification = "Email Verification";
        public const string PhoneVerification = "Phone Verification";
        public const string LiveVerification = "Live Verification";
        public const string SecurityChangesUpdatedSucessFully = "Security Changes Updated SucessFully";
        public const string TwoFactorVerification = "TwoFactor Verification";
    }

}
