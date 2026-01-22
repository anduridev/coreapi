using Core.API.Modules.Kyc.ViewModel;
using Core.API.Modules.Team.Entities;
using Core.API.Modules.Team.ViewModels;
using Core.API.Modules.Wallet.ViewModel;
using Kendo.Mvc.Extensions;
using Microsoft.EntityFrameworkCore;
using NeoBankContainers.Services.Core.API.Controllers.Common;
using NeoBankContainers.Services.Core.API.Modules.Common.Context;
using NeoBankContainers.Services.Core.API.Modules.Common.Infra;
using NeoBankContainers.Services.Core.API.Modules.Common.ViewModel;
using NeoBankContainers.Services.Core.API.Modules.Customer.Infra;
using NeoBankContainers.Services.Core.API.Modules.Team.Context;
using NeoBankContainers.Services.Core.API.Modules.Team.Entities;
using NeoBankContainers.Services.Core.API.Modules.Team.Infra;
using NeoBankContainers.Services.Core.API.Modules.Team.ViewModels;
using NeoBankContainers.Services.Core.API.Modules.Transaction.Infra;
using NeoBankContainers.Services.Core.API.Modules.Wallet.Context;

using Newtonsoft.Json;
using Stripe;
using System.Data;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Yellowblock.Utils;
using Yellowblock.Utils.Infrastructure.Exceptions;
using Yellowblock.Utils.ViewModel;
using Card = NeoBankContainers.Services.Core.API.Modules.Team.ViewModels.Card;
using ILogger = Serilog.ILogger;

namespace NeoBankContainers.Services.Core.API.Modules.Team.ApplicationService
{
    public class TeamApplicationService : ITeamApplicationService
    {
        private readonly TeamContext _teamcontext;
        private readonly WalletContext _walletContext;
        private readonly ILogger _logger;
        private readonly IConfiguration _configuration;
        public TeamApplicationService(TeamContext teamContext, WalletContext walletContext, ILogger logger, IConfiguration configuration)
        {
            _teamcontext = teamContext;
            _walletContext = walletContext;
            _logger = logger;
            _configuration = configuration;
        }
        private readonly ExchangeRates _exchangeRates = new();

        #region Used

        #region Teams - Nikitha



        public async Task<IQueryable<Member>> Teams(Guid customerId, string status, string search)
        {
            search = (string.IsNullOrEmpty(search) || search == "null") ? "" : search;
            _logger.Verbose(TeamLoggers.GetTeamDataExecutionStarted, customerId, status, search);
            _logger.Debug(TeamLoggers.RetriveTeamData, customerId, status, search);
            IQueryable<Member> teamsGridVMs;

            teamsGridVMs = (from team in _teamcontext.TeamInvitesEntities.AsNoTracking().OrderByDescending(x => x.CreatedDate)
                            join customer in _teamcontext.CustomerEntities.AsNoTracking()
                            on team.Email equals customer.Email into eGrp
                            from customers in eGrp.DefaultIfEmpty()
                            where team.CustomerId == customerId && (string.IsNullOrEmpty(search) || (customers != null && (((customers.UserName != null ? customers.UserName : team.FirstName + " " + team.LastName).Contains(search))
                            || ((customers.Email != null ? customers.Email : team.Email).Contains(search)) || (customers.PaymentStatus != null && customers.PaymentStatus.Contains(search)) || (customers.DocumentState != null
                            && customers.DocumentState.Contains(search)) || (customers.State != null && customers.State.Contains(search))))) && (status.ToLower() != TeamConstants.all ? ((customers != null ? TeamConstants.Registered : TeamConstants.Pending).ToLower() == status.ToLower()) : true)
                            select new { team, customers }).AsEnumerable().Select(x => new Member
                            {
                                Id = x.customers?.Id ?? Guid.Empty,
                                RefId = x.customers?.Reference,
                                FirstName = x.customers?.FirstName ?? x.team.FirstName,
                                LastName = x.customers?.LastName ?? x.team.LastName,
                                Email = AesEncryptDecrypt.EncryptString(x.customers?.Email ?? x.team.Email ?? string.Empty),
                                PhoneNo = AesEncryptDecrypt.EncryptString(x.customers?.PhoneNo ?? x.team.PhoneNo ?? string.Empty),
                                PhoneCode = AesEncryptDecrypt.EncryptString(x.customers?.PhoneCode ?? x.team.PhoneCode ?? string.Empty),
                                RegisteredDate = x.customers?.State != "Invited" ? x.customers?.CreatedDate : x.customers?.ModifiedDate,
                                Status = x.customers != null ? x.customers.Status : RecordStatus.Inactive,
                                CustomerState = x.customers?.State,
                                FullName = !string.IsNullOrEmpty(x.customers?.FirstName) && !string.IsNullOrEmpty(x.customers?.LastName) ? x.customers.FirstName + " " + x.customers.LastName : x.team.FirstName + " " + x.team.LastName,
                                Image = x.customers?.ProfilePic,
                                MemberId = x.team.MemberId,
                                Gender = x.customers?.Gender,
                                UserName = x.customers?.UserName,
                                Country = x.customers?.Country,
                                KycState = x.customers?.KYCState,
                                KycRemarks = x.customers?.KycRemarks,
                                PaymentStatus = x.customers?.PaymentStatus,
                                DocumentState = x.customers?.DocumentState,
                                InvitedDate = x.team.CreatedDate
                            }).AsQueryable();
            _logger.Information(TeamLoggers.GetTeamDataExecutionCompleted);
            return await Task.FromResult(teamsGridVMs);
        }

        public async Task<Student> GetStudentProfile(Guid id)
        {           
            _logger.Information(LoggerMessages.CustomerProfileExecutionStartedInService, id);
            var studentDdata = await (from customer in _teamcontext.CustomerEntities.AsNoTracking()
                              where customer.Id == id
                              join team in _teamcontext.TeamInvitesEntities.AsNoTracking()
                              on customer.Email equals team.Email into teamGroup
                              from team in teamGroup.DefaultIfEmpty()
                              join university in _teamcontext.universityDetailsEntities.AsNoTracking()
                              on customer.Id equals university.CustomerId into universityGroup
                              from university in universityGroup.DefaultIfEmpty()
                              select new
                              {
                                  CustomerId = customer.Id,
                                  customer.FullName,
                                  customer.Email,
                                  customer.FirstName,
                                  customer.LastName,
                                  customer.PhoneCode,
                                  customer.PhoneNo,
                                  customer.CreatedDate,
                                  customer.State,
                                  customer.KYCState,
                                  customer.PaymentStatus,
                                  customer.DocumentState,
                                  customer.ProfilePic,
                                  InviteDate = team != null ? team.CreatedDate : (DateTime?)null,
                                  UniversityId = university != null ? university.Id : (Guid?)null,
                                  university.ProgramType,
                                  university.CurrentUniversity,
                                  university.UniversityOrInstitution,
                                  UniversityStartDate = university != null ? university.CreatedDate : (DateTime?)null,
                                  UniversityDocuments = university.Documents,                                  
                                  university.DestinationCountry
                              }).FirstOrDefaultAsync();
            if (studentDdata == null)
            {
                _logger.Warning("Student profile not found for ID: {CustomerId}", id);
                return new Student();
            }
            return FillStudent(studentDdata, id);           
        }
        private List<MemberDocument> FillDocuments(string? universityDocuments, Guid? universityId, Guid customerId)
        {
            if (string.IsNullOrWhiteSpace(universityDocuments))
                return new List<MemberDocument>();

            var parsed = JsonConvert.DeserializeObject<Student>(universityDocuments);

            if (parsed?.Documents == null || !parsed.Documents.Any())
                return new List<MemberDocument>();

            return parsed.Documents.Select(d => new MemberDocument
            {
                Id = universityId ?? Guid.Empty,
                DocumentName = d.DocumentName,
                DocumentUrl = d.DocumentUrl
            }).ToList();
        }

        private Student FillStudent(dynamic studentDdata, Guid customerId)
        {
            return new Student
            {
                Id = studentDdata.CustomerId,
                Name = studentDdata.FullName,
                Email = studentDdata.Email,
                FirstName = studentDdata.FirstName,
                LastName = studentDdata.LastName,
                Phone = $"{studentDdata.PhoneCode}{studentDdata.PhoneNo}",
                InviteDate = studentDdata.InviteDate,
                RegisteredDate = studentDdata.CreatedDate,
                Status = studentDdata.State.ToString(),
                KycStatus = studentDdata.KYCState,
                PaymentStatus = studentDdata.PaymentStatus,
                DocumentState = studentDdata.DocumentState,
                Avatar = studentDdata.ProfilePic,
                University = FillUniversity(studentDdata),
                Documents = FillDocuments(studentDdata.UniversityDocuments, studentDdata.UniversityId, customerId)
            };
        }
        private University? FillUniversity(dynamic studentDdata)
        {
            if (studentDdata.UniversityId == null)
                return null;

            return new University
            {
                IntendedStartDate = studentDdata.UniversityStartDate,
                DestinationCountry = studentDdata.DestinationCountry,
                ProgramType = studentDdata.ProgramType,
                CurrentUniversity = studentDdata.CurrentUniversity,
                InstitutionType = studentDdata.UniversityOrInstitution
            };
        }


        public async Task<List<Kpis>> GetTeamsKpis(Guid customerId)
        {
            _logger.Verbose(TeamLoggers.GetTeamsKpisExecutionStarted, customerId);
            _logger.Debug(TeamLoggers.RetriveTeamsKpis, customerId);

            var teamEmails = await _teamcontext.TeamInvitesEntities
        .Where(x => x.CustomerId == customerId)
        .Select(x => x.Email.ToLower())
        .Distinct()
        .ToListAsync();

            var totalEmployees = teamEmails.Count;

            // Step 2: Get customers with matching emails (status filtered)
            var matchingCustomers = await _teamcontext.CustomerEntities
                .Where(c => teamEmails.Contains(c.Email.ToLower()))
                .ToListAsync();

            var activeCount = matchingCustomers.Count(c => c.Status == RecordStatus.Active);
            var inactiveCount = matchingCustomers.Count(c => c.Status == RecordStatus.Inactive);

            _logger.Information(TeamLoggers.GetTeamsKpisExecutionCompleted);

            // Step 3: Return KPI list
            return new List<Kpis>
    {
        new Kpis
        {
            Name = "Total Members",
            Value = totalEmployees,
            IsCount = true
        },
        new Kpis
        {
            Name = "Active",
            Value = activeCount,
            IsCount = true
        },
        new Kpis
        {
            Name = "Inactive",
            Value = inactiveCount,
            IsCount = true
        }
    };
        }

        public async Task<string> InviteToTeam(Invite inviteVM, Guid customerId, bool isStudent)
        {
            _logger.Verbose(TeamLoggers.InviteToTeamExecutionStartedInService, inviteVM);
            _logger.Debug(TeamLoggers.ValidatingInviteToTeam, inviteVM);
            DecryptyInviteToTeam(inviteVM);
            await ValidatePhoneNumberAsync(inviteVM.PhoneCode, inviteVM.PhoneNo);
            var customer = await _teamcontext.CustomerEntities.FirstOrDefaultAsync(x => x.Id == customerId);          
            var role = await _teamcontext.RolesEntities.FirstOrDefaultAsync(x => x.Role.ToLower() == "employee");
            if (customer != null)
            {
                if (CommonConnection.IsPhoneNumberUnique)
                {
                    await ValidateInviteAsyncWithPhone(inviteVM);                  
                }
                else
                {
                    await ValidateInviteAsync(inviteVM);
                }

                TeamInvitesEntity teamInviteEntity = new TeamInvitesEntity();
                teamInviteEntity.Id = Guid.NewGuid();
                teamInviteEntity.CustomerId = customerId;
                teamInviteEntity.FirstName = inviteVM.FirstName;
                teamInviteEntity.LastName = inviteVM.LastName;
                teamInviteEntity.Email = inviteVM.Email;
                teamInviteEntity.CreatedDate = DateTime.UtcNow;
                teamInviteEntity.PhoneCode = inviteVM.PhoneCode;
                teamInviteEntity.PhoneNo = inviteVM.PhoneNo;
                teamInviteEntity.MemberId = (inviteVM.MemberId == "null" || inviteVM.MemberId == null || inviteVM.MemberId == string.Empty) ? GenerateRandomString() : inviteVM.MemberId;
                _teamcontext.TeamInvitesEntities.Add(teamInviteEntity);

                CustomerEntity customerEntity = FillInviteVm2CustomerEntity(inviteVM, customer, role, isStudent);
                customerId = FillCustomerEntity2SecurityEntity(customerEntity);
                var hash = InsertAspNetUsers(inviteVM, customerEntity);
                InsertASPnetUserClaims(customerEntity);
                if (isStudent == true)
                {
                    UniversityDetailsEntity universityDetailsEntity = new UniversityDetailsEntity();
                    universityDetailsEntity.Id = Guid.NewGuid();
                    universityDetailsEntity.CustomerId = customerEntity.Id;
                    _teamcontext.universityDetailsEntities.Add(universityDetailsEntity);
                }
                await _teamcontext.SaveChangesAsync();              
                EmailNotifications.NotificationServiceBus(teamInviteEntity.Id, customer.Id, TeamConstants.TeamInvites, "TeamInvites", customerEntity.State, _configuration, _logger, hash.password);
                _logger.Verbose(TeamLoggers.InviteToTeamExecutionCompleted, inviteVM);
            }
            _logger.Information(TeamLoggers.InviteToTeamExecutionCompleted);
            return "Saved Succesfully";
        }

        private async Task ValidatePhoneNumberAsync(string phoneCode, string phoneNumber)
        {

            var countryIsoTwo = await _teamcontext.countryEntities.Where(x => x.MobileCode == phoneCode).Select(x => x.IsoTwo).FirstOrDefaultAsync();
            if (!string.IsNullOrEmpty(countryIsoTwo))
            {
                if (!PhoneNumberUtils.IsValid(countryIsoTwo, phoneNumber ?? string.Empty))
                {
                    throw new DomainException(CommonConstants.Invalidphonenumber);
                }
            }
        }


        private PassHash InsertAspNetUsers(Invite inviteVM, CustomerEntity customerEntity)
        {


            AspNetUsersEntity aspNetUsers = new AspNetUsersEntity();
            aspNetUsers.Id = customerEntity.UserId.ToString();
            aspNetUsers.UserName = inviteVM.UserName;
            aspNetUsers.NormalizedUserName = inviteVM.UserName?.ToUpper() ?? string.Empty;
            aspNetUsers.Email = inviteVM.Email;
            aspNetUsers.EmailConfirmed = true;
            aspNetUsers.NormalizedEmail = inviteVM.Email?.ToUpper() ?? string.Empty;
            aspNetUsers.PhoneNumber = inviteVM.PhoneNo;
            var hash = GeneratePassword(8);
            aspNetUsers.PasswordHash = hash.Hash;
            aspNetUsers.TwoFactorEnabled = true;
            aspNetUsers.PhoneNumberConfirmed = true;
            _teamcontext.AspNetUsersEntities.Add(aspNetUsers);
            return hash;
        }

        public PassHash GeneratePassword(int length = 8)
        {
            if (length < 8)
                throw new ArgumentException("Password length must be at least 8");

            const string upper = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            const string lower = "abcdefghijklmnopqrstuvwxyz";
            const string numbers = "0123456789";
            const string special = "&#";//"!@#$%^&*()-_=+<>?";

            var allChars = upper + lower + numbers + special;
            var password = new StringBuilder();
                       
            password.Append(GetRandomChar(upper));
            password.Append(GetRandomChar(lower));
            password.Append(GetRandomChar(numbers));
            password.Append(GetRandomChar(special));
                        
            for (int i = password.Length; i < length; i++)
            {
                password.Append(GetRandomChar(allChars));
            }
            var finalPassword = password.ToString();         
            PassHash hash = new PassHash();
            hash.Hash = BCrypt.Net.BCrypt.HashPassword(finalPassword, workFactor: 10);
            hash.password = finalPassword;
            return hash;


        }

        private static char GetRandomChar(string chars)
        {
            return chars[GetRandomInt(chars.Length)];
        }

        private static int GetRandomInt(int max = int.MaxValue)
        {
            return RandomNumberGenerator.GetInt32(max);
        }
        private Guid FillCustomerEntity2SecurityEntity(CustomerEntity customerEntity)
        {
            Guid customerId = customerEntity.Id;
            var securityTypes = new[]
            {
                    CommonConstants.EmailVerification,
                    CommonConstants.PhoneVerification,
                    CommonConstants.TwoFactorVerification
                };
            foreach (var securityType in securityTypes)
            {
                var securityEntry = new CustomerSecurityEntity
                {
                    Id = Guid.NewGuid(),
                    CustomerId = customerEntity.Id,
                    SecurityType = securityType
                };
                _teamcontext.CustomerSecurityEntities.Add(securityEntry);
            }

            return customerId;
        }

        private CustomerEntity FillInviteVm2CustomerEntity(Invite inviteVM, CustomerEntity? customer, RolesEntity? role, bool isStudent)
        {
            var configQuery = CommonConnection.RegistrationProcess;
            var res = JsonConvert.DeserializeObject<RegistrationProcess>(configQuery);
            var customerReferralValueType = res?.ReferralValueType ?? string.Empty;
            var IsAssignPersonalRoleOnInvite = res?.IsAssignPersonalRoleOnInvite ?? false;

            CustomerEntity customerEntity = new CustomerEntity();

            customerEntity.Id = Guid.NewGuid();
            customerEntity.UserId = Guid.NewGuid();
            customerEntity.FirstName = inviteVM.FirstName;
            customerEntity.UserName = inviteVM.UserName;
            customerEntity.LastName = inviteVM.LastName;
            customerEntity.FullName = inviteVM.FirstName + " " + inviteVM.LastName;
            customerEntity.Email = inviteVM.Email;
            customerEntity.Country = inviteVM.Country;
            customerEntity.Gender = inviteVM.Gender;
            customerEntity.PhoneCode = inviteVM.PhoneCode;
            customerEntity.PhoneNo = inviteVM.PhoneNo;
            customerEntity.Role = IsAssignPersonalRoleOnInvite ? "Personal" : "Employee";
            customerEntity.AccountType = "Personal";
            customerEntity.State = isStudent == false ? "Approved" : "Invited";
            customerEntity.ReferralCode = string.IsNullOrEmpty(customer.Reference) ? string.Empty : customer.Reference;
            customerEntity.Reference = (inviteVM.MemberId == "null" || inviteVM.MemberId == null || inviteVM.MemberId == string.Empty) ? GenerateRandomString() : inviteVM.MemberId;
            customerEntity.CreatedDate = DateTime.UtcNow;
            customerEntity.ReferralCustomerId = customer.Id;
            customerEntity.IsEmailVerified = true;
            customerEntity.RoleId = role?.Id;
            customerEntity.Status = RecordStatus.Active;
            customerEntity.ParentId = customerEntity.Id;
            var commissionsMaster = _teamcontext.CommissionsMasterEntities.FirstOrDefault(x => x.Type == customerEntity.AccountType
                         && x.IsDefault == true && x.AffiliateReferralCode == null);
            customerEntity.MemberShipType = commissionsMaster?.Name;
            customerEntity.IsSubscribed = customerEntity.MemberShipType != null ? true : false;
            customerEntity.CommissionMasterId = commissionsMaster?.Id;
            customerEntity.ReferralValue = customerReferralValueType;
            _teamcontext.CustomerEntities.Add(customerEntity);
            return customerEntity;
        }

        private void InsertASPnetUserClaims(CustomerEntity customerEntity)
        {
            string encryptedemail = AesEncryptDecrypt.EncryptClaims(customerEntity.Email);
            string role = AesEncryptDecrypt.EncryptClaims(customerEntity.Role);
            string custid = AesEncryptDecrypt.EncryptClaims(customerEntity.Id.ToString());

            AspNetUserClaimsEntity userClaims = new AspNetUserClaimsEntity();
            userClaims.UserId = customerEntity.UserId.ToString();
            userClaims.ClaimValue = custid;
            userClaims.ClaimType = "idc";
            _teamcontext.Entry(userClaims).State = Microsoft.EntityFrameworkCore.EntityState.Added;
            _teamcontext.AspNetUserClaimsEntities.Add(userClaims);

            AspNetUserClaimsEntity userClaim = new AspNetUserClaimsEntity();
            userClaim.UserId = customerEntity.UserId.ToString();
            userClaim.ClaimValue = role;
            userClaim.ClaimType = "idr";
            _teamcontext.Entry(userClaim).State = Microsoft.EntityFrameworkCore.EntityState.Added;
            _teamcontext.AspNetUserClaimsEntities.Add(userClaim);

            AspNetUserClaimsEntity eUserClaim = new AspNetUserClaimsEntity();
            eUserClaim.UserId = customerEntity.UserId.ToString();
            eUserClaim.ClaimValue = encryptedemail;
            eUserClaim.ClaimType = "ecode";
            _teamcontext.Entry(eUserClaim).State = Microsoft.EntityFrameworkCore.EntityState.Added;
            _teamcontext.AspNetUserClaimsEntities.Add(eUserClaim);

            AspNetUserClaimsEntity UserClaim1 = new AspNetUserClaimsEntity();
            UserClaim1.UserId = customerEntity.UserId.ToString();
            UserClaim1.ClaimValue = "false";
            UserClaim1.ClaimType = "TwoFactorEnabled";
            _teamcontext.Entry(UserClaim1).State = Microsoft.EntityFrameworkCore.EntityState.Added;
            _teamcontext.AspNetUserClaimsEntities.Add(UserClaim1);
            _teamcontext.SaveChanges();
        }


        public string GenerateRandomString()
        {
            int length = 10;
            StringBuilder str_build = new();
            Random random = new();
            char letter;
            for (int i = 0; i < length; i++)
            {
                double flt = random.NextDouble();
                int shift = Convert.ToInt32(Math.Floor(25 * flt));
                letter = Convert.ToChar(shift + 65);
                str_build.Append(letter);
            }
            return str_build.ToString();
        }

        private static void DecryptyInviteToTeam(Invite inviteVM)
        {
            inviteVM.Email = inviteVM.Email != null ? AesEncryptDecrypt.DecryptString(inviteVM.Email) : null;
            inviteVM.PhoneCode = inviteVM.PhoneCode != null ? AesEncryptDecrypt.DecryptString(inviteVM.PhoneCode) : null;
            inviteVM.PhoneNo = inviteVM.PhoneNo != null ? AesEncryptDecrypt.DecryptString(inviteVM.PhoneNo) : null;
            inviteVM.UserName = inviteVM.UserName != null ? AesEncryptDecrypt.DecryptString(inviteVM.UserName) : null;
        }

        public async Task<string> UpdateMemberStatus(Guid id, Guid customerId, string status)
        {
            if (string.IsNullOrWhiteSpace(status))
            {
                throw new ArgumentException("Status cannot be null or empty.", nameof(status));
            }

            _logger.Verbose(TeamLoggers.UpdateMemberStatusExecutionStartedInservice, id, customerId, status);
            _logger.Debug(TeamLoggers.ValidateUpdateMemberStatusWithId, id, customerId, status);

            // Get both member and modifier in one query to reduce DB hits
            var customers = await _teamcontext.CustomerEntities
                .Where(c => c.Id == id || c.Id == customerId)
                .Select(c => new { c.Id, c.FullName })
                .ToListAsync();

            var memberToUpdate = customers.FirstOrDefault(c => c.Id == id);
            var modifierCustomer = customers.FirstOrDefault(c => c.Id == customerId);

            if (memberToUpdate == null)
            {
                _logger.Warning(TeamLoggers.InvalidmemberToUpdateReceived);
                throw new DomainException("Member does not exist.");
            }

            if (modifierCustomer == null)
            {
                _logger.Warning(TeamLoggers.InvalidmodifierCustomerReceived);
                throw new DomainException(TeamConstants.Invalid_customerId);
            }

            // Re-fetch the member entity to update (only if needed)
            var memberEntity = await _teamcontext.CustomerEntities.FirstOrDefaultAsync(c => c.Id == id);
            if (memberEntity == null)
            {
                _logger.Warning("Unexpected error: member entity not found again.");
                throw new DomainException("Member entity fetch failed.");
            }

            memberEntity.ModifiedBy = modifierCustomer.FullName;
            memberEntity.ModifiedDate = DateTime.UtcNow;
            memberEntity.Status = string.Equals(status, "active", StringComparison.OrdinalIgnoreCase)
                ? RecordStatus.Active
                : RecordStatus.Inactive;

            // No need to call .Update(memberEntity); EF tracks changes automatically

            await _teamcontext.SaveChangesAsync();

            _logger.Information(TeamLoggers.UpdateMemberStatusExecutionCompletedInservice);
            return "Status updated successfully.";
        }


        public async Task<IQueryable<Transactions>> Transactions(Guid customerId, string type, /*string status,*/ string search, DateTime? fromdate, DateTime? todate)
        {
            _logger.Verbose(TeamLoggers.TransactionsExecutionStartedInService, customerId, type, search, fromdate, todate);
            _logger.Debug(TeamLoggers.RetriveTransactionsWithCustomerId, customerId, type, search, fromdate, todate);
            IQueryable<Transactions> memberTransactionsVms;
            string searchLower = search?.ToLower().Trim() ?? string.Empty;
            memberTransactionsVms = (from customerWallets in _teamcontext.CustomerWalletEntities
                                     join transactions in _teamcontext.TransactionsEntities
                                     on customerWallets.Id equals transactions.CustomerWalletId
                                     where (transactions.CustomerWalletId == customerWallets.Id && customerWallets.AssignedTo == customerId) &&
                                     (type.ToLower() != "all" ? transactions.Action != null && transactions.Action.ToLower() == type.ToLower() : true) &&
                                     (searchLower != null && searchLower.ToLower() != "null"
                              ? ((customerWallets.ProductName != null && customerWallets.ProductName.ToLower().Contains(searchLower) == true
                              || transactions.Action != null && transactions.Action.ToLower().Contains(searchLower) == true)) : true) &&
                             (fromdate != null ? transactions.TxDate.HasValue && transactions.TxDate.Value.Date >= fromdate.Value.Date : true) &&
                             (todate != null ? transactions.TxDate.HasValue && transactions.TxDate.Value.Date <= todate.Value.Date : true)
                                     select new Transactions
                                     {
                                         Id = transactions.Id,
                                         TransactionId = transactions.TxId,
                                         Date = transactions.TxDate,
                                         VaultOrCardName = customerWallets.ProductName,
                                         Type = transactions.Action,
                                         Wallet = transactions.TxWallet,
                                         TxType = transactions.TxType,
                                         Network = transactions.Network,
                                         Amount = transactions.Volume,
                                         State = transactions.State
                                     }).OrderByDescending(a => a.Date).AsQueryable();
            _logger.Information(TeamLoggers.TransactionsExecutionCompletedInService);
            return await Task.FromResult(memberTransactionsVms);
        }

        public IQueryable<Transactions> CardTransactions(Guid customerId, Guid customerWalletId)
        {
            _logger.Verbose(TeamLoggers.CardTransactionsExecutionStartedInService, customerId, customerWalletId);
            _logger.Debug(TeamLoggers.RetriveCardTransactionsWithCustomerId, customerId, customerWalletId);
            var custwall = _teamcontext.CustomerWalletEntities.Where(a => (a.CustomerId == customerId || a.CustomerId == Guid.Empty) && a.AssignedTo != null).Select(a => a.AssignedTo).FirstOrDefault();
            var transactions = (from trans in _teamcontext.TransactionsEntities.Where(x => (x.CustomerId == customerId || customerId == Guid.Empty) && x.Status == (int)RecordStatus.Active && x.CustomerWalletId == customerWalletId && x.TxSource != null && x.TxSource.ToLower() == TransactionConstants.cards
)

                                select new Transactions
                                {
                                    Id = trans.Id,
                                    TransactionId = trans.TxId,
                                    Amount = trans.TxSubType.ToLower() == TransactionConstants.crypto ? SetCrypto(trans.Amount ?? 0.0m) : SetFiat(trans.Amount ?? 0.0M),
                                    TxType = trans.TxType,
                                    Date = trans.CreatedDate,
                                    Type = trans.TxWallet,
                                    Wallet = trans.TxWith,
                                    State = trans.State
                                }).OrderByDescending(comparer => comparer.Date).AsQueryable();
            _logger.Information(TeamLoggers.CardTransactionsExecutionCompletedInService);
            return transactions;
        }

        public IQueryable<CardHistory> CardHistory(Guid customerId, string type, Guid? CardId = null)
        {
            _logger.Verbose(TeamLoggers.CardHistoryExecutionStartedInService, customerId, type);
            _logger.Debug(TeamLoggers.RetriveCardHistoryWithCustomerId, customerId, type);
            var custwall = _teamcontext.CustomerWalletEntities.Where(a => (a.CustomerId == customerId || customerId == Guid.Empty) && a.AssignedTo != null).Select(a => a.AssignedTo).FirstOrDefault();
            var cardHistory = (from history in _teamcontext.customerCardsOperationsEntities
                               join cw in _teamcontext.CustomerWalletEntities
                               on history.DocId equals cw.Id
                               where (cw.CustomerId == customerId || customerId == Guid.Empty) && (CardId != Guid.Empty || CardId != null ? cw.Id == CardId : true) &&
                                     (cw.Type != null && cw.Type.ToLower() == TeamConstants.Cards.ToLower()) &&
                                      (type.ToLower() != "all" ? (cw.ProductName != null && cw.ProductName.ToLower() == type.ToLower()) : true)
                               select new
                               {
                                   history,
                                   cw
                               })
             .AsEnumerable()
             .Select(x => new CardHistory()
             {
                 Id = x.history.Id,
                 CardName = x.cw?.ProductName ?? "",
                 CardWalletId = x.cw?.Id ?? Guid.Empty,
                 Action = x.history.ResponseStatus != null ? GetTransactionStatus(x.history.ResponseStatus) : x.history.RequestedStatus,
                 CreatedBy = x.history.CreatedBy,
                 CreatedDate = x.history.CreatedDate,
                 Status = (int)(x.cw?.Status ?? 0)
             })
             .OrderByDescending(x => x.CreatedDate).ToList();
            _logger.Information(TeamLoggers.CardHistoryExecutionCompletedInService);
            return cardHistory.AsQueryable();
        }

        public async Task<TransactionDetails?> TransactionDetails(Guid transactionId)
        {
            _logger.Verbose(TeamLoggers.TransactionsDetailExecutionStartedInService, transactionId);
            _logger.Debug(TeamLoggers.RetriveTransactionDetailsWithTransactionId, transactionId);
            var transaction = await Task.Run(() =>
            {
                var query = (from t in _teamcontext.TransactionsEntities
                             join p in _teamcontext.payeeAccountsEntities
                                          on t.PayReceiveABId equals p.Id into payeeGroup
                             from p in payeeGroup.DefaultIfEmpty()
                             join c in _teamcontext.CustomerEntities
                                          on t.CustomerId equals c.Id into customerGroup
                             from c in customerGroup.DefaultIfEmpty()

                             join cus in _teamcontext.CustomerWalletEntities
                           on t.CustomerWalletId equals cus.Id into customerWalletGroup
                             from cus in customerWalletGroup.DefaultIfEmpty()
                             where t.Id == transactionId
                             select new TransactionDetails
                             {
                                 Id = t.Id,

                                 Date = t.CreatedDate,
                                 TxId = t.TxId,
                                 Type = t.TxType,
                                 Wallet = (t.TxType.ToLower() == TransactionConstants.buy || t.TxType.ToLower() == TransactionConstants.sell || t.TxType.ToLower() == TransactionConstants.swap) ? (t.TxWallet + "/" + t.TxWith) : t.TxWallet,
                                 Network = t.Network,
                                 Volume = t.Volume ?? 0.0M,
                                 Amount = BuySellAmountTransactions(t.TxType, t.TxSubType, t.Amount ?? 0.0M, t.Volume ?? 0.0M),

                                 State = t.State,
                                 Fee = Convert.ToDecimal(((t.TxType ?? string.Empty).ToLower() == "buy" || (t.TxType ?? string.Empty).ToLower() == "sell") ? SetFiat(t.TotalComission ?? 0.0M).ToString("N2", new CultureInfo("en-US")) : ((t.TxType ?? string.Empty).ToLower() == "withdraw" || (t.TxType ?? string.Empty).ToLower() == "deposit") ? (t.TxSubType == "Fiat" ? SetFiat(t.TotalComission ?? 0.0M).ToString("N2", new CultureInfo("en-US")) : SetCrypto(t.TotalComission ?? 0.0M).ToString("N8", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.')) : ((t.TxType ?? string.Empty).ToLower() == "swap" ? t.Fee.ToString() : t.TotalComission.ToString())),
                                 Name = cus.ProductName,
                             }).FirstOrDefault();
                return query;
            });

            _logger.Information(TeamLoggers.TransactionDetailExecutionCompleted);

            return transaction;
        }

        public static decimal SetFiat(decimal value)
        {
            if (value.ToString().Contains('.'))
            {
                string v1 = value.ToString().Split('.')[0];
                string v2 = value.ToString().Split('.')[1];
                v2 = v2.Length > 2 ? v2.Remove(2) : v2;
                v2 = v2 == "" ? "00" : v2;
                value = Convert.ToDecimal(v1 + "." + v2);
            }

            return value;
        }


        public static decimal SetCrypto(decimal value)
        {
            if (value.ToString().Contains('.'))
            {
                string v1 = value.ToString().Split('.')[0];
                string v2 = value.ToString().Split('.')[1];
                v2 = v2.Length > 4 ? v2.Remove(4) : v2;
                value = Convert.ToDecimal(v1 + "." + v2);
            }
            return value;
        }

        public async Task<IQueryable<Card>> Cards(Guid customerId, string search)
        {
            _logger.Verbose(TeamLoggers.CardsExecutionStartedInService, customerId, search);
            _logger.Debug(TeamLoggers.RetriveCards, customerId, search);
            IQueryable<Card> memberCardsVms;
            string searchLower = search?.ToLower().Trim() ?? string.Empty;
            memberCardsVms = (from customerWallets in _teamcontext.CustomerWalletEntities.OrderByDescending(a => a.CreatedDate)
                              where customerWallets.AssignedTo == customerId &&
                              (searchLower != null && searchLower.ToLower() != "null" ? customerWallets.ProductName.ToLower().Contains(searchLower) : true)
                              select new Card
                              {
                                  Id = customerWallets.Id,
                                  Name = customerWallets.ProductName,
                                  Type = customerWallets.CardType,
                                  Balance = customerWallets.Amount,
                                  Number = customerWallets.AccNoOrCryptoAddress,
                                  Image = customerWallets.Logo,
                                  State = customerWallets.State
                              }).AsQueryable();

            _logger.Information(TeamLoggers.CardsExecutionCompleted);
            return await Task.FromResult(memberCardsVms);
        }


        public async Task<IQueryable<Kpis>> CardKpis(Guid customerId)
        {
            _logger.Verbose(TeamLoggers.CardKpisExecutionStarted, customerId);
            _logger.Debug(TeamLoggers.RetriveCardKpis, customerId);
            var customerwalletsData = await _teamcontext.CustomerWalletEntities.Where(x => x.AssignedTo == customerId).ToListAsync();
            List<Kpis> lstteamsKpisVms = new List<Kpis>()
                {
                    new Kpis()
                    {
                        Name = "Total Cards",
                        Value = customerwalletsData.Count,
                        IsCount = true
                    },
                    new Kpis()
                    {
                        Name = "Approved",
                        Value = customerwalletsData.Count(x => x.State == "Approved"),
                        IsCount = true
                    },
                    new Kpis()
                    {
                        Name = "Pending",
                        Value = customerwalletsData.Count(x => x.State == "Pending"),
                        IsCount = true
                    }
                };
            _logger.Information(TeamLoggers.CardKpisExecutionCompleted);
            return lstteamsKpisVms.AsQueryable();
        }

        public async Task<Member> ReferralDetails(Guid customerId)
        {
            _logger.Verbose(TeamLoggers.GetReferralsExecutionStartedInService, customerId);
            _logger.Debug(TeamLoggers.RetriveReferralDetailsWithCustomerId, customerId);
            var referralDetails = await (from customer in _teamcontext.CustomerEntities
                                         where customer.Id == customerId
                                         select new Member()
                                         {
                                             RefId = customer.Reference != null ? AesEncryptDecrypt.EncryptString(customer.Reference) : null,
                                             FullName = customer.FullName,
                                             AccountType = customer.AccountType,
                                             Email = customer.Email != null ? AesEncryptDecrypt.EncryptString(customer.Email) : null,
                                             PhoneNo = customer.PhoneNo != null ? AesEncryptDecrypt.EncryptString(customer.PhoneNo) : null,
                                             PhoneCode = customer.PhoneCode != null ? AesEncryptDecrypt.EncryptString(customer.PhoneCode) : null,
                                             RegisteredDate = customer.CreatedDate,
                                             Image = customer.ProfilePic,
                                             FirstName = customer.FirstName,
                                             LastName = customer.LastName,
                                             BusinessName = customer.BusinessName,
                                             Country = customer.Country,
                                             IncorporationDate = customer.IncorporationDate,
                                             Gender = customer.Gender
                                         }).FirstOrDefaultAsync();
            _logger.Information(TeamLoggers.GetReferralsCompletedInService);
            return referralDetails ?? new Member();
        }

        public async Task<List<AssignableMembers>> Employees(Guid customerId, string search)
        {
            _logger.Verbose(TeamLoggers.GetEmployeesExecutionStartedInService, customerId, search);
            _logger.Debug(TeamLoggers.RetriveEmployeesWithCustomerId, customerId, search);

            // Get invited team emails for the customer (normalize to lowercase for comparison)
            var teamEmails = await _teamcontext.TeamInvitesEntities
                .Where(invite => invite.CustomerId == customerId && invite.Email != null)
                .Select(invite => invite.Email.Trim().ToLower())
                .ToListAsync();

            // Normalize the search input
            var normalizedSearch = search?.Trim().ToLower();

            // Start base query
            var query = _teamcontext.CustomerEntities
                .Where(customer =>
                    customer.Email != null &&
                    teamEmails.Contains(customer.Email.Trim().ToLower()) &&
                    (customer.State ?? "").Trim().ToLower() == "approved" && customer.Status == RecordStatus.Active);

            // Apply search only if it's not null or "null"
            if (!string.IsNullOrEmpty(normalizedSearch) && normalizedSearch != "null")
            {
                query = query.Where(customer =>
                    (customer.FullName ?? "").ToLower().Contains(normalizedSearch));
            }

            // Project result
            var approvedCustomers = await query
                .Select(customer => new AssignableMembers
                {
                    Id = customer.Id,
                    Name = customer.FullName
                })
                .ToListAsync();

            _logger.Information(TeamLoggers.GetEmployeesExecutionCompletedInService);
            return approvedCustomers;
        }


        #endregion Teams - Nikitha

        #region Referrals - Ravi


        public async Task<IQueryable<ReferralResponse>> Referrals(Guid? customerId)
        {
            _logger.Verbose(TeamLoggers.ReferralsExecutionStartedInService, customerId);
            _logger.Debug(TeamLoggers.RetriveReferralsDataWithCustomerId, customerId);
            IQueryable<ReferralResponse> referralsList = Enumerable.Empty<ReferralResponse>().AsQueryable();
            var customer = await _teamcontext.CustomerEntities.Where(x => x.Id == customerId).FirstOrDefaultAsync();
            if (customer != null)
            {
                var referralsQuery = _teamcontext.CustomerEntities
                                              .Where(x => x.ReferralCustomerId == customer.Id && x.State == TeamConstants.Approved)
                                              .Select(referral => new ReferralResponse
                                              {
                                                  Id = referral.Id,
                                                  FullName = referral.FullName,
                                                  Username = referral.UserName,
                                                  //PhoneNo = referral.PhoneNo,
                                                  PhoneNo = referral.PhoneNo != null ? AesEncryptDecrypt.EncryptString(referral.PhoneNo) : null,
                                                  CustomerId = referral.Reference,
                                                  // Email = referral.Email,
                                                  Email = referral.Email != null ? AesEncryptDecrypt.EncryptString(referral.Email) : null,
                                                  Date = referral.CreatedDate,
                                                  //PhoneCode = referral.PhoneCode
                                                  PhoneCode = referral.PhoneCode != null ? AesEncryptDecrypt.EncryptString(referral.PhoneCode) : null
                                              })
                                              .OrderByDescending(x => x.Date).AsQueryable();

                _logger.Information(TeamLoggers.ReferralsQueryExecutionCompletedInService);
                return referralsQuery;
            }
            _logger.Information(TeamLoggers.ReferralsExecutionCompletedInService);
            return referralsList;
        }
        public IQueryable<Referral> Referrals(Guid customerId, string? status, string? search, DateTime? startDate, DateTime? endDate)
        {
            _logger.Verbose(TeamLoggers.ReferralsKendoExecutionStartedInService, customerId, status, search, startDate, endDate);
            _logger.Debug(TeamLoggers.RetriveReferralsWithCustomerId, customerId, status, search, startDate, endDate);
            var referrals = (from customer in _teamcontext.CustomerEntities
                             where customer.ReferralCustomerId == customerId && customer.Role != "Employee" &&
                             customer.State == TeamConstants.Approved
                             && (status != TeamConstants.Null.ToLower() && !string.IsNullOrEmpty(status) && status.ToLower() != TeamConstants.all ? (status.ToLower() == TeamConstants.Active.ToLower() ? customer.Status == RecordStatus.Active : customer.Status != RecordStatus.Active) : true) && (startDate != null && endDate != null ? customer.CreatedDate.HasValue && customer.CreatedDate.Value.Date >= startDate.Value.Date && customer.CreatedDate.Value.Date <= endDate.Value.Date : true) && (search != TeamConstants.Null.ToLower() && search != TeamConstants.all && !string.IsNullOrEmpty(search) ? (customer.UserName.ToLower().Contains(search.ToLower()) || customer.Email.ToLower().Contains(search.ToLower()) || (customer.Reference.ToLower().Contains(search.ToLower()))) : true)
                             select new Referral()
                             {
                                 Id = customer.Id,
                                 RefId = customer.Reference,
                                 Name = customer.UserName,
                                 Email = customer.Email != null ? AesEncryptDecrypt.EncryptString(customer.Email) : null,
                                 RegisteredDate = customer.CreatedDate.HasValue ? customer.CreatedDate.Value : (DateTime?)null,
                                 Status = customer.Status == RecordStatus.Active ? TeamConstants.Active : TeamConstants.InActive,
                                 State = customer.State,
                                 ProfileImage = customer.ProfilePic
                             }).OrderByDescending(x => x.RegisteredDate).AsQueryable();
            _logger.Information(TeamLoggers.ReferralsKendoExecutionCompleted);
            return referrals;
        }



        public async Task<List<ReferralKpi>> ReferralsKpi(Guid customerId)
        {
            _logger.Verbose(TeamLoggers.ReferralsKpiExecutedInSevice, customerId);
            _logger.Debug(TeamLoggers.RetriveReferralsKpiWithCustomerId, customerId);

            var customers = _teamcontext.CustomerEntities.AsQueryable();
            var customer = await customers.Where(x => x.Id == customerId).FirstOrDefaultAsync();

            //int referralCount = customers.Where(x => x.ReferralCustomerId == customerId && (x.AccountType ?? string.Empty).ToLower() != TeamConstants.Employee.ToLower()).AsQueryable().Count();

            int referralCount = await customers.Where(x => x.ReferralCustomerId == customerId && x.Role != TeamConstants.Employee && x.KYCState == TeamConstants.Approved).CountAsync();
            var registrationJson = GetConfiguration("Registration Process");
            var res = JsonConvert.DeserializeObject<RegistrationProcess>(registrationJson);
            List<ReferralKpi> referralsKpis = new()
                {
                    new ReferralKpi()
                    {
                       Name = TeamConstants.ReferralCode,
                       Value = customer?.Reference,
                       IsCount = true,
                     
                    },
                    new ReferralKpi()
                    {
                       Name = TeamConstants.TotalReferrals,
                       Value = referralCount.ToString(),
                       IsCount = true
                    },
                    new ReferralKpi()
                    {
                       Name = TeamConstants.ReferralLink,
                       Value =customer?.ReferralLink,
                       IsCount = true,
                       IsShowReferral=res?.IsShowReferral
                    },
                };
            _logger.Information(TeamLoggers.ReferralsKpiExecutionCompleted);
            return referralsKpis;
        }

        public string GetConfiguration(string type)
        {
            var configQuery = EnvConfiguration.GetENVConfiguration.config.Where(c => c.Name == type).Select(c => c.ValueorJson).FirstOrDefault();
            return configQuery ?? string.Empty;
        }

        public async Task<List<ReferralKpi>> ReferrerKpis(Guid id, Guid customerId)
        {
            _logger.Verbose(TeamLoggers.ReferrerKpisExecutionStartedInService, customerId);
            _logger.Debug(TeamLoggers.RetriveReferrerKpisWithCustomerId, customerId);

            var customerWallet = await _walletContext.customerWalletEntities.Where(x => x.CustomerId == customerId).ToListAsync();

            var customer = await _teamcontext.CustomerEntities.Where(x => x.Id == customerId).FirstOrDefaultAsync();

            var transactions = _teamcontext.TransactionsEntities.Where(x => x.ReferralCustomerId == id && x.State == CommonConstants.Approved && x.TxSource.ToLower() == "referral bonus" && x.CustomerId == customerId).AsQueryable();

            var cryptoCoins = customerWallet.Select(p => p.Currency).ToList();

            var exchangeRatesDict = await _exchangeRates.GeCryproRates(cryptoCoins);

            decimal amount = 0M;

            if (transactions.Any() && exchangeRatesDict.Any())
            {
                foreach (var trans in transactions)
                {
                    var coinKey = exchangeRatesDict.Keys.FirstOrDefault(k => k.ToLower() == trans.TxWallet?.ToLower());

                    var coinValue = coinKey != null ? exchangeRatesDict[coinKey] : 0;

                    amount += (trans.Amount ?? 0M) * coinValue;
                }
            }
            List<ReferralKpi> referralsKpis = new()
             {

                 new ReferralKpi()
                 {
                     Name = TeamConstants.ReferralCode,
                     Value = customer?.Reference,
                     IsCount = true,
                 },
                 new ReferralKpi()
                 {
                     Name = TeamConstants.ReferralAmount,
                     Value = SetFiat(amount).ToString(),
                     IsCount = true,
                 },
                 //new ReferralKpi()
                 //{
                 //    Name = TeamConstants.Percentage,
                 //    Value = customer?.ReferralPercentage?.ToString(),
                 //    IsCount = true,
                 //}
             };
            _logger.Information(TeamLoggers.ReferrerKpisExecutionCompleted);
            return referralsKpis;

        }



        public Task<IQueryable<ReferrerTransaction>> ReferralTransactions(Guid customerId)
        {
            _logger.Verbose("{Message} {CustomerId}", TeamLoggers.ReferrerTransactionsStartedInService, customerId);
            _logger.Debug("{Message} {CustomerId}", TeamLoggers.RetriveReferrerTransactionsWithCustomerId, customerId);
            var transactions = _teamcontext.TransactionsEntities
                .Where(trans => trans.CustomerId == customerId)
                .OrderByDescending(trans => trans.CreatedDate)
                .Select(trans => new ReferrerTransaction
                {
                    Id = trans.Id,
                    Amount = GetTransactionAmount(trans),
                    Currency = trans.TxWallet,
                    Network = trans.Network,
                    Date = trans.CreatedDate,
                    TransactionId = trans.TxId,
                    TxSource = trans.TxSource,
                    Type = trans.TxType,
                    Status = trans.State
                });
            _logger.Information("{Message}", TeamLoggers.ReferrerTransactionsCompleted);
            return Task.FromResult(transactions);
        }

        public Task<IQueryable<ReferrelsTransaction>> ReferralsTransactions(Guid id, Guid customerId)
        {
            _logger.Verbose("{Message} {CustomerId}", TeamLoggers.ReferrerTransactionsStartedInService, customerId);
            _logger.Debug("{Message} {CustomerId}", TeamLoggers.RetriveReferrerTransactionsWithCustomerId, customerId);
            var transactions = _teamcontext.TransactionsEntities
                .Where(trans => trans.ReferralCustomerId == id && trans.CustomerId == customerId && trans.TxSource.ToLower() == "referral bonus")
                .OrderByDescending(trans => trans.CreatedDate)
                .Select(trans => new ReferrelsTransaction
                {
                    Id = trans.Id,
                    TransactionId = trans.TxId,
                    Action = trans.TXActionType,
                    TransactionAmount = SetCrypto(trans.ReferralTransactionAmount ?? 0.0m),
                    Wallet = trans.TxWallet,
                    Network = trans.Network,
                    ReferralAmount = SetCrypto(trans.Amount ?? 0.0m),
                    Status = trans.State
                });
            _logger.Information("{Message}", TeamLoggers.ReferrerTransactionsCompleted);
            return Task.FromResult(transactions);
        }


        #endregion Referrals - Ravi

        public async Task<ReferralProfile> ProfileView(Guid customerId)
        {
            CustomerEntity? referral = null;
            _logger.Verbose(TeamLoggers.ProfileViewExecutionStartedInService, customerId);
            _logger.Debug(TeamLoggers.RetriveReferralProfileWithCustomerId, customerId);
            var customer = await _teamcontext.CustomerEntities.Where(a => a.Id == customerId).FirstOrDefaultAsync();
            if (customer == null)
                throw new DomainException(TeamConstants.Invalid_customerId);
            var userProf = await _teamcontext.UserProfilesEntities.Where(a => a.ExternalUserId == customer.UserId).FirstOrDefaultAsync();
            if (customer == null) throw new DomainException(TeamConstants.Invalid_customerId);
            var custIdType = await _teamcontext.CustomerIdTypesEntities.Where(a => a.UserId == customer.UserId).FirstOrDefaultAsync();

            if (customer != null && customer.ReferralCode != null && !string.IsNullOrEmpty(customer.ReferralCode))
            {
                referral = await _teamcontext.CustomerEntities.Where(x => x.Id == customer.ReferralCustomerId).FirstOrDefaultAsync();
            }
            ReferralProfile profileVM = FillProfileModelToEntity(customer, userProf, custIdType, referral);
            _logger.Information(TeamLoggers.ProfileViewExecutionCompletedInService);
            return profileVM;
        }



        public async Task<string> CustomerReferral(CustomerReferral customerReferral, Guid id)
        {
            _logger.Verbose(TeamLoggers.CustomerReferralExecutionStartedInService, customerReferral, id);
            _logger.Debug(TeamLoggers.ValidateCustomerReferralWithCustomerId, customerReferral, id);
            DycryptCustomerdata(customerReferral);

            var customerData = await _teamcontext.CustomerEntities.Where(x => x.Id == id).FirstOrDefaultAsync();
            if (customerData != null)
            {
                if (customerData.State == CustomerConstants.Closed || customerData.State == CustomerConstants.Rejected)
                {
                    throw new DomainException($"Referral code update is not allowed because the account is {customerData.State}.");
                }
                if (customerData.Reference == customerReferral.ReferralCode)
                {
                    throw new DomainException("Cannot use your own referral code.");
                }
                if (customerReferral.ReferralCode != "null" && !string.IsNullOrEmpty(customerReferral.ReferralCode))
                {
                    var customerReferralData = await _teamcontext.CustomerEntities.Where(x => x.Reference == customerReferral.ReferralCode && (x.State ?? string.Empty).ToLower() == "approved").FirstOrDefaultAsync();

                    if (customerReferralData != null)
                    {
                        customerData.ReferralCode = customerReferral.ReferralCode;
                        customerData.ReferralCustomerId = customerReferralData.Id;
                        customerData.ModifiedBy = customerReferral.ModifiedBy;
                        customerData.ModifiedDate = DateTime.UtcNow;
                    }
                    else
                    {
                        throw new DomainException("Please Provide Valid Referral Code");
                    }
                }
                else if (string.IsNullOrEmpty(customerReferral.ReferralCode))
                {
                    customerData.ReferralCode = null;
                    customerData.ReferralCustomerId = null;
                    customerData.ModifiedBy = customerReferral.ModifiedBy;
                    customerData.ModifiedDate = DateTime.UtcNow;
                }
                _teamcontext.CustomerEntities.Update(customerData);
                await _teamcontext.SaveChangesAsync();
            }
            _logger.Information(TeamLoggers.CustomerReferralExecutionCompletedInService);
            return "Ok";
        }

        private static void DycryptCustomerdata(CustomerReferral model)
        {
            model.ReferralCode = string.IsNullOrEmpty(model.ReferralCode) ? model.ReferralCode : AesEncryptDecrypt.DecryptString(model.ReferralCode);
        }
        public async Task<string> Referralcommissions(CustomerReferralCommissions referralCommissions, Guid id)
        {
            _logger.Verbose(TeamLoggers.ReferralCommissionsExecutionStartedInService, referralCommissions, id);
            _logger.Debug(TeamLoggers.ValidateReferralCommissionsWithCustomerId, referralCommissions, id);
            CustomerEntity? customerComssion = await _teamcontext.CustomerEntities.Where(x => x.Id == id).FirstOrDefaultAsync();
            if (customerComssion != null)
            {
                customerComssion.ReferralPercentage = referralCommissions.ReferralCommission;
                customerComssion.ModifiedDate = DateTime.UtcNow;
                _teamcontext.CustomerEntities.Update(customerComssion);
            }
            await _teamcontext.SaveChangesAsync();
            _logger.Information(TeamLoggers.ReferralCommissionsExecutionCompletedInService);
            return "Success";
        }

        public async Task<string> KycState(KycStateUpdate kYCState, Guid id)
        {
            _logger.Verbose(TeamLoggers.EmployeeUpdateKYCStateExecutionStarted, kYCState);
            CustomerEntity? customer = await _teamcontext.CustomerEntities.Where(x => x.Id == id).FirstOrDefaultAsync();
            if (customer != null)
            {
                if (kYCState.KycState.ToLower() == "approved")
                {
                    customer.KYCState = "Approved";
                    customer.State = "Approved";
                    customer.KycRemarks = null;
                }
                if (kYCState.KycState.ToLower() == "pending")
                {
                    await EmployeeAmountValidations(customer.ReferralCustomerId);

                    customer.KYCState = "Pending";
                }
                if (kYCState.KycState.ToLower() == "rejected")
                {
                    customer.KYCState = "Rejected";
                    customer.KycRemarks = kYCState.Remarks;
                    customer.ReKYC = "reapply";
                }
                customer.ModifiedDate = DateTime.UtcNow;
                _teamcontext.CustomerEntities.Update(customer);
                await _teamcontext.SaveChangesAsync();

                await CardKYC(customer);

            }
            else
            {
                throw new DomainException("Customer Not Exist");
            }
            _logger.Verbose(TeamLoggers.EmployeeUpdateKYCStateExecutionCompletedInService, kYCState);
            return "Kyc Updated Successfully";
        }

        private async Task CardKYC(CustomerEntity customer)
        {
            if (customer.KYCState.ToLower() == "pending".ToLower())
            {
                CustomerKycCardCreationModel verification = new CustomerKycCardCreationModel();
                verification.CustomerId = customer.Id;
                SBPublisher sender = new SBPublisher(_configuration, _logger, _configuration.GetSection("CustomeKycCardCreationServiceBusTopic:ServiceBusPublisher").Value, _configuration.GetSection("CustomeKycCardCreationServiceBusTopic:ServiceBusTopic").Value);

                await sender.SendMessage(verification);
            }
        }


        public async Task<List<AgentKpiResponse>> GetAgentKpis(Guid customerId)
        {
            _logger.Information(TeamLoggers.GetAgentKpisExecutionStartedInService, customerId);
            var kpisList = new List<AgentKpiResponse>();

            var data = await (from customer in _teamcontext.CustomerEntities
                              join team in _teamcontext.TeamInvitesEntities
                                  on customer.Email equals team.Email
                              where team.CustomerId == customerId
                              select new
                              {
                                  customer.Id,
                                  customer.State,
                                  customer.PaymentStatus,
                                  customer.RegisteredAmount
                              }).ToListAsync();

            var totalStudents = data.Count;
            var invites = data.Count(x => x.State == TeamConstants.Invited);
            var registered = data.Count(x => x.State != TeamConstants.Invited);
            
            var totalPaidAmount = data.Where(x => x.PaymentStatus == TeamConstants.Paid).Sum(x => x.RegisteredAmount);

            var pendingForPayment = data.Count(x => x.PaymentStatus != TeamConstants.Paid);

            _logger.Information(TeamLoggers.GetAgentKpisData, totalStudents, invites, registered, totalPaidAmount, pendingForPayment);
            KPIsData(kpisList, totalStudents, invites, registered, totalPaidAmount, pendingForPayment);

            _logger.Information(TeamLoggers.GetAgentKpisExecutionCompletedInService, customerId);
            return kpisList;
        }



        private static void KPIsData(List<AgentKpiResponse> kpisList, int totalStudents, int invites, int registered, decimal? totalPaidAmount, int pendingForPayment)
        {
            kpisList.Add(new AgentKpiResponse
            {
                Name = TeamConstants.TotalStudents,
                Value = totalStudents,
                IsCount = true
            });

            kpisList.Add(new AgentKpiResponse
            {
                Name = TeamConstants.Invites,
                Value = invites,
                IsCount = true
            });

            kpisList.Add(new AgentKpiResponse
            {
                Name = TeamConstants.Registered,
                Value = registered,
                IsCount = true
            });

            kpisList.Add(new AgentKpiResponse
            {
                Name = TeamConstants.PendingPayments,
                Value = pendingForPayment,
                IsCount = true
            });

            kpisList.Add(new AgentKpiResponse
            {
                Name = TeamConstants.TotalPaidAmount,
                Value = SetFiat(totalPaidAmount ?? 0.0M),
                IsCount = false
            });
        }

        public async Task<CreatePaymentIntentResponse> CreatePaymentIntent(CreatePaymentIntentRequest request, Guid customerId)
        {
            _logger.Information(TeamLoggers.CreatePaymentIntentExecutionStartedInService, request, customerId);
            if (request.Amount <= 0)
            {
                throw new DomainException(TeamConstants.AmountShouldBeGreaterThanZero);
            }
            var stripeClient = new StripeClient(CommonConnection.StripeSecreatKey);
            var options = new PaymentIntentCreateOptions
            {
                Amount = request.Amount,
                Currency = request.Currency,
                Description = customerId.ToString(),
                AutomaticPaymentMethods = new PaymentIntentAutomaticPaymentMethodsOptions { Enabled = true }
            };
            var service = new PaymentIntentService(stripeClient);
            _logger.Information(TeamLoggers.CreatePaymentIntentCallingStripe,request,customerId);
            var intent = await service.CreateAsync(options);
            _logger.Information(TeamLoggers.CreatePaymentIntentSucceeded,intent.Id,intent.Status,intent.Amount,intent.Currency, customerId);
            return new CreatePaymentIntentResponse
            {
                PaymentIntentId = intent.Id,
                ClientSecret = intent.ClientSecret,
                Status = intent.Status,
                Amount = intent.Amount,
                Currency = intent.Currency
            };

        }
        private async Task EmployeeAmountValidations(Guid? ReferralCustomerId)
        {

            var product = await _teamcontext.productsEntities
                .Where(x => x.Type == "cards" && x.IsFreeCard == true)
                .FirstOrDefaultAsync();



            var commission = await _teamcontext.commissionEntities
                .Where(x => x.ProductId == product.Id)
                .Select(x => new { x.FirstRechargeAmount, x.IssuingFee })
                .FirstOrDefaultAsync();

            decimal productFee = (commission?.IssuingFee ?? 0M) + (commission?.FirstRechargeAmount ?? 0M);

            var walletBalance = await _teamcontext.customerWalletMasterEntities.Where(x => x.CustomerId == ReferralCustomerId && x.Type == "crypto" && x.CurrencyCode.ToLower() == "usdt")
                .Select(x => x.Available)
                .FirstOrDefaultAsync();

            if (walletBalance == null || productFee > walletBalance)
            {
                throw new DomainException(
                    "Insufficient funds in the wallet. Please load funds to proceed."
                );
            }
        }
        public async Task<string> PaymentStateChange(StudentPaymentStateChange request)
        {
            _logger.Information(TeamLoggers.PaymentStateChangeExecutionStartedInService, request);
            var customer = await _teamcontext.CustomerEntities.Where(x => x.Id == request.Id).FirstOrDefaultAsync();
            if (customer == null)
            {
                throw new DomainException(TeamConstants.CustomerNotExist);
            }
            customer.PaymentStatus = request.State == TeamConstants.Approved ? TeamConstants.Paid : request.State;
            customer.ModifiedDate = DateTime.UtcNow;
            _teamcontext.CustomerEntities.Update(customer);
            await _teamcontext.SaveChangesAsync();
            if (request.State.ToLower()== "approved")
            {
                Nofitications.SendNofitications(customer.Id, "Payment Approved", $"Your payment has been completed successfully.", CommonConstants.Exchange, "Customer");
            }
            else
            {
                Nofitications.SendNofitications(customer.Id, "Payment Rejected", $"Your has been {customer.PaymentStatus}.", CommonConstants.Exchange, "Customer");
            }
            _logger.Information(TeamLoggers.PaymentStateChangeExecutionCompletedInService, request);
            return TeamConstants.PaymentStateChangeSuccessfully;
        }

        #endregion Used

        #region PrivateMethods

        private void EmailValidation(Invite inviteVM)
        {
            if (_teamcontext.CustomerEntities.Where(a => a.Email == inviteVM.Email).Any())
            {
                throw new DomainException(TeamConstants.This_Email_address_already_exists);
            }
            if (_teamcontext.TeamInvitesEntities.Where(a => a.Email == inviteVM.Email).Any())
            {
                throw new DomainException(TeamConstants.This_Email_already_invited); // with this email member already invited.
            }
            if (_teamcontext.CustomerEntities.Where(a => a.UserName == inviteVM.UserName).Any())
            {
                throw new DomainException(TeamConstants.This_UserName_already_invited);
            }
            if (_teamcontext.AspNetUsersEntities.Where(a => a.UserName == inviteVM.UserName).Any())
            {
                throw new DomainException(TeamConstants.This_UserName_already_invited);
            }
            if (_teamcontext.AspNetUsersEntities.Where(a => a.Email == inviteVM.Email).Any())
            {
                throw new DomainException(TeamConstants.This_UserName_already_invited);
            }
        }
        private async Task ValidateInviteAsync(Invite invite)
        {
            var email = invite.Email?.Trim().ToLower();
            var userName = invite.UserName?.Trim().ToLower();
            var memeberId = invite.MemberId?.Trim().ToLower();
            var conflict = await _teamcontext.CustomerEntities
                .Where(c =>
                    (email != null && c.Email.ToLower() == email) ||
                    (userName != null && c.UserName.ToLower() == userName))
                .Select(c => new
                {
                    Source = "Customer",
                    c.Email,
                    c.UserName,
                    MemberId = (string)null
                })

                .Concat(_teamcontext.TeamInvitesEntities
                    .Where(i =>
                        (email != null && i.Email.ToLower() == email) || (memeberId != null && i.MemberId.ToLower() == memeberId))
                    .Select(i => new
                    {
                        Source = "Invite",
                        Email = i.Email,
                        UserName = (string)null,
                        i.MemberId,
                    }))

                .Concat(_teamcontext.AspNetUsersEntities
                    .Where(u =>
                        (email != null && u.Email.ToLower() == email) ||
                        (userName != null && u.UserName.ToLower() == userName))
                    .Select(u => new
                    {
                        Source = "User",
                        u.Email,
                        u.UserName,
                        MemberId = (string)null
                    }))

                .FirstOrDefaultAsync();

            if (conflict == null)
                return;

            if (conflict == null)
                return;
            if (!string.IsNullOrEmpty(memeberId) &&
       conflict.Source == "Invite" &&
       conflict.MemberId?.Equals(memeberId, StringComparison.OrdinalIgnoreCase) == true)
            {
                throw new DomainException(TeamConstants.This_MemberId_already_invited);
            }
            // 🔥 Decide exact exception
            if (!string.IsNullOrEmpty(email) &&
                conflict.Email?.Equals(email, StringComparison.OrdinalIgnoreCase) == true)
            {
                if (conflict.Source == "Invite")
                    throw new DomainException(TeamConstants.This_Email_already_invited);

                throw new DomainException(TeamConstants.This_Email_address_already_exists);
            }

            if (!string.IsNullOrEmpty(userName) &&
                conflict.UserName?.Equals(userName, StringComparison.OrdinalIgnoreCase) == true)
            {
                throw new DomainException(TeamConstants.This_UserName_already_invited);
            }
        }

        private async Task ValidateInviteAsyncWithPhone(Invite invite)
        {
            var email = invite.Email?.Trim().ToLower();
            var userName = invite.UserName?.Trim().ToLower();
            var phoneCode = invite.PhoneCode?.Trim();
            var phoneNo = invite.PhoneNo?.Trim();
            var memeberId = invite.MemberId?.Trim().ToLower();

            var conflicts = await _teamcontext.CustomerEntities
                .Where(c =>
                    (email != null && c.Email.ToLower() == email) ||
                    (userName != null && c.UserName.ToLower() == userName) ||
                    (phoneCode != null && phoneNo != null &&
                     c.PhoneCode == phoneCode && c.PhoneNo == phoneNo))
                .Select(c => new
                {
                    Source = "Customer",
                    c.Email,
                    c.UserName,
                    c.PhoneCode,
                    c.PhoneNo,
                    MemberId = (string)null
                })

                .Concat(_teamcontext.TeamInvitesEntities
                    .Where(i =>
                        (email != null && i.Email.ToLower() == email) ||
                        (phoneCode != null && phoneNo != null &&
                         i.PhoneCode == phoneCode && i.PhoneNo == phoneNo) || (memeberId != null && i.MemberId.ToLower() == memeberId))
                    .Select(i => new
                    {
                        Source = "Invite",
                        Email = i.Email,
                        UserName = (string)null,
                        i.PhoneCode,
                        i.PhoneNo,
                        i.MemberId,
                    }))

                .Concat(_teamcontext.AspNetUsersEntities
                    .Where(u =>
                        (email != null && u.Email.ToLower() == email) ||
                        (userName != null && u.UserName.ToLower() == userName))
                    .Select(u => new
                    {
                        Source = "User",
                        u.Email,
                        u.UserName,
                        PhoneCode = (string)null,
                        PhoneNo = (string)null,
                        MemberId = (string)null
                    }))

                .FirstOrDefaultAsync();

            if (conflicts == null)
                return;
            if (!string.IsNullOrEmpty(memeberId) &&
       conflicts.Source == "Invite" &&
       conflicts.MemberId?.Equals(memeberId, StringComparison.OrdinalIgnoreCase) == true)
            {
                throw new DomainException(TeamConstants.This_Member_ID_already_exists);
            }
            // 🔥 Decide exact exception (in-memory)
            if (!string.IsNullOrEmpty(email) &&
                conflicts.Email?.Equals(email, StringComparison.OrdinalIgnoreCase) == true)
            {
                if (conflicts.Source == "Invite")
                    throw new DomainException(TeamConstants.This_Email_already_invited);

                throw new DomainException(TeamConstants.This_Email_address_already_exists);
            }

            if (!string.IsNullOrEmpty(userName) &&
                conflicts.UserName?.Equals(userName, StringComparison.OrdinalIgnoreCase) == true)
            {
                throw new DomainException(TeamConstants.This_Customerwiththisusernamealreadyexists);
            }

            if (!string.IsNullOrEmpty(phoneCode) &&
                !string.IsNullOrEmpty(phoneNo))
            {
                throw new DomainException(TeamConstants.Phone_Number_Already_Exists);
            }
        }



        private static string GetTransactionStatus(string? responseStatus)
        {
            responseStatus = (responseStatus ?? string.Empty).ToLower();
            if (responseStatus == TeamConstants.openingactivated)
            {
                return TeamConstants.Approved;
            }
            else if (responseStatus.ToLower() == TeamConstants.submitted)
            {
                return TeamConstants.Submitted;
            }
            else if (responseStatus.ToLower() == TeamConstants.FreezeFailed.ToLower() || responseStatus.ToLower() == TeamConstants.Freezepending.ToLower())
            {
                string status = responseStatus.ToLower() == TeamConstants.FreezeFailed.ToLower() ? TeamConstants.FreezeFailed : TeamConstants.FreezePending;
                return status;
            }
            else if (responseStatus.ToLower() == TeamConstants.UnFreezeFailed.ToLower() || responseStatus.ToLower() == TeamConstants.Unfreezepending.ToLower())
            {
                string status = responseStatus.ToLower() == TeamConstants.UnFreezeFailed.ToLower() ? TeamConstants.UnFreezeFailed : TeamConstants.UnfreezePending;
                return status;
            }
            else if (responseStatus.ToLower() == TeamConstants.Freezed.ToLower())
            {
                return TeamConstants.Freezed;
            }
            else if (responseStatus.ToLower() == TeamConstants.UnFreezed.ToLower())
            {
                return TeamConstants.UnFreezed;
            }
            else if (responseStatus.ToLower() == TeamConstants.rejected.ToLower())
            {
                return TeamConstants.Rejected;
            }
            else if (responseStatus.ToLower() == TeamConstants.failed.ToLower())
            {
                return TeamConstants.Failed;
            }
            else
            {
                return TeamConstants.Pending;
            }
        }

        private static string BuySellAmountTransactions(string type, string txsubtype, decimal? amount, decimal? volume)
        {
            string Amount = "";
            if (type.ToLower() == TransactionConstants.sell)
            {
                Amount = SetCrypto(volume ?? 0.0M).ToString("N8", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.') + "/" + SetFiat(amount ?? 0.0M).ToString("N2", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.');
            }
            else if (type.ToLower() == TransactionConstants.buy)
            {
                Amount = SetFiat(volume ?? 0.0M).ToString("N2", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.') + "/" +
                          SetCrypto(amount ?? 0.0M).ToString("N8", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.');
            }
            else
            {
                Amount = txsubtype == "Fiat" ? SetFiat(amount ?? 0.0M).ToString("N2", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.') : SetCrypto(amount ?? 0.0M).ToString("N8", new CultureInfo("en-US")).TrimEnd('0').TrimEnd('.');
            }
            return Amount;
        }

        private static decimal GetTransactionAmount(TransactionsEntity? trans)
        {
            if (trans?.TxType != null && trans.TxType.Equals(TeamConstants.Withdraw, StringComparison.OrdinalIgnoreCase))
            {
                return trans.Volume.HasValue ? trans.Volume.Value : 0M;
            }
            else
            {
                return trans.Amount.HasValue ? trans.Amount.Value : 0M;

            }
        }

        private static ReferralProfile FillProfileModelToEntity(CustomerEntity customer, UserProfileEntity userProf, CustomerIdTypesEntity custIdType, CustomerEntity customerReferralData)
        {
            return new ReferralProfile()
            {
                Id = customer.Id,
                CustomerId = customer.Reference,
                FirstName = customer.FirstName,
                LastName = customer.LastName,
                FullName = customer.FullName,
                Gender = userProf?.Gender,
                Dob = customer?.DOB,
                Country = customer?.Country,
                Email = customer?.Email,
                PhoneNo = customer?.PhoneCode + " " + customer?.PhoneNo,
                IdIssuranceCountry = customer?.Country,
                DocumentType = custIdType?.IdType,
                DocumentNumber = custIdType?.IdNumber,
                ExpirationDate = custIdType?.DocExpiryDate,
                FrontIdPhoto = custIdType?.ProfilePicFront,
                HandHoldingPhoto = custIdType?.HandHoldCardImage,
                EmergencyContact = userProf?.EmergencyContact,
                SingaturePhoto = custIdType?.Signature,
                EmergencyContactName = userProf?.EmergencyContactPerson,
                Imageurl = customer?.ProfilePic,
                AccountType = customer?.AccountType,
                MembershipType = customer?.MemberShipType,
                ProfileImage = custIdType?.ProfileImage,
                BackDocImage = custIdType?.BackDocImage,
                ReferralCommission = customer?.ReferralPercentage,
                ReferralCode = customer?.ReferralCode,
                CustomerReferralFullName = customerReferralData?.FullName,
                CustomerReferralUserName = customerReferralData?.UserName,
                CustomerState = customer?.State,
            };
        }







        #endregion PrivateMethods

    }
}