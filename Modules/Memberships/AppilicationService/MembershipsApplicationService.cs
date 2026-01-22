using Core.API.Modules.Memberships.Context;
using Core.API.Modules.Memberships.Entities;
using Core.API.Modules.Memberships.Infra;
using Core.API.Modules.Memberships.ViewModel;
using Microsoft.EntityFrameworkCore;
using Microsoft.PowerBI.Api.Models;
using NeoBankContainers.Services.Core.API.Modules.CaseManagements.Infra;
using NeoBankContainers.Services.Core.API.Modules.Common.Infra;
using Newtonsoft.Json;
using System.Globalization;
using Yellowblock.OtherParties;
using Yellowblock.OtherParties.Services;
using Yellowblock.OtherParties.ViewModels;
using Yellowblock.Utils;
using Yellowblock.Utils.Infrastructure.Exceptions;
using Yellowblock.Utils.ViewModel;
using ILogger = Serilog.ILogger;

namespace Core.API.Modules.Memberships.AppilicationService
{
    public class MembershipsApplicationService : IMembershipsApplicationService
    {
        private readonly MembershipsContext _memberContext;
        private readonly ILogger _logger;
        private readonly ICustodianService _custodianService;
        private readonly IConfiguration _configuration;
        private readonly IProviderService _providerService;
        private readonly AuditLogInsertion _auditLogInsertion = new();

        public MembershipsApplicationService(MembershipsContext memberContext, ILogger logger, ICustodianService custodianService, IConfiguration configuration, IProviderService providerService)
        {
            _memberContext = memberContext;
            _logger = logger;
            _custodianService = custodianService;
            _configuration = configuration;
            _providerService = providerService;
        }
        private readonly AuditlogInfo _auditlogInfo = new();
        private readonly LoyaltyQueueMessageSender _loyaltyQueueMessageSender = new();

        #region Ravi

        public async Task<IQueryable<MembershipSummary>> MembershipK(Guid customerId)
        {
            _logger.Information(MembershipLoggers.MembershipKExecutionStartedInService);

            var membershipList = await (from comm in _memberContext.commissionsMasterEntities.AsQueryable()
                                        .Where(x => x.AffiliateCustomerId == customerId)
                                        select new MembershipSummary
                                        {
                                            Id = comm.Id,
                                            Name = comm.Name,
                                            Price = comm.Amount,
                                            // ReferralBonus = comm.ReferralBonus,
                                            CreatedDate = comm.CreatedDate,
                                            ModifiedDate = comm.ModifiedDate,
                                            IsDefault = comm.IsDefault,
                                            Status = comm.Status.ToString(),
                                            IsFeeSetupCompleted = (comm.IsCardsSetUp == true && comm.IsPaymentsSetUp == true && comm.IsVaultSetUp == true && comm.IsExchangeSetUp == true && comm.IsBankSetUp == true),
                                            AccountType = comm.Type
                                        }).OrderByDescending(x => x.CreatedDate).ToListAsync();

            _logger.Information(MembershipLoggers.MembershipKExecutionCompletedInService);
            return membershipList.AsQueryable();
        }

        public async Task<string> SaveMembership(Membership memberShip, Guid customerId)
        {
            _logger.Information(MembershipLoggers.Save_Membership_Execution_Started_In_Service);
            var customer = await _memberContext.CustomerEntities.FirstOrDefaultAsync(a => a.Id == customerId);
            if (customer == null)
            {
                throw new DomainException(MembershipLoggers.Customer_Not_Found);
            }
            if (customer.Reference == customer.AffiliateReferralCode)
            {
                if (_memberContext.commissionsMasterEntities.Any(a => a.AffiliateReferralCode == customer.AffiliateReferralCode && a.Type == memberShip.AccountType && a.Name == memberShip.Name))
                    throw new DomainException(MembershipLoggers.name_already_exist);

                if (_memberContext.commissionsMasterEntities.Any(a => a.AffiliateReferralCode == customer.AffiliateReferralCode && a.Type == memberShip.AccountType && a.Amount == memberShip.Price))
                    throw new DomainException(MembershipLoggers.Price_already_exists_for_another_membership);

                CommissionsMasterEntity commissionsMaster = FillMerbershipModelToCommissionsMasterEntity(memberShip, customer, customerId);
                _memberContext.commissionsMasterEntities.Add(commissionsMaster);
                await _memberContext.SaveChangesAsync();
                _ = Task.Run(() => _auditlogInfo.AuditlogEvent(customer.Id, CommonConstants.Membership, memberShip.Metadata ?? string.Empty, _logger, _configuration));
                return MembershipConstants.SavedSuccessfully;
            }
            else
            {
                throw new DomainException(MembershipLoggers.You_dont_have_affiliate_access);
            }
        }

        public async Task<MembershipSummary> GetMembership(Guid id)
        {
            _logger.Information(MembershipLoggers.GetMembershipMethodExecutionStarted);

            var membershipdata = await (from mem in _memberContext.commissionsMasterEntities.AsQueryable()
                                        .Where(x => x.Id == id)
                                        select new MembershipSummary
                                        {
                                            Id = mem.Id,
                                            Name = mem.Name,
                                            Price = mem.Amount,
                                            //ReferralBonus = mem.ReferralBonus,
                                            Status = mem.Status.ToString(),
                                            AccountType = mem.Type,
                                            IsFeeSetupCompleted = (mem.IsCardsSetUp == true && mem.IsPaymentsSetUp == true && mem.IsVaultSetUp == true && mem.IsExchangeSetUp == true && mem.IsBankSetUp == true)
                                        }).FirstOrDefaultAsync();
            if (membershipdata == null) { throw new DomainException($"Membership not found."); }
            _logger.Information(MembershipLoggers.GetMembershipMethodExecutionCompleted);
            return membershipdata;
        }


        public async Task<string> UpdateMembership(Membership updateMembership, Guid customerId)
        {
            _logger.Information(MembershipLoggers.Save_Membership_Execution_Started_In_Service);
            var customer = await _memberContext.CustomerEntities.FirstOrDefaultAsync(a => a.Id == customerId);
            if (customer == null)
            {
                throw new DomainException(MembershipLoggers.Customer_Not_Found);
            }
            if (customer.Reference != customer.AffiliateReferralCode)
            {
                throw new DomainException(MembershipLoggers.You_dont_have_affiliate_access);
            }

            var existingMembership = await _memberContext.commissionsMasterEntities.FirstOrDefaultAsync(cm => cm.Id == updateMembership.Id);
            if (existingMembership != null)
            {
                if (_memberContext.commissionsMasterEntities.Any(a => a.AffiliateReferralCode == customer.AffiliateReferralCode && a.Type == updateMembership.AccountType && a.Name == updateMembership.Name && a.Id != updateMembership.Id))
                    throw new DomainException(MembershipLoggers.name_already_exist);

                if (_memberContext.commissionsMasterEntities.Any(a => a.AffiliateReferralCode == customer.AffiliateReferralCode && a.Type == updateMembership.AccountType && a.Amount == updateMembership.Price && a.Id != updateMembership.Id))
                    throw new DomainException(MembershipLoggers.Price_already_exists_for_another_membership);

                if (existingMembership.Name != updateMembership.Name && _memberContext.CustomerEntities.Any(a => a.ReferralCode == existingMembership.AffiliateReferralCode && a.MemberShipType == existingMembership.Name))
                {
                    throw new DomainException(MembershipLoggers.Name_cannot_be_changed);
                }

                existingMembership.Name = updateMembership.Name;
                existingMembership.Type = updateMembership.AccountType;
                existingMembership.Amount = updateMembership.Price;
                //existingMembership.ReferralBonus = updateMembership.ReferralBonus;
                existingMembership.ModifiedDate = DateTime.UtcNow;
                existingMembership.ModifiedBy = customer.UserName;
                _memberContext.commissionsMasterEntities.Update(existingMembership);
            }

            await _memberContext.SaveChangesAsync();
            return MembershipConstants.SavedSuccessfully;
        }


        public async Task<string> MemberShipActiveInactive(RecordStatus recordStatus, Guid id)
        {
            _logger.Information(MembershipLoggers.UpdateMembershipStatusExectionStarted);
            var membership = await _memberContext.commissionsMasterEntities.FirstOrDefaultAsync(x => x.Id == id);

            if (membership == null)
            {
                throw new DomainException(MembershipLoggers.You_dont_have_affiliate_access);
            }

            if (membership.IsVaultSetUp == true &&
                membership.IsCardsSetUp == true &&
                membership.IsPaymentsSetUp == true &&
                membership.IsExchangeSetUp == true &&
                membership.IsBankSetUp == true)
            {
                membership.Status = recordStatus;
                _memberContext.Update(membership);
                await _memberContext.SaveChangesAsync();
            }
            else
            {
                throw new DomainException(MembershipLoggers.You_cant_change_state_untill_fees_is_set);
            }

            _logger.Information(MembershipLoggers.UpdateMembershipStatusExectionCompleted);
            return MembershipConstants.MembershipStatusUpdated;
        }

        public async Task<string> SaveSetAsDefault(Guid id, Guid customerId)
        {
            _logger.Information(MembershipLoggers.SetAsDefault_Execution_Started_In_Service);
            var customer = await _memberContext.CustomerEntities.FirstOrDefaultAsync(a => a.Id == customerId);
            if (customer == null)
            {
                throw new DomainException(MembershipLoggers.Customer_Not_Found);
            }
            var commisionMaster = await _memberContext.commissionsMasterEntities
                                                       .Where(a => a.AffiliateReferralCode == customer.AffiliateReferralCode)
                                                       .ToListAsync();
            var commissionData = commisionMaster.FirstOrDefault(a => a.Id == id);

            if (commissionData == null)
            {
                throw new DomainException("Commission data not found for the given ID.");
            }

            commisionMaster
                .Where(a => a.Id != id && a.Type == commissionData.Type)
                .ToList()
                .ForEach(a => a.IsDefault = false);

            commissionData.IsDefault = true;
            _memberContext.commissionsMasterEntities.UpdateRange(commisionMaster);
            _memberContext.commissionsMasterEntities.Update(commissionData);
            await _memberContext.SaveChangesAsync();
            return MembershipConstants.UpdatedSuccessfully;
        }

        public async Task<List<Commissions>> FeeDetails(Guid id, Guid customerId, string appName)
        {
            _logger.Information(MembershipLoggers.CommissionsExecutionStartedInService);
            var comissionsList = await _memberContext.CommissionEntities
                .Where(a => a.CommissionsMasterId == id && a.AppName == appName)
                .ToListAsync();

            IEnumerable<CommissionRecords> commissionsData;

            if (comissionsList.Count == 0)
            {
                var customer = await _memberContext.CustomerEntities.FirstOrDefaultAsync(a => a.Id == customerId);
                if (customer == null)
                {
                    throw new DomainException(MembershipLoggers.Customer_Not_Found);
                }
                var masterData = await _memberContext.commissionsMasterEntities
                    .Where(a => a.Type == customer.AccountType && a.Name == customer.MemberShipType && a.AffiliateReferralCode == null)
                    .FirstOrDefaultAsync();

                commissionsData = CommissionData(appName, masterData);
            }
            else
            {
                commissionsData = ExistingCommissionsData(id, appName);
            }

            List<Commissions> commissions;

            switch (appName.ToLower())
            {
                case "exchange":
                    commissions = ExchangeCommissions(commissionsData);
                    break;
                case "banks":
                    commissions = BanksCommissions(commissionsData);
                    break;
                default:
                    commissions = AllCommissions(commissionsData);
                    break;
            }

            return commissions;
        }

        public async Task<string> SaveVaults(AdminMembership saveVaults, string? appName, Guid customerId)
        {
            try
            {
                _logger.Information(MembershipLoggers.Save_Vaults_Exection_Started_In_service);

                var commissionsMaster = await _memberContext.commissionsMasterEntities
                    .FirstOrDefaultAsync(a => a.Id == saveVaults.MembershipId);
                if (commissionsMaster == null)
                {
                    throw new DomainException(MembershipLoggers.Membership_Does_not_found);
                }

                var customerCommisions = await (from c in _memberContext.CustomerEntities
                                                join cm in _memberContext.commissionsMasterEntities on c.CommissionMasterId equals cm.Id
                                                join cd in _memberContext.CommissionEntities on cm.Id equals cd.CommissionsMasterId
                                                where c.Id == customerId && cd.AppName != null && appName != null && cd.AppName.ToLower() == appName.ToLower()
                                                select cd).ToListAsync();

                var comissions = await _memberContext.CommissionEntities
                    .Where(a => a.CommissionsMasterId == commissionsMaster.Id && a.AppName == appName)
                    .ToListAsync();

                await SaveCommissionData(saveVaults, appName ?? string.Empty, commissionsMaster, customerCommisions, comissions);

                _logger.Information(MembershipLoggers.Save_Vaults_Exection_Completed_In_service);
                return MembershipConstants.SavedSuccessfully;
            }
            catch (DomainException ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.SaveVaults };
                _logger.Error("An error occurred while updating membership status.", ex, additionalProperties);
                throw new DomainException(ex.Message, ex);
            }
            catch (ExchangeSystemException ex)
            {
                var additionalProperties = new { ErrorCode = ErrorCode.SaveVaults };
                _logger.Error("An error occurred in the exchange system while updating membership status.", ex, additionalProperties);
                throw new ExchangeSystemException(ex.Message, ex);
            }
        }


        #endregion Ravi

        #region Fee

        public async Task<Fees> GetFees(Guid customerId)
        {
            _logger.Information(MembershipLoggers.FeesExecutionStartedInService);

            var customer = await _memberContext.CustomerEntities
                .Where(c => c.Id == customerId)
                .Select(c => new { c.CommissionMasterId, c.AccountType })
                .FirstOrDefaultAsync();

            if (customer == null)
            {
                return new Fees { hasFee = false };
            }

            var currentCommission = await _memberContext.commissionsMasterEntities
                .Where(cm => cm.Id == customer.CommissionMasterId)
                .Select(cm => new
                {
                    cm.Id,
                    cm.Name,
                    cm.Amount,
                    //cm.ReferralBonus,
                    cm.AffiliateReferralCode
                })
                .FirstOrDefaultAsync();

            if (currentCommission == null)
            {
                return new Fees { hasFee = false };
            }

            var maxAmount = await _memberContext.commissionsMasterEntities
                .Where(cm => cm.AffiliateReferralCode == currentCommission.AffiliateReferralCode &&
                             cm.Type == customer.AccountType)
                .MaxAsync(cm => (decimal?)cm.Amount) ?? currentCommission.Amount;

            bool canUpgrade = maxAmount > currentCommission.Amount;

            _logger.Information(MembershipLoggers.FeesExecutionCompletedInService);
            var settings = JsonConvert.DeserializeObject<MembershipSettings>(CommonConnection.MembershipSettings);

            return new Fees
            {
                Id = currentCommission.Id,
                Name = currentCommission.Name,
                //ReferralBonus = currentCommission.ReferralBonus,
                MembershipPrice = currentCommission.Amount,
                CanUpgrade = canUpgrade,
                hasFee = true,
                HideMembership = settings.HideMembership
            };
        }

        public async Task<Fees> GetFees(Guid customerId, Guid? id)
        {
            _logger.Information(MembershipLoggers.FeesExecutionStartedInService);

            if (id == null)
            {
                return new Fees { hasFee = false };
            }
            var comissionsMaster = await _memberContext.commissionsMasterEntities
                .FirstOrDefaultAsync(a => a.Id == id.Value);
            if (comissionsMaster == null)
            {
                return new Fees { hasFee = false };
            }

            var customer = await _memberContext.CustomerEntities
                .Where(a => a.Id == customerId)
                .Select(a => new { a.MemberShipType })
                .FirstOrDefaultAsync();
            if (customer == null)
            {
                return new Fees { hasFee = false };
            }

            var customerCommissionAmount = await _memberContext.commissionsMasterEntities
                .Where(a => a.AffiliateReferralCode == comissionsMaster.AffiliateReferralCode
                         && a.Type == comissionsMaster.Type
                         && a.Name == customer.MemberShipType)
                .Select(a => a.Amount)
                .FirstOrDefaultAsync();

            bool canUpgrade = customerCommissionAmount < comissionsMaster.Amount;

            _logger.Information(MembershipLoggers.FeesExecutionCompletedInService);

            return new Fees
            {
                Id = comissionsMaster.Id,
                Name = comissionsMaster.Name,
                //ReferralBonus = comissionsMaster.ReferralBonus,
                MembershipPrice = comissionsMaster.Amount,
                CanUpgrade = canUpgrade,
                hasFee = true
            };
        }

        public async Task<List<FeeDetails>> GetFeeDetails(Guid customerId, string appname)
        {
            _logger.Information(MembershipLoggers.GetFeeDetailsExecutionStartedInService);

            var customer = await _memberContext.CustomerEntities
                .FirstOrDefaultAsync(a => a.Id == customerId);

            if (customer == null)
            {
                _logger.Warning($"Customer with Id {customerId} not found.");
                return new List<FeeDetails>();
            }

            CommissionsMasterEntity? comissionsMaster;

            if (customer.Role == MembershipConstants.Affiliate)
            {
                comissionsMaster = await _memberContext.commissionsMasterEntities
                    .FirstOrDefaultAsync(a =>
                        a.Name == customer.MemberShipType &&
                        a.Type == customer.AccountType &&
                        a.AffiliateReferralCode == null);
            }
            else
            {
                comissionsMaster = await _memberContext.commissionsMasterEntities
                    .FirstOrDefaultAsync(a => a.Id == customer.CommissionMasterId);
            }

            if (comissionsMaster == null)
            {
                _logger.Warning($"CommissionsMaster not found for customer {customerId}.");
                return new List<FeeDetails>();
            }

            // 👇 Use this flag to control name formatting / logic
            bool isCoinwiseExchange = CommonConnection.IsCoinwiseExchangeComissions == true
                                      && appname.Equals("exchange", StringComparison.OrdinalIgnoreCase);

            var query =
                from c in _memberContext.CommissionEntities
                join p in _memberContext.ProductsEntities on c.ProductId equals p.Id
                where c.CommissionsMasterId == comissionsMaster.Id
                      && (c.AppName == appname || c.SharedApps == appname)
                      && p.Status == 1 && c.Status == 1
                select new
                {
                    Commission = c,
                    Product = p
                };

            // Project to a lightweight anonymous object for grouping
            var projected = await query
                .Select(r => new
                {
                    r.Commission.AppName,
                    r.Commission.Action,

                    // 👇 Name + Currency combined when coinwise exchange commissions enabled
                    Name = isCoinwiseExchange
                        ? $"{r.Product.Lable} - {r.Commission.Currency}"
                        : r.Product.Lable,

                    r.Commission.MinFee,
                    r.Commission.MaxFee,
                    r.Commission.FlatFee,
                    r.Commission.IsMinMax,
                    r.Commission.IsFlat,
                    r.Commission.IssuingFee,
                    r.Commission.MaintenanceFee,
                    r.Commission.CardCancellationFee,
                    ProductId = r.Product.Id,
                    Id = r.Commission.Id,
                    r.Product.Network,
                    r.Product.Logo,
                    r.Commission.Currency,
                    r.Commission.CurrencyType,
                    CreatedDate = r.Commission.CreatedDate,
                    isCoinwiseExchange = isCoinwiseExchange
                })
                .ToListAsync();

            // Group by Action, but preserve newest commissions first (MaxCreatedDate)
            var grouped = projected
                .GroupBy(r => r.Action)
                .Select(typeGroup => new
                {
                    Action = typeGroup.Key,
                    MaxCreatedDate = typeGroup.Max(x => x.CreatedDate),
                    Details = typeGroup
                        .Select(item => new ActionDetails
                        {
                            Id = item.Id,
                            Name = item.Name, // already combined if coinwise
                            IssuingFee = $"{(item.IssuingFee ?? 0.0m):0.##} {item.Currency}",
                            MaintenanceFee = $"{(item.MaintenanceFee ?? 0.0m):0.##} {item.Currency}",
                            CardCancellationFee = $"{(item.CardCancellationFee ?? 0.0m):0.##} {item.Currency}",
                            ProductId = item.ProductId,
                            Network = item.Network,
                            Currency = item.Currency,
                            CurrencyType = item.CurrencyType,
                            Logo = item.Logo,
                            Action = item.Action,
                            IsCoinwiseExchangeComissions = isCoinwiseExchange,
                            Fee = GetFeeText(
                                item.MinFee,
                                item.MaxFee,
                                item.FlatFee,
                                item.IsMinMax,
                                item.IsFlat,
                                item.IssuingFee,
                                appname.Equals("exchange", StringComparison.OrdinalIgnoreCase)
                                    ? ""              // for exchange, no currency suffix in fee text
                                    : item.Currency,
                                item.CurrencyType, item.Action)
                        }).Take(isCoinwiseExchange ? int.MaxValue : 1)
                .OrderBy(a => a.Name)
                .ToList()
                })
                .OrderByDescending(g => g.MaxCreatedDate) // newest Action group first
                .Select(g => new FeeDetails
                {
                    Action = g.Action,
                    ActionDetails = g.Details
                })
                .ToList();

            return grouped;
        }


        public async Task<List<FeeDetails>> GetFeeDetails(Guid customerId, string appname, Guid? id)
        {
            _logger.Information(MembershipLoggers.GetFeeDetailsExecutionStartedInService);
            var customer = await _memberContext.CustomerEntities.Where(a => a.Id == customerId).FirstOrDefaultAsync();

            CommissionsMasterEntity? comissionsMaster = new();
            if ((id == null || id == Guid.Empty) && customer != null)
            {
                if (customer.Role == MembershipConstants.Affiliate)
                {
                    comissionsMaster = await _memberContext.commissionsMasterEntities.Where(a => a.Name == customer.MemberShipType && a.Type == customer.AccountType && a.AffiliateReferralCode == null).FirstOrDefaultAsync();
                }
                else
                {
                    comissionsMaster = await _memberContext.commissionsMasterEntities.Where(a => a.Name == customer.MemberShipType && a.AffiliateReferralCode == customer.AffiliateReferralCode).FirstOrDefaultAsync();
                }
            }
            else
            {
                comissionsMaster = await _memberContext.commissionsMasterEntities.Where(a => a.Id == id).FirstOrDefaultAsync();
            }

            string app = appname.Trim().ToLower();
            bool hasCustomerCommission = await _memberContext.CommissionEntities.AnyAsync(x =>
                x.CustomerId == customerId &&
                x.CommissionsMasterId == comissionsMaster.Id &&
                (
                    x.AppName.ToLower() == app ||
                    (x.SharedApps != null && x.SharedApps.ToLower().Contains(app))
                )
            );

            var result = from c in _memberContext.CommissionEntities
                         join p in _memberContext.ProductsEntities on c.ProductId equals p.Id into productGroup
                         from p in productGroup.DefaultIfEmpty()
                         where comissionsMaster != null
                           && comissionsMaster.Id == c.CommissionsMasterId
                           && (
                                c.AppName.ToLower() == app ||
                                (c.SharedApps != null && c.SharedApps.ToLower().Contains(app))
                              )
                           && (p == null || p.Status == 1)
                           && c.Status == 1
                           && (c.CustomerId == customerId || c.CustomerId == null)
                         select new
                         {
                             Commission = c,
                             Product = p
                         };

            if (appname == "exchange")
            {

                if (CommonConnection.IsCoinwiseExchangeComissions == false)
                {
                    return result
                       .Select(r => new
                       {
                           AppName = r.Commission.AppName,
                           Type = r.Commission.Action,
                           Name = r.Product != null ? r.Product.Lable : null,
                           MinFee = r.Commission.MinFee,
                           MaxFee = r.Commission.MaxFee,
                           FlatFee = r.Commission.FlatFee,
                           IsMinMax = r.Commission.IsMinMax,
                           IsFlat = r.Commission.IsFlat,
                           IssuingFee = r.Commission.IssuingFee,
                           MaintenanceFee = r.Commission.MaintenanceFee,
                           CardCancellationFee = r.Commission.CardCancellationFee,
                           ProductId = r.Product != null ? r.Product.Id : Guid.Empty,
                           Id = r.Commission.Id,
                           Network = r.Product != null ? r.Product.Network : null,
                           Logo = r.Product != null ? r.Product.Logo : null,
                           Currency = r.Commission.Currency,
                           CurrencyType = r.Commission.CurrencyType,
                           Channel = r.Commission.Action == "PAYINFIAT" ? r.Commission.Channel : null,
                           IsCoinwiseExchangeComissions = CommonConnection.IsCoinwiseExchangeComissions,
                           RefMinFee = r.Commission.RefMinFee,
                           RefMaxFee = r.Commission.RefMaxFee,
                           RefType = r.Commission.RefType,
                           IsRefMinMax = r.Commission.IsRefMinMax,
                           Levels = r.Commission.Levels
                       }).GroupBy(r => r.Type)
                                         .Select(typeGroup => new FeeDetails
                                         {
                                             Action = typeGroup.Key,
                                             ActionDetails = typeGroup.Select(nameGroup => new ActionDetails
                                             {
                                                 Id = nameGroup.Id,
                                                 Name = nameGroup.Name,
                                                 Action = nameGroup.Type,
                                                 IssuingFee = $"{(nameGroup.IssuingFee ?? 0.0m):0.##} {nameGroup.Currency}",
                                                 MaintenanceFee = $"{(nameGroup.MaintenanceFee ?? 0.0m):0.##} {nameGroup.Currency}",
                                                 CardCancellationFee = $"{(nameGroup.CardCancellationFee ?? 0.0m):0.##} {nameGroup.Currency}",
                                                 ProductId = nameGroup.ProductId,
                                                 Network = nameGroup.Network,
                                                 Currency = nameGroup.Currency,
                                                 CurrencyType = nameGroup.CurrencyType,
                                                 Logo = nameGroup.Logo,
                                                 Fee = GetFeeText(nameGroup.MinFee, nameGroup.MaxFee, nameGroup.FlatFee, nameGroup.IsMinMax, nameGroup.IsFlat, nameGroup.IssuingFee, "USD", nameGroup.CurrencyType, nameGroup.Type),
                                                 RefMinFee = nameGroup.RefMinFee,
                                                 RefMaxFee = nameGroup.RefMaxFee,
                                                 RefType = nameGroup.RefType,
                                                 IsRefMinMax = nameGroup.IsRefMinMax,
                                                 Levels = nameGroup.Levels
                                             }).Take(1).ToList()
                                         }).ToList();
                }
                else
                {
                    var data = result
                        .Select(r => new
                        {
                            AppName = r.Commission.AppName,
                            Type = r.Commission.Action,
                            Name = r.Product != null ? r.Product.Lable : null,
                            MinFee = r.Commission.MinFee,
                            MaxFee = r.Commission.MaxFee,
                            FlatFee = r.Commission.FlatFee,
                            IsMinMax = r.Commission.IsMinMax,
                            IsFlat = r.Commission.IsFlat,
                            IssuingFee = r.Commission.IssuingFee,
                            MaintenanceFee = r.Commission.MaintenanceFee,
                            CardCancellationFee = r.Commission.CardCancellationFee,
                            ProductId = r.Product != null ? r.Product.Id : Guid.Empty,
                            Id = r.Commission.Id,
                            Network = r.Product != null ? r.Product.Network : null,
                            Logo = r.Product != null ? r.Product.Logo : null,
                            Currency = r.Commission.Currency,
                            CurrencyType = r.Commission.CurrencyType,
                            Channel = r.Commission.Action == "PAYINFIAT" ? r.Commission.Channel : null,
                            RefMinFee = r.Commission.RefMinFee,
                            RefMaxFee = r.Commission.RefMaxFee,
                            RefType = r.Commission.RefType,
                            IsRefMinMax = r.Commission.IsRefMinMax,
                            Levels = r.Commission.Levels,
                        })
                        .ToList();   // ✅ Materialize first (SQL ends here)

                    // ✅ Now everything below is in-memory (EF Core translation is not needed)
                    return data
                        .GroupBy(r => r.Type)
                        .Select(typeGroup => new FeeDetails
                        {
                            Action = typeGroup.Key,
                            ActionDetails = typeGroup
                                .GroupBy(x => new { x.Type, x.ProductId, x.Currency, x.Network, x.Channel }) // ✅ Dedup
                                .Select(g => g.First())
                                .Select(nameGroup => new ActionDetails
                                {
                                    Id = nameGroup.Id,
                                    Action = nameGroup.Type,
                                    Name = $"{nameGroup.Name} - {nameGroup.Currency}",
                                    IssuingFee = $"{(nameGroup.IssuingFee ?? 0.0m):0.##} {nameGroup.Currency}",
                                    MaintenanceFee = $"{(nameGroup.MaintenanceFee ?? 0.0m):0.##} {nameGroup.Currency}",
                                    CardCancellationFee = $"{(nameGroup.CardCancellationFee ?? 0.0m):0.##} {nameGroup.Currency}",
                                    ProductId = nameGroup.ProductId,
                                    Network = nameGroup.Network,
                                    Currency = nameGroup.Currency,
                                    CurrencyType = nameGroup.CurrencyType,
                                    Logo = nameGroup.Logo,
                                    Fee = GetFeeText(
                                        nameGroup.MinFee,
                                        nameGroup.MaxFee,
                                        nameGroup.FlatFee,
                                        nameGroup.IsMinMax,
                                        nameGroup.IsFlat,
                                        nameGroup.IssuingFee,
                                        nameGroup.Currency,
                                        nameGroup.CurrencyType,
                                        nameGroup.Type),
                                    IsCoinwiseExchangeComissions = CommonConnection.IsCoinwiseExchangeComissions,
                                    RefMinFee = nameGroup.RefMinFee,
                                    RefMaxFee = nameGroup.RefMaxFee,
                                    RefType = nameGroup.RefType,
                                    IsRefMinMax = nameGroup.IsRefMinMax,
                                    Levels = nameGroup.Levels
                                })
                                .ToList()
                        })
                        .ToList();
                }



            }
            else
            {
                var raw = result
                    .Select(r => new
                    {
                        AppName = r.Commission.AppName,
                        Type = r.Commission.Action,
                        Name = r.Product.Lable,
                        MinFee = r.Commission.MinFee,
                        MaxFee = r.Commission.MaxFee,
                        FlatFee = r.Commission.FlatFee,
                        IsMinMax = r.Commission.IsMinMax,
                        IsFlat = r.Commission.IsFlat,
                        IssuingFee = r.Commission.IssuingFee,
                        MaintenanceFee = r.Commission.MaintenanceFee,
                        CardCancellationFee = r.Commission.CardCancellationFee,
                        ProductId = r.Product.Id,
                        Id = r.Commission.Id,
                        Network = r.Product.Network,
                        Logo = r.Product.Logo,
                        Currency = r.Commission.Currency,
                        CurrencyType = r.Commission.CurrencyType,
                        Channel = r.Commission.Action == "PAYINFIAT" ? r.Commission.Channel : null,
                        CreatedDate = r.Commission.CreatedDate,
                        RefMinFee = r.Commission.RefMinFee,
                        RefMaxFee = r.Commission.RefMaxFee,
                        RefType = r.Commission.RefType,
                        IsRefMinMax = r.Commission.IsRefMinMax,
                        Levels = r.Commission.Levels
                    })
                    .Where(r => r.Type != "batchpayout")
                    .ToList(); // ✅ Materialize first (important)

                var data = raw
                    .GroupBy(r => r.Type)
                    .Select(g => new
                    {
                        Action = g.Key,
                        MaxCreatedDate = g.Max(x => x.CreatedDate),

                        // ✅ REMOVE DUPLICATES HERE
                        Items = g
                            .GroupBy(x => new
                            {
                                x.Type,
                                x.ProductId,
                                x.Name,
                                x.Currency,

                                // ✅ For PAYINFIAT, dedupe by Channel
                                KeyNetwork = x.Type == "PAYINFIAT" ? x.Channel : x.Network
                            })
                            .Select(d => d.OrderByDescending(x => x.CreatedDate).First()) // ✅ Keep latest record
                            .Select(x => new ActionDetails
                            {
                                Id = x.Id,
                                Name = (g.Key == "PAYOUTCRYPTO" || g.Key == "PAYOUTFIAT")
                                        ? x.Name + " - " + x.Currency
                                        : x.Name,

                                IssuingFee = $"{(x.IssuingFee ?? 0.0m):0.##} {x.Currency}",
                                MaintenanceFee = $"{(x.MaintenanceFee ?? 0.0m):0.##} {x.Currency}",
                                CardCancellationFee = $"{(x.CardCancellationFee ?? 0.0m):0.##} {x.Currency}",

                                ProductId = x.ProductId,

                                Network = g.Key == "PAYINFIAT" ? x.Channel : x.Network,
                                Currency = x.Currency,
                                CurrencyType = x.CurrencyType,
                                Logo = x.Logo,

                                Fee = GetFeeText(
                                    x.MinFee, x.MaxFee, x.FlatFee, x.IsMinMax, x.IsFlat, x.IssuingFee,
                                    g.Key == "PAYOUTCRYPTO" ? x.Name : x.Currency,
                                    x.CurrencyType, g.Key),

                                RefMinFee = x.RefMinFee,
                                RefMaxFee = x.RefMaxFee,
                                RefType = x.RefType,
                                IsRefMinMax = x.IsRefMinMax,
                                Levels = x.Levels
                            })
                            .OrderBy(a => a.Network)
                            .ThenBy(a => a.Name)
                            .ToList()
                    })
                    .OrderByDescending(g => g.MaxCreatedDate)
                    .Select(g => new FeeDetails
                    {
                        Action = g.Action,
                        ActionDetails = g.Items
                    })
                    .ToList();

                return data;
            }

        }

        public async Task<List<UpgradeDetails>> Memberships(Guid customerId)
        {
            _logger.Information(MembershipLoggers.MembershipsExectionStartedInservice);

            var customer = await _memberContext.CustomerEntities.Where(a => a.Id == customerId).FirstOrDefaultAsync();
            if (customer == null)
            {
                throw new DomainException(MembershipLoggers.Customer_Not_Found);
            }
            var query = (from cm in _memberContext.commissionsMasterEntities
                         join c in _memberContext.CommissionEntities on cm.Id equals c.CommissionsMasterId
                         join p in _memberContext.ProductsEntities on c.ProductId equals p.Id
                         where cm.Type == customer.AccountType && ((customer.Role == MembershipConstants.Affiliate || customer.AccountType == MembershipConstants.Employee) ? (cm.AffiliateReferralCode == null) : (cm.AffiliateReferralCode == customer.AffiliateReferralCode)) && cm.Status == RecordStatus.Active
                         select new
                         {
                             cm.Id,
                             cm.Name,
                             cm.Type,
                             cm.Amount,
                             //cm.ReferralBonus,
                             ProductName = p.AppName,
                             Action = p.Type,
                             c.IsMinMax,
                             c.IsFlat,
                             c.MinFee,
                             c.MaxFee,
                             c.FlatFee,
                             p.CurrencyType
                         }).ToList();
            var referralAmount = query.Where(a => a.Name == customer.MemberShipType).Select(a => a.Amount).FirstOrDefault();
            List<string> order = new List<string> { "Vaults", "Exchange", "Banks", "Cards", "Payments" };
            var data = query.AsEnumerable()
                .GroupBy(x => new { x.Name, x.Id, x.Amount })
                .Select(g => new UpgradeDetails
                {
                    Id = g.Key.Id,
                    Name = g.Key.Name,
                    Price = SetFiat(g.Key.Amount ?? 0.0m),
                    //ReferralBonus = SetFiat(g.Key.ReferralBonus ?? 0.0m),
                    IsUpgradable = referralAmount == null || (customer.MemberShipType == g.Key.Name && g.Key.Amount > referralAmount),
                    Products = g
                        .GroupBy(x => x.ProductName).OrderBy(p => order.IndexOf(p.Key) >= 0 ? order.IndexOf(p.Key) : int.MaxValue)
                        .Select(p => new Products
                        {
                            ProductName = p.Key,
                            ProductType = p.Key switch
                            {
                                "Vaults" => new List<ProductType>
                                {
                                        new ProductType
                                        {
                                            Name = "Deposit",
                                           Fee = (p.Any(x => x.IsMinMax.GetValueOrDefault()) && p.Any(x => x.IsFlat.GetValueOrDefault())) ?
                                           $"{FormatFee(p.Where(x => x.Action == "depositcrypto").Min(x => x.MinFee ?? 0.0m), p.First().CurrencyType)}-{FormatFee(p.Where(x => x.Action == "depositcrypto").Max(x => x.MaxFee ?? 0.0m), p.First().CurrencyType)}%, plus {FormatFee(p.Where(x => x.Action == "depositcrypto").Max(x => x.FlatFee ?? 0.0m), p.First().CurrencyType)}" :
                                           p.Any(x => x.IsMinMax.GetValueOrDefault()) ?
                                           $"{FormatFee(p.Where(x => x.Action == "depositcrypto").Min(x => x.MinFee ?? 0.0m), p.First().CurrencyType)} - {FormatFee(p.Where(x => x.Action == "depositcrypto").Max(x => x.MaxFee ?? 0.0m), p.First().CurrencyType)}%" :
                                           p.Any(x => x.IsFlat.GetValueOrDefault()) ?
                                           $"plus {FormatFee(p.Where(x => x.Action == "depositcrypto").Max(x => x.FlatFee ?? 0.0m), p.First().CurrencyType)}" :string.Empty
                                        },
                                        new ProductType
                                        {
                                            Name = "Withdraw",

                                            Fee = (p.Any(x => x.IsMinMax.GetValueOrDefault()) && p.Any(x => x.IsFlat.GetValueOrDefault())) ?
                                            $"{FormatFee(p.Where(x => x.Action == "withdrawcrypto").Min(x => x.MinFee ?? 0.0m), p.First().CurrencyType)}-{FormatFee(p.Where(x => x.Action == "withdrawcrypto").Max(x => x.MaxFee ?? 0.0m), p.First().CurrencyType)}%, plus {FormatFee(p.Where(x => x.Action == "withdrawcrypto").Max(x => x.FlatFee ?? 0.0m), p.First().CurrencyType)}" : p.Any(x => x.IsMinMax.GetValueOrDefault()) ?
                                            $"{FormatFee(p.Where(x => x.Action == "withdrawcrypto").Min(x => x.MinFee ?? 0.0m), p.First().CurrencyType)}-{FormatFee(p.Where(x => x.Action == "withdrawcrypto").Max(x => x.MaxFee ?? 0.0m), p.First().CurrencyType)}%" :
                                            p.Any(x => x.IsFlat.GetValueOrDefault()) ?
                                            $"plus {FormatFee(p.Where(x => x.Action == "withdrawcrypto").Max(x => x.FlatFee ?? 0.0m), p.First().CurrencyType)}" :string.Empty
                                        }
                                },
                                "Cards" => new List<ProductType>
                                {
                                        new ProductType
                                        {
                                            Name = "Card Fee Range",
                                            Fee = (p.Any(x => x.IsMinMax.GetValueOrDefault()) && p.Any(x => x.IsFlat.GetValueOrDefault())) ?
                                            $"{FormatFee(p.Where(x => x.Action == "cards").Min(x => x.MinFee ?? 0.0m), p.First().CurrencyType)}-{FormatFee(p.Where(x => x.Action == "cards").Max(x => x.MaxFee ?? 0.0m), p.First().CurrencyType)}%, plus {FormatFee(p.Where(x => x.Action == "cards").Max(x => x.FlatFee ?? 0.0m), p.First().CurrencyType)}" : p.Any(x => x.IsMinMax.GetValueOrDefault()) ?
                                            $"{FormatFee(p.Where(x => x.Action == "cards").Min(x => x.MinFee ?? 0.0m), p.First().CurrencyType)} - {FormatFee(p.Where(x => x.Action == "cards").Max(x => x.MaxFee ?? 0.0m), p.First().CurrencyType)}%" :
                                            p.Any(x => x.IsFlat.GetValueOrDefault()) ?
                                            $"plus {FormatFee(p.Where(x => x.Action == "cards").Max(x => x.FlatFee ?? 0.0m), p.First().CurrencyType)}" :string.Empty
                                        },
                                        new ProductType
                                        {
                                            Name = "Card Top-up Range",
                                            Fee = (p.Any(x => x.IsMinMax.GetValueOrDefault()) && p.Any(x => x.IsFlat.GetValueOrDefault())) ?
                                            $"{FormatFee(p.Where(x => x.Action == "cards").Min(x => x.MinFee ?? 0.0m), p.First().CurrencyType)}-{FormatFee(p.Where(x => x.Action == "cards").Max(x => x.MaxFee ?? 0.0m), p.First().CurrencyType)}%, plus {FormatFee(p.Where(x => x.Action == "cards").Max(x => x.FlatFee ?? 0.0m), p.First().CurrencyType)}" : p.Any(x => x.IsMinMax.GetValueOrDefault()) ?
                                            $"{FormatFee(p.Where(x => x.Action == "cards").Min(x => x.MinFee ?? 0.0m), p.First().CurrencyType)} - {FormatFee(p.Where(x => x.Action == "cards").Max(x => x.MaxFee ?? 0.0m), p.First().CurrencyType)}%" :
                                            p.Any(x => x.IsFlat.GetValueOrDefault()) ?
                                            $"plus {FormatFee(p.Where(x => x.Action == "cards").Max(x => x.FlatFee ?? 0.0m), p.First().CurrencyType)}" :string.Empty
                                        }
                                },
                                "Payments" => new List<ProductType>
                                {
                                        new ProductType
                                        {
                                            Name = "Pay-In",
                                            Fee = (p.Any(x => x.IsMinMax.GetValueOrDefault()) && p.Any(x => x.IsFlat.GetValueOrDefault())) ?
                                            $"{FormatFee(p.Where(x => x.Action == "payin").Min(x => x.MinFee ?? 0.0m), p.First().CurrencyType)}-{FormatFee(p.Where(x => x.Action == "payin").Max(x => x.MaxFee ?? 0.0m), p.First().CurrencyType)}%, plus {FormatFee(p.Where(x => x.Action == "payin").Max(x => x.FlatFee ?? 0.0m), p.First().CurrencyType)}" : p.Any(x => x.IsMinMax.GetValueOrDefault()) ?
                                            $"{FormatFee(p.Where(x => x.Action == "payin").Min(x => x.MinFee ?? 0.0m), p.First().CurrencyType)} - {FormatFee(p.Where(x => x.Action == "payin").Max(x => x.MaxFee ?? 0.0m), p.First().CurrencyType)}%" :
                                            p.Any(x => x.IsFlat.GetValueOrDefault()) ?
                                            $"plus {FormatFee(p.Where(x => x.Action == "payin").Max(x => x.FlatFee ?? 0.0m), p.First().CurrencyType)}" :string.Empty
                                        },
                                        new ProductType
                                        {
                                            Name = "Pay-Out",
                                            Fee = (p.Any(x => x.IsMinMax.GetValueOrDefault()) && p.Any(x => x.IsFlat.GetValueOrDefault())) ?
                                            $"{FormatFee(p.Where(x => x.Action == "payoutcrypto").Min(x => x.MinFee ?? 0.0m), p.First().CurrencyType)}-{FormatFee(p.Where(x => x.Action == "payoutcrypto").Max(x => x.MaxFee ?? 0.0m), p.First().CurrencyType)}%, plus {FormatFee(p.Where(x => x.Action == "payoutcrypto").Max(x => x.FlatFee ?? 0.0m), p.First().CurrencyType)}" : p.Any(x => x.IsMinMax.GetValueOrDefault()) ?
                                            $"{FormatFee(p.Where(x => x.Action == "payoutcrypto").Min(x => x.MinFee ?? 0.0m), p.First().CurrencyType)} - {FormatFee(p.Where(x => x.Action == "payoutcrypto").Max(x => x.MaxFee ?? 0.0m), p.First().CurrencyType)}%" :
                                            p.Any(x => x.IsFlat.GetValueOrDefault()) ?
                                            $"plus {FormatFee(p.Where(x => x.Action == "payoutcrypto").Max(x => x.FlatFee ?? 0.0m), p.First().CurrencyType)}" :string.Empty
                                        },
                                        //new ProductType
                                        //{
                                        //    Name = "Batch Pay-Out",
                                        //      Fee = (p.Any(x => x.IsMinMax.GetValueOrDefault()) && p.Any(x => x.IsFlat.GetValueOrDefault())) ?
                                        //    $"{FormatFee(p.Where(x => x.Action == "batchpayout").Min(x => x.MinFee ?? 0.0m), p.First().CurrencyType)}-{FormatFee(p.Where(x => x.Action == "batchpayout").Max(x => x.MaxFee ?? 0.0m), p.First().CurrencyType)}%, plus {FormatFee(p.Where(x => x.Action == "batchpayout").Max(x => x.FlatFee ?? 0.0m), p.First().CurrencyType)}" : p.Any(x => x.IsMinMax.GetValueOrDefault()) ?
                                        //    $"{FormatFee(p.Where(x => x.Action == "batchpayout").Min(x => x.MinFee ?? 0.0m), p.First().CurrencyType)} - {FormatFee(p.Where(x => x.Action == "batchpayout").Max(x => x.MaxFee ?? 0.0m), p.First().CurrencyType)}%" :
                                        //    p.Any(x => x.IsFlat.GetValueOrDefault()) ?
                                        //    $"plus {FormatFee(p.Where(x => x.Action == "batchpayout").Max(x => x.FlatFee ?? 0.0m), p.First().CurrencyType)}" :string.Empty
                                        //}
                                },
                                "Exchange" => new List<ProductType>
                                {
                                        new ProductType
                                        {
                                            Name = "Buy",
                                            Fee = (p.Any(x => x.IsMinMax.GetValueOrDefault()) && p.Any(x => x.IsFlat.GetValueOrDefault())) ?
                                            $"{FormatFee(p.Where(x => x.Action == "Buy").Min(x => x.MinFee ?? 0.0m), p.First().CurrencyType)}-{FormatFee(p.Where(x => x.Action == "Buy").Max(x => x.MaxFee ?? 0.0m), p.First().CurrencyType)}%, plus {FormatFee(p.Where(x => x.Action == "Buy").Max(x => x.FlatFee ?? 0.0m), p.First().CurrencyType)}" : p.Any(x => x.IsMinMax.GetValueOrDefault()) ?
                                            $"{FormatFee(p.Where(x => x.Action == "Buy").Min(x => x.MinFee ?? 0.0m), p.First().CurrencyType)} - {FormatFee(p.Where(x => x.Action == "Buy").Max(x => x.MaxFee ?? 0.0m), p.First().CurrencyType)}%" :
                                            p.Any(x => x.IsFlat.GetValueOrDefault()) ?
                                            $"plus {FormatFee(p.Where(x => x.Action == "Buy").Max(x => x.FlatFee ?? 0.0m), p.First().CurrencyType)}" :string.Empty
                                        },
                                        new ProductType
                                        {
                                            Name = "Sell",
                                             Fee = (p.Any(x => x.IsMinMax.GetValueOrDefault()) && p.Any(x => x.IsFlat.GetValueOrDefault())) ?
                                            $"{FormatFee(p.Where(x => x.Action == "Sell").Min(x => x.MinFee ?? 0.0m), p.First().CurrencyType)}-{FormatFee(p.Where(x => x.Action == "Sell").Max(x => x.MaxFee ?? 0.0m), p.First().CurrencyType)}%, plus {FormatFee(p.Where(x => x.Action == "Sell").Max(x => x.FlatFee ?? 0.0m), p.First().CurrencyType)}" : p.Any(x => x.IsMinMax.GetValueOrDefault()) ?
                                            $"{FormatFee(p.Where(x => x.Action == "Sell").Min(x => x.MinFee ?? 0.0m), p.First().CurrencyType)} - {FormatFee(p.Where(x => x.Action == "Sell").Max(x => x.MaxFee ?? 0.0m), p.First().CurrencyType)}%" :
                                            p.Any(x => x.IsFlat.GetValueOrDefault()) ?
                                            $"plus {FormatFee(p.Where(x => x.Action == "Sell").Max(x => x.FlatFee ?? 0.0m), p.First().CurrencyType)}" :string.Empty
                                        }
                                },
                                "Banks" => new List<ProductType>
                                {
                                        new ProductType
                                        {
                                            Name = "Account Creation",
                                           Fee = (p.Any(x => x.IsMinMax.GetValueOrDefault()) && p.Any(x => x.IsFlat.GetValueOrDefault())) ?
                                            $"{FormatFee(p.Where(x => x.Action == "bankaccountcreation").Min(x => x.MinFee ?? 0.0m), p.First().CurrencyType)}-{FormatFee(p.Where(x => x.Action == "bankaccountcreation").Max(x => x.MaxFee ?? 0.0m), p.First().CurrencyType)}%, plus {FormatFee(p.Where(x => x.Action == "bankaccountcreation").Max(x => x.FlatFee ?? 0.0m), p.First().CurrencyType)}" : p.Any(x => x.IsMinMax.GetValueOrDefault()) ?
                                            $"{FormatFee(p.Where(x => x.Action == "bankaccountcreation").Min(x => x.MinFee ?? 0.0m), p.First().CurrencyType)} - {FormatFee(p.Where(x => x.Action == "bankaccountcreation").Max(x => x.MaxFee ?? 0.0m), p.First().CurrencyType)}%" :
                                            p.Any(x => x.IsFlat.GetValueOrDefault()) ?
                                            $"plus {FormatFee(p.Where(x => x.Action == "bankaccountcreation").Max(x => x.FlatFee ?? 0.0m), p.First().CurrencyType)}" :string.Empty
                                        },
                                        new ProductType
                                        {
                                            Name = "Deposit Fiat",
                                            Fee = (p.Any(x => x.IsMinMax.GetValueOrDefault()) && p.Any(x => x.IsFlat.GetValueOrDefault())) ?
                                            $"{FormatFee(p.Where(x => x.Action == "bankdepositfiat").Min(x => x.MinFee ?? 0.0m), p.First().CurrencyType)}-{FormatFee(p.Where(x => x.Action == "bankdepositfiat").Max(x => x.MaxFee ?? 0.0m), p.First().CurrencyType)}%, plus {FormatFee(p.Where(x => x.Action == "bankdepositfiat").Max(x => x.FlatFee ?? 0.0m), p.First().CurrencyType)}" : p.Any(x => x.IsMinMax.GetValueOrDefault()) ?
                                            $"{FormatFee(p.Where(x => x.Action == "bankdepositfiat").Min(x => x.MinFee ?? 0.0m), p.First().CurrencyType)} - {FormatFee(p.Where(x => x.Action == "bankdepositfiat").Max(x => x.MaxFee ?? 0.0m), p.First().CurrencyType)}%" :
                                            p.Any(x => x.IsFlat.GetValueOrDefault()) ?
                                            $"plus {FormatFee(p.Where(x => x.Action == "bankdepositfiat").Max(x => x.FlatFee ?? 0.0m), p.First().CurrencyType)}" :string.Empty
                                        },
                                        new ProductType
                                        {
                                            Name = "Withdraw Fiat",
                                             Fee = (p.Any(x => x.IsMinMax.GetValueOrDefault()) && p.Any(x => x.IsFlat.GetValueOrDefault())) ?
                                            $"{FormatFee(p.Where(x => x.Action == "bankwithdrawfiat").Min(x => x.MinFee ?? 0.0m), p.First().CurrencyType)}-{FormatFee(p.Where(x => x.Action == "bankwithdrawfiat").Max(x => x.MaxFee ?? 0.0m), p.First().CurrencyType)}%, plus {FormatFee(p.Where(x => x.Action == "bankwithdrawfiat").Max(x => x.FlatFee ?? 0.0m), p.First().CurrencyType)}" : p.Any(x => x.IsMinMax.GetValueOrDefault()) ?
                                            $"{FormatFee(p.Where(x => x.Action == "bankwithdrawfiat").Min(x => x.MinFee ?? 0.0m), p.First().CurrencyType)} - {FormatFee(p.Where(x => x.Action == "bankwithdrawfiat").Max(x => x.MaxFee ?? 0.0m), p.First().CurrencyType)}%" :
                                            p.Any(x => x.IsFlat.GetValueOrDefault()) ?
                                            $"plus {FormatFee(p.Where(x => x.Action == "bankwithdrawfiat").Max(x => x.FlatFee ?? 0.0m), p.First().CurrencyType)}" :string.Empty
                                        }
                                },
                                _ => new List<ProductType>()
                            }
                        })
                    .ToList()
                })
            .OrderBy(a => a.Price)
            .ToList();

            return data;
        }

        public decimal SetFiat(decimal value)
        {
            _logger.Information(MembershipLoggers.SetFiatTracePointExecutionStarted);
            if (value.ToString().Contains('.'))
            {
                string v1 = value.ToString().Split('.')[0];
                string v2 = value.ToString().Split('.')[1];
                v2 = v2.Length > 2 ? v2.Remove(2) : v2;
                value = Convert.ToDecimal(v1 + "." + v2);
            }
            _logger.Information(MembershipLoggers.SetFiatTracePointExecutedSucessfully);
            return value;
        }

        public async Task<List<Vaults>> GetVaults(Guid customerId)
        {
            var vaults = await (
                from product in _memberContext.ProductsEntities
                join wallet in _memberContext.CustomerWalletEntites
                    on product.Code equals wallet.Currency
                //join merchant in _memberContext.MerchantEntities
                //    on wallet.MerchantId equals merchant.Id
                where wallet.Network == product.Network
                      && wallet.CustomerId == customerId
                      && wallet.Status == (int)RecordStatus.Active
                      && product.Type != null
                      && product.Type.ToLower() == "withdrawcrypto"
                      && product.StableCurrency == CommonConnection.BaseCurrency
                select new
                {
                    //MerchantId = merchant.Id,
                    //MerchantName = merchant.Name,
                    //IsDefault = merchant.IsDefault,
                    WalletId = wallet.Id,
                    Currency = wallet.Currency,
                    Network = wallet.Network,
                    Amount = wallet.Amount
                })
                .GroupBy(g => new { /*g.MerchantId, g.MerchantName, g.IsDefault */})
                .Select(group => new Vaults
                {
                    //Id = group.Key.MerchantId,
                    //Name = group.Key.MerchantName,
                    //IsDefault = group.Key.IsDefault,
                    Details = group
                        .GroupBy(c => c.Currency)
                        .Select(currencyGroup => new Details
                        {
                            Coin = currencyGroup.Key,
                            Code = currencyGroup.Key,
                            Networks = currencyGroup
                                .GroupBy(n => n.Network)
                                .Select(networkGroup => new CoinNetworks
                                {
                                    Id = networkGroup.First().WalletId,
                                    Name = networkGroup.Key,
                                    Balance = networkGroup.Sum(x => x.Amount)
                                })
                                .ToList()
                        })
                        .ToList()
                })
                .OrderByDescending(x => x.IsDefault ?? false)
                .ToListAsync();

            return vaults;
        }

        public async Task<Confirm> Confirm(Upgrade upgradeMembership, Guid customerId)
        {
            Confirm confirm = new Confirm();
            CustomerWalletEntity? customerWallet = await _memberContext.CustomerWalletEntites.Where(a => a.CustomerId == customerId && a.Id == upgradeMembership.CryptoWalletId).FirstOrDefaultAsync();
            if (customerWallet == null)
            {
                throw new DomainException(MembershipLoggers.CustomerWallet_Not_Found);
            }
            var productsEntity = await _memberContext.ProductsEntities.Where(c => c.Network == customerWallet.Network && c.Code == customerWallet.Currency && c.Type != null && c.Type.ToLower() == "withdrawcrypto").FirstOrDefaultAsync();
            decimal amountInBase = 0.0M;
            if (CommonConnection.ExchangeTicker != null)
            {
                amountInBase = MetafCalculations(customerWallet.Currency, productsEntity);
            }
            var address = productsEntity == null ? null : await _memberContext.ProductPairsEntities.Where(a => a.ProductId == productsEntity.Id).Select(a => a.ProviderAddress).FirstOrDefaultAsync();

            FillCryptoConfirmDto(upgradeMembership, amountInBase, confirm, address ?? string.Empty, customerId);

            return confirm;
        }

        public async Task<decimal?> MetfaOneCoinValue(string Currency)
        {
            if (Currency.ToLower() == "metaf")
            {
                HttpClient client = new HttpClient();
                string url = $"{CommonConnection.MetfaBaseURL}v4/public/ticker/price?symbol=metaf_usdt";
                HttpResponseMessage response = await client.GetAsync(url);
                response.EnsureSuccessStatusCode();
                string responseBody = await response.Content.ReadAsStringAsync();

                var metfaOneCoinValues = JsonConvert.DeserializeObject<MetfaOneCoinValues>(responseBody);

                if (metfaOneCoinValues != null && metfaOneCoinValues.result != null && metfaOneCoinValues.result.Length > 0)
                {
                    string? priceString = metfaOneCoinValues.result.First().p;
                    if (decimal.TryParse(priceString, out decimal price))
                    {
                        return price;
                    }
                }
            }
            return 0.0M;
        }

        public async Task<string> UpgradeMembership(Upgrade transactionViewModel, Guid customerId)
        {
            CustomerWalletEntity? customerWallet = await _memberContext.CustomerWalletEntites.Where(a => a.CustomerId == customerId && a.Id == transactionViewModel.CryptoWalletId).FirstOrDefaultAsync();
            decimal amount = _memberContext.commissionsMasterEntities.Where(a => a.Id == transactionViewModel.MembershipId).Select(a => a.Amount).FirstOrDefault() ?? 0.0m;
            if (customerWallet == null)
            {
                throw new DomainException(MembershipLoggers.CustomerWallet_Not_Found);
            }
            WithdrawCryptoValidations(customerWallet, amount);

            decimal? beforeCustomerWalletBalance = customerWallet.Amount;
            CustomerWalletMasterEntity? customerWalletMaster = await _memberContext.CustomerWalletMasterEntities.Where(a => a.Id == customerWallet.WalletId).FirstOrDefaultAsync();
            ProductsEntity? productsEntity = await _memberContext.ProductsEntities.Where(a => a.Code == customerWallet.Currency && a.Network == customerWallet.Network && a.Type != null && a.Type.ToLower() == "withdrawcrypto").FirstOrDefaultAsync();

            var customer = await _memberContext.CustomerEntities.Where(x => x.Id == customerId).FirstOrDefaultAsync();

            var (collectionVault, transactionEntity) = InsertWithdrawaTransactionMethod(transactionViewModel, customerWalletMaster, customerWallet, productsEntity, beforeCustomerWalletBalance, customer, amount);
            await withdrawfillgas(collectionVault);
            WithdrawaCryptoAmountUpdate(customerWalletMaster, customerWallet, amount);

            LoyaltyUpgradeTransactionMessage(customerId, transactionEntity);
            await _memberContext.SaveChangesAsync();
            return transactionEntity.TxId ?? string.Empty;
        }

        private async Task LoyaltyUpgradeTransactionMessage(Guid customerId, TransactionEntity transactionEntity)
        {
            var loyaltyData = JsonConvert.DeserializeObject<Loyalty>(CommonConnection.LoyaltyProgram);
            if (loyaltyData?.LoyaltyProgram.Enabled == true)
            {
                if (transactionEntity != null)
                {
                    var customerEntity = await _memberContext.CustomerEntities.Where(c => c.Id == transactionEntity.CustomerId).FirstOrDefaultAsync();

                    var loyaltyTopupTransaction = new LoyaltySummary
                    {
                        EventType = "transaction.completed",
                        Data = new LoyaltyDetails
                        {
                            TransactionId = transactionEntity?.Id.ToString(),
                            CustomerId = customerId.ToString(),
                            TransactionType = "Upgrade",
                            Amount = transactionEntity?.Amount ?? 0M,
                            Currency = transactionEntity?.TxWallet,
                            ProductName = customerEntity.MemberShipType ?? string.Empty
                        }
                    };
                    _ = Task.Run(() => _loyaltyQueueMessageSender.AzureQueueSendMessage(loyaltyTopupTransaction, _logger));
                }
            }
        }

        public static TransactionEntity FillUpgradeTransactionInsertion(Upgrade transactionViewModel, CustomerWalletMasterEntity? customerWalletMaster, CustomerWalletEntity customerWallet, TransactionEntity transactionEntity, TransactionsData transactionsData, decimal? beforeCustomerWalletBalance, decimal amount)
        {
            transactionEntity.AccNoOrCryptoAddress = customerWallet.Currency;
            transactionEntity.CustomerId = customerWallet.CustomerId;
            transactionEntity.CustomerWalletId = customerWallet.Id;
            transactionEntity.TxDate = DateTime.UtcNow;
            transactionEntity.TxId = transactionsData.TxId;
            transactionEntity.TxRef = transactionsData.txRefId;
            transactionEntity.TxSource = transactionsData.TxSource;
            transactionEntity.TxSubType = transactionsData.TxSubType;
            transactionEntity.TxType = transactionsData.TxType;
            transactionEntity.TxWallet = customerWallet.Currency;
            transactionEntity.Network = customerWallet.Network;

            transactionEntity.RateinBase = transactionsData.RateInBase;
            transactionEntity.Price = transactionsData.RateInBase;
            transactionEntity.Volume = amount;
            transactionEntity.Amount = amount;
            transactionEntity.Profit = amount;
            transactionEntity.NetProfit = amount;
            transactionEntity.CompanyProfit = amount;

            transactionEntity.Comission = 0;
            transactionEntity.Fee = 0;
            transactionEntity.FlatFee = 0;
            transactionEntity.AffilateFee = 0;
            transactionEntity.AffilateFeePercentage = 0;
            transactionEntity.OurCost = 0;
            transactionEntity.TotalComission = 0;
            transactionEntity.Before = customerWallet.Amount ?? 0.0M;
            transactionEntity.After = customerWallet.Amount;

            transactionEntity.ProductType = transactionsData.TxType != null && transactionsData.TxType.ToLower() == "deposit" ? "DepositCrypto" : "WithdrawCrypto";
            transactionEntity.State = CommonConnection.IsCardProvider == false ? "Approved" : transactionsData.status;
            transactionEntity.CreatedDate = DateTime.UtcNow;
            transactionEntity.Status = RecordStatus.Active;

            return transactionEntity;
        }

        public decimal ExchangeRate(string fromAsset, string toAsset, decimal amount)
        {
            _logger.Information(MembershipLoggers.ExchangeRateExectionStartedInservice);
            decimal oneCoinValue = GetCurrencyInCrypto(toAsset, fromAsset, 1);
            decimal data = amount * oneCoinValue;
            return (data);
        }

        #endregion Fee

        #region Admin

        public Task<IQueryable<MembershipSummary>> AdminMemberships()
        {
            _logger.Information(MembershipLoggers.MembershipKExecutionStartedInService);

            var membershipQuery = _memberContext.commissionsMasterEntities
                .Where(comm => comm.AffiliateReferralCode == null && comm.Status != RecordStatus.Delete)
                .OrderBy(comm => comm.RecOrder)
                .Select(comm => new MembershipSummary
                {
                    Id = comm.Id,
                    AccountType = comm.Type,
                    Name = comm.Name,
                    Price = comm.Amount,
                    //ReferralBonus = comm.ReferralBonus,
                    CreatedDate = comm.CreatedDate,
                    ModifiedDate = comm.ModifiedDate,
                    IsDefault = comm.IsDefault,
                    Status = comm.Status.ToString(),
                    RecOrder = comm.RecOrder,
                    IsFeeSetupCompleted = true
                });

            _logger.Information(MembershipLoggers.MembershipKExecutionCompletedInService);

            return Task.FromResult(membershipQuery);
        }

        public async Task<Membership?> GetAdminMembership(Guid id)
        {
            _logger.Information(MembershipLoggers.GetMembershipMethodExecutionStarted);

            var membershipdata = await (from mem in _memberContext.commissionsMasterEntities.AsQueryable()
                                        .Where(x => x.Id == id)
                                        select new Membership
                                        {
                                            Id = mem.Id,
                                            Name = mem.Name,
                                            Price = mem.Amount,
                                            //ReferralBonus = mem.ReferralBonus,
                                            AccountType = mem.Type
                                        }).FirstOrDefaultAsync();
            _logger.Information(MembershipLoggers.GetMembershipMethodExecutionCompleted);
            return membershipdata;
        }

        public async Task<string> MembershipUpdate(Membership membershipDetail, Guid id, Guid CustomerId)
        {
            var existingMembership = await _memberContext.commissionsMasterEntities.FirstOrDefaultAsync(cm => cm.Id == id);
            if (existingMembership != null)
            {
                if (_memberContext.commissionsMasterEntities.Where(a => a.AffiliateReferralCode == null && a.Type == membershipDetail.AccountType && a.Name == membershipDetail.Name && a.Id != id).Any())
                    throw new DomainException("name already exist");

                if (_memberContext.commissionsMasterEntities.Where(a => a.AffiliateReferralCode == null && a.Type == membershipDetail.AccountType && a.Amount == membershipDetail.Price && a.Id != id).Any())
                    throw new DomainException("Price already exists for another membership");

                if (existingMembership.Name != membershipDetail.Name && _memberContext.CustomerEntities.Where(a => a.ReferralCode == existingMembership.AffiliateReferralCode && a.MemberShipType == existingMembership.Name).Any())
                {
                    throw new DomainException("Name cannot be changed");
                }
                existingMembership.Name = membershipDetail.Name;
                existingMembership.Type = membershipDetail.AccountType;
                existingMembership.Amount = membershipDetail.Price;
                //existingMembership.ReferralBonus = membershipDetail.ReferralBonus;
                existingMembership.ModifiedDate = DateTime.Now;
                _memberContext.commissionsMasterEntities.Update(existingMembership);
            }
            _auditLogInsertion.InsertAuditLog(CustomerId, MembershipConstants.Commissions, MembershipConstants.UpdateCommission, "", "", membershipDetail.Metadata, JsonConvert.SerializeObject(membershipDetail), "Membership Commissions", existingMembership.Id, _logger, _configuration);

            await _memberContext.SaveChangesAsync();
            return "Saved successfully";
        }

        public async Task<string> CommissionsActiveInactive(RecordStatus recordStatus, Guid id)
        {
            var allCommissions = await _memberContext.commissionsMasterEntities.Where(c => c.Status != RecordStatus.Delete).ToListAsync();
            var activePersonals = allCommissions.Count(c => c.Type.ToLower() == "personal" && c.Status == RecordStatus.Active);
            var activeBusinesses = allCommissions.Count(c => c.Type.ToLower() == "business" && c.Status == RecordStatus.Active);
            _logger.Information(MembershipLoggers.UpdateMembershipStatusExectionStarted);
            var commission = await _memberContext.commissionsMasterEntities.Where(x => x.Id == id)
            .FirstOrDefaultAsync();
            if (recordStatus == RecordStatus.Inactive)
            {
                if (commission.Type.ToLower() == "personal" && activePersonals <= 1)
                {
                    throw new DomainException("At least one Personal account commission template must remain active.");
                }

                if (commission.Type.ToLower() == "business" && activeBusinesses <= 1)
                {
                    throw new DomainException("At least one Business account commission template must remain active.");
                }
            }
            if (commission != null)
            {
                if (commission.IsVaultSetUp == true && commission.IsCardsSetUp == true && commission.IsPaymentsSetUp == true && commission.IsExchangeSetUp == true && commission.IsBankSetUp == true)
                {
                    commission.Status = recordStatus;
                    _memberContext.Update(commission);
                    await _memberContext.SaveChangesAsync();
                }
                else
                {
                    throw new DomainException(MembershipLoggers.You_cant_change_state_untill_fees_is_set);
                }
            }
            else
            {
                throw new DomainException(MembershipLoggers.You_dont_have_affiliate_access);
            }
            //_auditLogInsertion.InsertAuditLog(commission.Id, MembershipConstants.Commissions, MembershipConstants.Membership, "", "", recordStatus.Metadata, JsonConvert.SerializeObject(recordStatus), "Membership Commissions", commission.Id, _logger, _configuration);

            _logger.Information(MembershipLoggers.UpdateMembershipStatusExectionCompleted);
            return $"membership status updated successfully.";
        }

        public async Task<string> SetAsDefault(Guid id)
        {
            _logger.Information(MembershipLoggers.SetAsDefault_Execution_Started_In_Service);
            var commisionMaster = await _memberContext.commissionsMasterEntities.Where(a => a.AffiliateReferralCode == null).ToListAsync();
            var commissionData = commisionMaster.FirstOrDefault(a => a.Id == id);
            if (commissionData == null)
            {
                throw new DomainException(MembershipLoggers.CommissionDataNotFound);
            }
            commisionMaster.Where(a => a.Id != id && a.Type == commissionData.Type).ToList().ForEach(a => a.IsDefault = false);
            _memberContext.commissionsMasterEntities.UpdateRange(commisionMaster);

            if (commissionData != null)
            {
                commissionData.IsDefault = true;
            }
            else
            {
                throw new DomainException("Commission data not found for the given ID.");
            }
            _memberContext.commissionsMasterEntities.Update(commissionData);
            await _memberContext.SaveChangesAsync();
            return "Updated successfully";
        }

        public async Task<List<Commissions>> CommissionsDetails(Guid id, string appName, Guid? customerId)
        {
            _logger.Information(MembershipLoggers.CommissionsExecutionStartedInService);

            var customer = await _memberContext.CustomerEntities
                .Where(a => a.CommissionMasterId == id)
                .FirstOrDefaultAsync();

            bool hasCustomerCommission = false;
            var app = (appName ?? string.Empty).Trim().ToLower();


            if (customerId.HasValue && customerId.Value != Guid.Empty)
            {
                hasCustomerCommission = await _memberContext.CommissionEntities.AnyAsync(x =>
                    x.CustomerId == customerId.Value
                    && x.CommissionsMasterId == id
                    && x.Status == 1
                    && (
                        (!string.IsNullOrEmpty(x.AppName) && x.AppName.ToLower() == app)
                        //|| (!string.IsNullOrEmpty(x.SharedApps) &&
                        //    ("," + x.SharedApps.ToLower() + ",").Contains("," + app + ","))
                    )
                );
            }

         
            Guid? selectedCustomerId =
                (!customerId.HasValue || customerId.Value == Guid.Empty)
                    ? null
                    : (hasCustomerCommission ? customerId.Value : null);
                        var query = await (
                from c in _memberContext.CommissionEntities
                join p in _memberContext.ProductsEntities on c.ProductId equals p.Id into productGroup
                from p in productGroup.DefaultIfEmpty()
                where
                    c.CommissionsMasterId == id
                    && c.Status == 1
                    && (p == null || p.Status == 1)

                
                    && (
                        (!string.IsNullOrEmpty(c.AppName) && c.AppName.ToLower() == app)
                        //|| (!string.IsNullOrEmpty(c.SharedApps)
                        //    && ("," + c.SharedApps.ToLower() + ",").Contains("," + app + ","))
                    )

                   
                    && (
                        (!customerId.HasValue || customerId.Value == Guid.Empty)
                            ? c.CustomerId == null
                            : (c.CustomerId == null || c.CustomerId == customerId.Value)
                    )

                select new CommissionRecords
                {
                    AppName = c.AppName,
                    Type = c.Action,
                    Name = p != null ? p.Lable : null,
                    MinFee = c.MinFee,
                    MaxFee = c.MaxFee,
                    FlatFee = c.FlatFee,
                    PRMinFee = c.PRMinFee,
                    PRMaxFee = c.PRMaxFee,
                    PRFlatFee = c.PRFlatFee,
                    IsMinMax = c.IsMinMax,
                    IsFlat = c.IsFlat,
                    IssuingFee = c.IssuingFee,
                    PRIssuingFee = c.PRIssuingFee,
                    MaintenanceFee = c.MaintenanceFee,
                    PRMaintenanceFee = c.PRMaintenanceFee,
                    CardCancellationFee = c.CardCancellationFee,
                    PRCardCancellationFee = c.PRCardCancellationFee,
                    ProductId = p != null ? p.Id : null,
                    Id = c.Id,
                    Network = p != null ? p.Network : null,
                    Logo = p != null ? p.Logo : null,
                    CurrencyType = p != null ? p.CurrencyType : null,
                    Currency = c.Currency,
                    RecOrder = c.RecOrder,
                    CommissionsMasterId = c.CommissionsMasterId,
                    ApplicableFor = p != null ? p.ApplicableFor : null,
                    MembershipApplicableFor = p != null ? p.MembershipApplicableFor : null,
                    Channel = c.Action == "PAYINFIAT" ? c.Channel : null,
                    IsCoinwiseExchangeComissions = CommonConnection.IsCoinwiseExchangeComissions,
                    RefMinFee = c.RefMinFee,
                    RefMaxFee = c.RefMaxFee,
                    RefType = c.RefType,
                    IsRefMinMax = c.IsRefMinMax,
                    Levels = c.Levels
                }
            )
            .OrderBy(a => a.Name)
            .ThenBy(a => a.Network)
            .ThenBy(a => a.RecOrder)
            .ToListAsync();




            if (appName.ToLower() == "cards" && customer != null)
            {
                var accountType = customer.AccountType?.Trim().ToLower();
                var memberType = customer.MemberShipType?.Trim().ToLower();
                query = query
         .Where(q =>
             (string.IsNullOrEmpty(q.ApplicableFor) ||
             !string.IsNullOrEmpty(accountType) && q.ApplicableFor.Contains(accountType, StringComparison.OrdinalIgnoreCase)) &&
             (string.IsNullOrEmpty(q.MembershipApplicableFor) ||
             !string.IsNullOrEmpty(memberType) && q.MembershipApplicableFor.Contains(memberType, StringComparison.OrdinalIgnoreCase))
         )
         .ToList();

            }

            // Step 4: Execute
            var commissionsData = query.OrderBy(a => a.RecOrder).ToList();

            if (appName.ToLower() == "exchange")
            {
                return ExchangeCommissions(commissionsData);
            }
            else if (appName.ToLower() == "banks")
            {
                return BanksCommissions(commissionsData);
            }
            else
            {
                return AllCommissions(commissionsData);
            }
        }
        public async Task<string> SaveVaults(AdminMembership saveVaults, string appName, Guid? customerId)
        {
            _logger.Information(MembershipLoggers.Save_Vaults_Exection_Started_In_service);

            LevelsValidation(saveVaults);

            var commissionsMaster = await _memberContext.commissionsMasterEntities
                .FirstOrDefaultAsync(a => a.Id == saveVaults.MembershipId);

            if (commissionsMaster == null)
                throw new DomainException(MembershipLoggers.Membership_Does_not_found);

            appName = (appName ?? string.Empty).Trim();

            var baseCommissions = await _memberContext.CommissionEntities
                .Where(x => x.CommissionsMasterId == commissionsMaster.Id
                         && x.AppName != null
                         && (x.AppName.ToLower() == appName.ToLower() || x.SharedApps.ToLower() == appName.ToLower())
                         && x.CustomerId == null)
                .ToListAsync();

            //Target commissions - depends on customerId
            var targetCommissions = await _memberContext.CommissionEntities
                .Where(x => x.CommissionsMasterId == commissionsMaster.Id
                         && x.AppName != null
                         && x.AppName.ToLower() == appName.ToLower()
                         && x.CustomerId == customerId)
                .ToListAsync();

            await SaveCommissionData(saveVaults, appName, commissionsMaster, baseCommissions, targetCommissions, customerId);

            _logger.Information(MembershipLoggers.Save_Vaults_Exection_Completed_In_service);

            _auditLogInsertion.InsertAuditLog(
                commissionsMaster.Id,
                MembershipConstants.Commissions,
                MembershipConstants.Membership,
                "", "",
                saveVaults.Metadata,
                JsonConvert.SerializeObject(saveVaults),
                customerId == null ? "Membership fees (Global)" : $"Membership fees (Customer: {customerId})",
                commissionsMaster.Id,
                _logger,
                _configuration
            );

            return "saved successfully.";
        }

        private static void LevelsValidation(AdminMembership saveVaults)
        {
            if (saveVaults?.Comissions == null || !saveVaults.Comissions.Any())
                return;

            saveVaults.Comissions
                .SelectMany(c => c.Data ?? Enumerable.Empty<ComissionsData>())
                .Where(d => d.IsRefMinMax == true && !string.IsNullOrWhiteSpace(d.Levels))
                .ToList()
                .ForEach(d => ValidateLevelsMustBe100(d.Levels));
        }



        #endregion Admin

        private static void ValidateLevelsMustBe100(string? levels)
        {
            if (string.IsNullOrWhiteSpace(levels))
                throw new DomainException("Levels is required.");

            var values = levels
                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(x => x.Trim())
                .Select(x =>
                    decimal.TryParse(x, NumberStyles.Number, CultureInfo.InvariantCulture, out var v)
                        ? v
                        : throw new DomainException($"Levels contains invalid number: {x}")
                )
                .ToList();

            if (values.Any(v => v < 0))
                throw new DomainException("Levels cannot contain negative values.");

            var total = values.Sum();
            if (total != 100m)
            {
                var formattedTotal = total % 1 == 0
                    ? total.ToString("#,##0", CultureInfo.InvariantCulture)
                    : total.ToString("#,##0.############################", CultureInfo.InvariantCulture);

                throw new DomainException(
                    $"Levels total must be 100%. Current total is {formattedTotal}."
                );
            }

        }

        private async Task SaveCommissionData(AdminMembership saveVaults, string appName, CommissionsMasterEntity commissionsMaster,
List<CommissionEntity> baseCommissions, List<CommissionEntity> targetCommissions, Guid? customerId)
        {
            if (saveVaults?.Comissions == null) return;

            bool isExchange = appName != null &&
                appName.Equals("exchange", StringComparison.OrdinalIgnoreCase);

            bool isCoinwise = CommonConnection.IsCoinwiseExchangeComissions;

            foreach (var vault in saveVaults.Comissions)
            {
                if (vault?.Data == null) continue;

                foreach (var vaultData in vault.Data)
                {
                    // ✅ Identify products to process
                    List<Guid> productIdsToProcess = new();

                    if (isExchange && !isCoinwise)
                    {
                        // ✅ Exchange: Process ALL products available for this Action (Buy/Sell)
                        productIdsToProcess = baseCommissions.Where(x =>
                                x.AppName != null && x.AppName.Equals("exchange", StringComparison.OrdinalIgnoreCase) &&
                                x.Action == vault.Action && x.ProductId.HasValue).Select(x => x.ProductId.Value).Distinct().ToList();
                    }
                    else
                    {
                        // ✅ Non-exchange OR coinwise enabled: process only UI product
                        if (!vaultData.ProductId.HasValue)
                            continue;

                        productIdsToProcess.Add(vaultData.ProductId.Value);
                    }

                    // ✅ Loop each product and update/insert
                    foreach (var productId in productIdsToProcess)
                    {

                        string inputChannel = null;

                        if (vault.Action.Equals("PAYINFIAT", StringComparison.OrdinalIgnoreCase))
                            inputChannel = vaultData.Network;

                        var existing = await _memberContext.CommissionEntities.FirstOrDefaultAsync(c => c.CommissionsMasterId == commissionsMaster.Id &&
     c.ProductId == productId && c.Action == vault.Action && c.Currency == vaultData.Currency && c.CustomerId == customerId && (vault.Action != "PAYINFIAT" || c.Channel == inputChannel));

                        if (existing != null)
                        {
                            var template = baseCommissions.FirstOrDefault(x => x.ProductId == productId &&
     x.Action == vault.Action && (vault.Action != "PAYINFIAT" || x.Channel == inputChannel));


                            existing.MinFee = vaultData.MinFee;
                            existing.MaxFee = vaultData.MaxFee;
                            existing.FlatFee = vaultData.FlatFee;
                            existing.IsMinMax = vaultData.IsMinMax;
                            existing.IsFlat = vaultData.IsFlat;


                            //existing.Channel = vault.Action == "PAYINFIAT" ? inputChannel : template?.Channel;

                            existing.IssuingFee = vaultData.IssuingFee;
                            existing.CardCancellationFee = vaultData.CardCancellationFee;
                            existing.MaintenanceFee = vaultData.MaintenanceFee;

                            existing.PRMinFee = vaultData.PRMinFee;
                            existing.PRMaxFee = vaultData.PRMaxFee;
                            existing.PRFlatFee = vaultData.PRFlatFee;
                            existing.PRIssuingFee = vaultData.PRIssuingFee;
                            existing.PRCardCancellationFee = vaultData.PRCardCancellationFee;
                            existing.PRMaintenanceFee = vaultData.PRMaintenanceFee;

                            existing.CurrencyType = vaultData.CurrencyType;

                            existing.IsRefMinMax = vaultData.IsRefMinMax;
                            existing.RefMinFee = vaultData.IsRefMinMax == true ? vaultData.RefMinFee : null;
                            existing.RefMaxFee = vaultData.IsRefMinMax == true ? vaultData.RefMaxFee : null;
                            existing.RefType = vaultData.IsRefMinMax == true ? DefaultIfEmpty(vaultData.RefType, "Transaction Amount") : null;
                            existing.Levels = vaultData.IsRefMinMax == true ? DefaultIfEmpty(vaultData.Levels, "100") : null;

                            if (template != null)
                            {
                                existing.MembershipType = template.MembershipType;
                                existing.CommissionsMasterId = template.CommissionsMasterId;
                                existing.AppName = template.AppName;
                                existing.Action = template.Action;
                                //existing.Channel = template.Channel;


                                existing.CommonCardIssuingFee = template.CommonCardIssuingFee;
                                existing.PRCommonCardIssuingFee = template.PRCommonCardIssuingFee;

                                existing.FreightFee = template.FreightFee;
                                existing.NonEEAConsumptionFee = template.NonEEAConsumptionFee;
                                existing.PRNonEEAConsumptionFee = template.PRNonEEAConsumptionFee;

                                existing.RechargeMinFee = template.RechargeMinFee;
                                existing.PRRechargeMinFee = template.PRRechargeMinFee;
                                existing.RechargeMaxFee = template.RechargeMaxFee;
                                existing.PRRechargeMaxFee = template.PRRechargeMaxFee;

                                existing.ATMBalanceInquiryFee = template.ATMBalanceInquiryFee;
                                existing.PRATMBalanceInquiryFee = template.PRATMBalanceInquiryFee;
                                existing.ATMDailyWithdrawalLimit = template.ATMDailyWithdrawalLimit;

                                existing.TransactionFee = template.TransactionFee;
                                existing.PRTransactionFee = template.PRTransactionFee;

                                existing.MinLimit = template.MinLimit;
                                existing.PRMinLimit = template.PRMinLimit;
                                existing.MaxLimit = template.MaxLimit;
                                existing.PRMaxLimit = template.PRMaxLimit;

                                existing.MaintenanceFee = template.MaintenanceFee;
                                existing.PRMaintenanceFee = template.PRMaintenanceFee;

                                existing.AccountBalanceLimit = template.AccountBalanceLimit;
                                existing.PRAccountBalanceLimit = template.PRAccountBalanceLimit;

                                existing.MonthlyRechargeLimit = template.MonthlyRechargeLimit;
                                existing.PRMonthlyRechargeLimit = template.PRMonthlyRechargeLimit;

                                existing.DailyRechargeLimit = template.DailyRechargeLimit;
                                existing.PRDailyRechargeLimit = template.PRDailyRechargeLimit;

                                existing.DailyPaymentLimit = template.DailyPaymentLimit;
                                existing.PRDailyPaymentLimit = template.PRDailyPaymentLimit;

                                existing.ATMDailyWithdrawalLimit = template.ATMDailyWithdrawalLimit;
                                existing.PRATMDailyWithdrawalLimit = template.PRATMDailyWithdrawalLimit;

                                existing.SpendingLimit = template.SpendingLimit;
                                existing.PRSpendingLimit = template.PRSpendingLimit;

                                existing.RechargeMinLimit = template.RechargeMinLimit;
                                existing.PRRechargeMinLimit = template.PRRechargeMinLimit;

                                existing.RechargeMaxLimit = template.RechargeMaxLimit;
                                existing.PRRechargeMaxLimit = template.PRRechargeMaxLimit;

                                existing.FirstRechargeAmount = template.FirstRechargeAmount;
                                existing.PRFirstRechargeAmount = template.PRFirstRechargeAmount;
                                existing.SharedApps = template.SharedApps;


                                existing.AtmWithdrawlFee = template.AtmWithdrawlFee;
                                existing.PRAtmWithdrawlFee = template.PRAtmWithdrawlFee;
                                existing.IsFixedFee = template.IsFixedFee;
                            }
                            existing.ModifiedDate = DateTime.UtcNow;
                            existing.ModifiedBy = saveVaults.ModifiedBy;
                            existing.Status = (int)RecordStatus.Active;

                            // _memberContext.CommissionEntities.Update(existing);
                        }
                        else
                        {
                            var template = baseCommissions.FirstOrDefault(x =>
    x.ProductId == productId &&
    x.Action == vault.Action &&
    (vault.Action != "PAYINFIAT" || x.Channel == inputChannel));

                            var commission = new CommissionEntity
                            {
                                Id = Guid.NewGuid(),
                                CommissionsMasterId = commissionsMaster.Id,
                                CustomerId = customerId,

                                MembershipType = commissionsMaster.Name,
                                AppName = appName,
                                Action = vault.Action,
                                ProductId = productId,
                                Currency = vaultData.Currency,
                                Channel = vault.Action == "PAYINFIAT" ? inputChannel : template?.Channel,
                                MinFee = vaultData.MinFee,
                                MaxFee = vaultData.MaxFee,
                                IsMinMax = vaultData.IsMinMax,
                                FlatFee = vaultData.FlatFee,
                                IsFlat = vaultData.IsFlat,

                                PRMinFee = vaultData.PRMinFee,
                                PRMaxFee = vaultData.PRMaxFee,
                                PRFlatFee = vaultData.PRFlatFee,

                                IssuingFee = vaultData.IssuingFee,
                                PRIssuingFee = vaultData.PRIssuingFee,

                                CardCancellationFee = vaultData.CardCancellationFee,
                                PRCardCancellationFee = vaultData.PRCardCancellationFee,

                                MaintenanceFee = vaultData.MaintenanceFee,
                                PRMaintenanceFee = vaultData.PRMaintenanceFee,

                                CurrencyType = vaultData.CurrencyType,

                                UserCreated = saveVaults.ModifiedBy,
                                CreatedDate = DateTime.UtcNow,

                                // ✅ Copy fields from template
                                CommonCardIssuingFee = template?.CommonCardIssuingFee ?? 0,
                                PRCommonCardIssuingFee = template?.PRCommonCardIssuingFee ?? 0,

                                FreightFee = template?.FreightFee ?? 0,
                                NonEEAConsumptionFee = template?.NonEEAConsumptionFee ?? 0,
                                PRNonEEAConsumptionFee = template?.PRNonEEAConsumptionFee ?? 0,

                                RechargeMinFee = template?.RechargeMinFee ?? 0,
                                PRRechargeMinFee = template?.PRRechargeMinFee ?? 0,
                                RechargeMaxFee = template?.RechargeMaxFee ?? 0,
                                PRRechargeMaxFee = template?.PRRechargeMaxFee ?? 0,

                                ATMBalanceInquiryFee = template?.ATMBalanceInquiryFee ?? 0,
                                PRATMBalanceInquiryFee = template?.PRATMBalanceInquiryFee ?? 0,

                                TransactionFee = template?.TransactionFee ?? 0,
                                PRTransactionFee = template?.PRTransactionFee ?? 0,

                                MinLimit = template?.MinLimit ?? 0,
                                PRMinLimit = template?.PRMinLimit ?? 0,
                                MaxLimit = template?.MaxLimit ?? 0,
                                PRMaxLimit = template?.PRMaxLimit ?? 0,

                                AccountBalanceLimit = template?.AccountBalanceLimit ?? 0,
                                PRAccountBalanceLimit = template?.PRAccountBalanceLimit ?? 0,

                                MonthlyRechargeLimit = template?.MonthlyRechargeLimit ?? 0,
                                PRMonthlyRechargeLimit = template?.PRMonthlyRechargeLimit ?? 0,

                                DailyRechargeLimit = template?.DailyRechargeLimit ?? 0,
                                PRDailyRechargeLimit = template?.PRDailyRechargeLimit ?? 0,

                                DailyPaymentLimit = template?.DailyPaymentLimit ?? 0,
                                PRDailyPaymentLimit = template?.PRDailyPaymentLimit ?? 0,

                                ATMDailyWithdrawalLimit = template?.ATMDailyWithdrawalLimit ?? 0,
                                PRATMDailyWithdrawalLimit = template?.PRATMDailyWithdrawalLimit ?? 0,

                                SpendingLimit = template?.SpendingLimit ?? 0,
                                PRSpendingLimit = template?.PRSpendingLimit ?? 0,

                                RechargeMinLimit = template?.RechargeMinLimit ?? 0,
                                PRRechargeMinLimit = template?.PRRechargeMinLimit ?? 0,
                                IsFixedFee = template?.IsFixedFee,

                                RechargeMaxLimit = template?.RechargeMaxLimit ?? 0,
                                PRRechargeMaxLimit = template?.PRRechargeMaxLimit ?? 0,
                                FirstRechargeAmount = template?.FirstRechargeAmount ?? 0,
                                PRFirstRechargeAmount = template?.PRFirstRechargeAmount ?? 0,
                                AtmWithdrawlFee = template?.AtmWithdrawlFee ?? 0,
                                PRAtmWithdrawlFee = template?.PRAtmWithdrawlFee ?? 0,
                                SharedApps = template?.SharedApps,

                                IsRefMinMax = vaultData.IsRefMinMax,
                                RefMinFee = vaultData.IsRefMinMax == true ? vaultData.RefMinFee : null,
                                RefMaxFee = vaultData.IsRefMinMax == true ? vaultData.RefMaxFee : null,
                                RefType = vaultData.IsRefMinMax == true ? DefaultIfEmpty(vaultData.RefType, "Transaction Amount") : null,
                                Levels = vaultData.IsRefMinMax == true ? DefaultIfEmpty(vaultData.Levels, "100") : null,


                                Status = (int)RecordStatus.Active
                            };

                            await _memberContext.CommissionEntities.AddAsync(commission);
                            targetCommissions.Add(commission);
                        }
                    }
                }
            }

            // ✅ Only set master flags when saving GLOBAL commissions
            if (customerId == null)
            {
                switch ((appName ?? string.Empty).ToLower())
                {
                    case "wallets": commissionsMaster.IsVaultSetUp = true; break;
                    case "payments": commissionsMaster.IsPaymentsSetUp = true; break;
                    case "cards": commissionsMaster.IsCardsSetUp = true; break;
                    case "exchange": commissionsMaster.IsExchangeSetUp = true; break;
                    case "banks": commissionsMaster.IsBankSetUp = true; break;
                }

                if (commissionsMaster.Status != RecordStatus.Active
                    && (commissionsMaster.IsVaultSetUp ?? false)
                    && (commissionsMaster.IsCardsSetUp ?? false)
                    && (commissionsMaster.IsPaymentsSetUp ?? false)
                    && (commissionsMaster.IsExchangeSetUp ?? false)
                    && (commissionsMaster.IsBankSetUp ?? false))
                {
                    commissionsMaster.Status = RecordStatus.Active;
                }

                _memberContext.commissionsMasterEntities.Update(commissionsMaster);
            }

            await _memberContext.SaveChangesAsync();
        }

        #region Private methods

        private static CommissionsMasterEntity FillMerbershipModelToCommissionsMasterEntity(Membership memberShip, CustomerEntity customer, Guid customerId)
        {
            return new()
            {
                Id = Guid.NewGuid(),
                Name = memberShip.Name,
                Type = memberShip.AccountType,
                AffiliateReferralCode = customer.AffiliateReferralCode,
                Amount = memberShip.Price,
                //ReferralBonus = memberShip.ReferralBonus,
                IsDefault = false,
                IsVaultSetUp = false,
                IsCardsSetUp = false,
                IsPaymentsSetUp = false,
                IsBankSetUp = false,
                IsExchangeSetUp = false,
                Status = RecordStatus.Inactive,
                CreatedDate = DateTime.Now,
                CreatedBy = customer.UserName,
                AffiliateCustomerId = customerId
            };
        }

        private static string DefaultIfEmpty(string? value, string defaultValue) =>
    string.IsNullOrWhiteSpace(value) ? defaultValue : value;


        private static List<Commissions> AllCommissions(IEnumerable<CommissionRecords> commissionsData)
        {
            return commissionsData
                .GroupBy(r => r.AppName)
                .Select(appGroup => new Commissions
                {
                    ProductName = appGroup.Key,
                    Actions = appGroup
                        .GroupBy(r => r.Type)
                        .Select(typeGroup => new Actions
                        {
                            Action = typeGroup.Key,
                            RecOrder = typeGroup.Min(a => a.RecOrder),
                            Data = typeGroup


                                .Select(nameGroup => new CommissionDetails
                                {
                                    Id = nameGroup.Id,
                                    Name = (typeGroup.Key == "PAYOUTCRYPTO" || typeGroup.Key == "PAYOUTFIAT") ? nameGroup.Name + " - " + nameGroup.Currency : nameGroup.Name,
                                    MinFee = nameGroup.MinFee,
                                    MaxFee = nameGroup.MaxFee,
                                    FlatFee = nameGroup.FlatFee,
                                    PRMinFee = nameGroup.PRMinFee,
                                    PRMaxFee = nameGroup.PRMaxFee,
                                    PRFlatFee = nameGroup.PRFlatFee,
                                    IsMinMax = nameGroup.IsMinMax,
                                    IsFlat = nameGroup.IsFlat,
                                    IssuingFee = nameGroup.IssuingFee,
                                    PRIssuingFee = nameGroup.PRIssuingFee,
                                    MaintenanceFee = nameGroup.MaintenanceFee,
                                    PRMaintenanceFee = nameGroup.PRMaintenanceFee,
                                    CardCancellationFee = nameGroup.CardCancellationFee,
                                    PRCardCancellationFee = nameGroup.PRCardCancellationFee,
                                    ProductId = nameGroup.ProductId,
                                    Network = typeGroup.Key == "PAYINFIAT" ? nameGroup.Channel : nameGroup.Network,
                                    Logo = nameGroup.Logo,
                                    CurrencyType = nameGroup.CurrencyType,
                                    Currency = nameGroup.Currency,
                                    RefMinFee = nameGroup.RefMinFee,
                                    RefMaxFee = nameGroup.RefMaxFee,
                                    RefType = nameGroup.RefType,
                                    IsRefMinMax = nameGroup.IsRefMinMax,
                                    Levels = nameGroup.Levels
                                })
                                .OrderBy(a => a.Network).ThenBy(a => a.Name).ToList()
                        }).OrderBy(a => a.RecOrder).ToList()
                })
                .ToList();
        }




        private static List<Commissions> BanksCommissions(IEnumerable<CommissionRecords> commissionsData)
        {
            return commissionsData
                                    .GroupBy(r => r.AppName)
                                    .Select(appGroup => new Commissions
                                    {
                                        ProductName = appGroup.Key,
                                        Actions = appGroup
                                            .GroupBy(r => r.Type)
                                            .Select(typeGroup => new Actions
                                            {
                                                Action = typeGroup.Key,
                                                Data = typeGroup
                                                    .GroupBy(nameGroup => nameGroup.Name)
                                                    .Select(nameGroup => new CommissionDetails
                                                    {
                                                        Id = nameGroup.First().Id,
                                                        Name = nameGroup.Key,
                                                        MinFee = nameGroup.First().MinFee,
                                                        MaxFee = nameGroup.First().MaxFee,
                                                        FlatFee = nameGroup.First().FlatFee,
                                                        PRMinFee = nameGroup.First().PRMinFee,
                                                        PRMaxFee = nameGroup.First().PRMaxFee,
                                                        PRFlatFee = nameGroup.First().PRFlatFee,
                                                        IsMinMax = nameGroup.First().IsMinMax,
                                                        IsFlat = nameGroup.First().IsFlat,
                                                        IssuingFee = nameGroup.First().IssuingFee,
                                                        PRIssuingFee = nameGroup.First().PRIssuingFee,
                                                        MaintenanceFee = nameGroup.First().MaintenanceFee,
                                                        PRMaintenanceFee = nameGroup.First().PRMaintenanceFee,
                                                        CardCancellationFee = nameGroup.First().CardCancellationFee,
                                                        PRCardCancellationFee = nameGroup.First().PRCardCancellationFee,
                                                        ProductId = nameGroup.First().ProductId,
                                                        Network = nameGroup.First().Network,
                                                        Logo = nameGroup.First().Logo,
                                                        CurrencyType = nameGroup.First().CurrencyType,
                                                        Currency = nameGroup.First().Currency,
                                                        RecOrder = nameGroup.First().RecOrder,
                                                        RefMinFee = nameGroup.First().RefMinFee,
                                                        RefMaxFee = nameGroup.First().RefMaxFee,
                                                        RefType = nameGroup.First().RefType,
                                                        IsRefMinMax = nameGroup.First().IsRefMinMax,
                                                        Levels = nameGroup.First().Levels

                                                    }).OrderBy(a => a.Network).ThenBy(a => a.Name).ToList()
                                            }).OrderBy(a => a.Action).ToList()
                                    })
                                    .ToList();
        }


        private static List<Commissions> ExchangeCommissions(IEnumerable<CommissionRecords> commissionsData)
        {

            if (CommonConnection.IsCoinwiseExchangeComissions == false)
            {
                return commissionsData
                .GroupBy(r => r.AppName)
                .Select(appGroup => new Commissions
                {
                    ProductName = appGroup.Key,
                    Actions = appGroup
                        .GroupBy(r => r.Type)
                        .Select(typeGroup => new Actions
                        {
                            Action = typeGroup.Key,
                            Data = typeGroup
                                .GroupBy(nameGroup => nameGroup.Name)
                                .Select(nameGroup => new CommissionDetails
                                {
                                    Id = nameGroup.First().Id,
                                    Name = nameGroup.Key,
                                    MinFee = nameGroup.First().MinFee,
                                    MaxFee = nameGroup.First().MaxFee,
                                    FlatFee = nameGroup.First().FlatFee,
                                    PRMinFee = nameGroup.First().PRMinFee,
                                    PRMaxFee = nameGroup.First().PRMaxFee,
                                    PRFlatFee = nameGroup.First().PRFlatFee,
                                    IsMinMax = nameGroup.First().IsMinMax,
                                    IsFlat = nameGroup.First().IsFlat,
                                    IssuingFee = nameGroup.First().IssuingFee,
                                    PRIssuingFee = nameGroup.First().PRIssuingFee,
                                    MaintenanceFee = nameGroup.First().MaintenanceFee,
                                    PRMaintenanceFee = nameGroup.First().PRMaintenanceFee,
                                    CardCancellationFee = nameGroup.First().CardCancellationFee,
                                    PRCardCancellationFee = nameGroup.First().PRCardCancellationFee,
                                    ProductId = nameGroup.First().ProductId,
                                    Network = nameGroup.First().Network,
                                    Logo = nameGroup.First().Logo,
                                    CurrencyType = nameGroup.First().CurrencyType,
                                    Currency = nameGroup.First().Currency,
                                    IsCoinwiseExchangeComissions = CommonConnection.IsCoinwiseExchangeComissions,
                                    RefMinFee = nameGroup.First().RefMinFee,
                                    RefMaxFee = nameGroup.First().RefMaxFee,
                                    RefType = nameGroup.First().RefType,
                                    IsRefMinMax = nameGroup.First().IsRefMinMax,
                                    Levels = nameGroup.First().Levels
                                }).OrderBy(x => x.Name).ThenBy(x => x.Network).Take(1).ToList()
                        }).ToList()
                })
                .ToList();

            }
            else
            {
                return commissionsData
                    .GroupBy(r => r.AppName)
                    .Select(appGroup => new Commissions
                    {
                        ProductName = appGroup.Key,
                        Actions = appGroup
                            .GroupBy(r => r.Type)
                            .Select(typeGroup => new Actions
                            {
                                Action = typeGroup.Key,
                                Data = typeGroup
                                    // ✅ REMOVE DUPLICATES HERE
                                    .GroupBy(r => new { r.Name, r.Currency, r.ProductId, r.Network, r.Type })
                                    .Select(g => g.First())
                                    .Select(r => new CommissionDetails
                                    {
                                        Id = r.Id,
                                        Name = $"{r.Name} - {r.Currency}",

                                        MinFee = r.MinFee,
                                        MaxFee = r.MaxFee,
                                        FlatFee = r.FlatFee,
                                        PRMinFee = r.PRMinFee,
                                        PRMaxFee = r.PRMaxFee,
                                        PRFlatFee = r.PRFlatFee,
                                        IsMinMax = r.IsMinMax,
                                        IsFlat = r.IsFlat,
                                        IssuingFee = r.IssuingFee,
                                        PRIssuingFee = r.PRIssuingFee,
                                        MaintenanceFee = r.MaintenanceFee,
                                        PRMaintenanceFee = r.PRMaintenanceFee,
                                        CardCancellationFee = r.CardCancellationFee,
                                        PRCardCancellationFee = r.PRCardCancellationFee,
                                        ProductId = r.ProductId,
                                        Network = r.Network,
                                        Logo = r.Logo,
                                        CurrencyType = r.CurrencyType,
                                        Currency = r.Currency,
                                        IsCoinwiseExchangeComissions = CommonConnection.IsCoinwiseExchangeComissions,
                                        RefMinFee = r.RefMinFee,
                                        RefMaxFee = r.RefMaxFee,
                                        RefType = r.RefType,
                                        IsRefMinMax = r.IsRefMinMax,
                                        Levels = r.Levels
                                    }).OrderBy(x => x.Name).ThenBy(x => x.Network).ToList()
                            }).ToList()
                    })
                    .ToList();
            }

        }




        private List<CommissionRecords> ExistingCommissionsData(Guid id, string appName)
        {
            return (from c in _memberContext.CommissionEntities
                    join p in _memberContext.ProductsEntities on c.ProductId equals p.Id
                    where c.CommissionsMasterId == id && p.AppName != null && p.AppName.ToLower() == appName.ToLower()
                    select new CommissionRecords
                    {
                        AppName = c.AppName,
                        Type = p.Type,
                        Name = p.Lable,
                        MinFee = c.MinFee,
                        MaxFee = c.MaxFee,
                        FlatFee = c.FlatFee,
                        PRMinFee = c.PRMinFee,
                        PRMaxFee = c.PRMaxFee,
                        PRFlatFee = c.PRFlatFee,
                        IsMinMax = c.IsMinMax,
                        IsFlat = c.IsFlat,
                        IssuingFee = c.IssuingFee,
                        PRIssuingFee = c.PRIssuingFee,
                        MaintenanceFee = c.MaintenanceFee,
                        PRMaintenanceFee = c.PRMaintenanceFee,
                        CardCancellationFee = c.CardCancellationFee,
                        PRCardCancellationFee = c.PRCardCancellationFee,
                        ProductId = p.Id,
                        Id = c.Id,
                        Network = p.Network,
                        Logo = p.Logo,
                        CurrencyType = p.CurrencyType,
                        Currency = c.Currency,
                        RecOrder = c.RecOrder
                    }).OrderBy(a => a.RecOrder).ToList();
        }

        private List<CommissionRecords> CommissionData(string appName, CommissionsMasterEntity? masterData)
        {
            return (from c in _memberContext.CommissionEntities
                    join p in _memberContext.ProductsEntities on c.ProductId equals p.Id
                    where masterData != null && c.CommissionsMasterId == masterData.Id && p.AppName != null && p.AppName.ToLower() == appName.ToLower()
                    select new CommissionRecords
                    {
                        AppName = c.AppName,
                        Type = p.Type,
                        Name = p.Lable,
                        MinFee = null,
                        MaxFee = null,
                        FlatFee = null,
                        PRMinFee = c.MinFee,
                        PRMaxFee = c.MaxFee,
                        PRFlatFee = c.PRFlatFee,
                        IsMinMax = false,
                        IsFlat = false,
                        IssuingFee = null,
                        PRIssuingFee = c.IssuingFee,
                        MaintenanceFee = null,
                        PRMaintenanceFee = c.MaintenanceFee,
                        CardCancellationFee = null,
                        PRCardCancellationFee = c.CardCancellationFee,
                        ProductId = p.Id,
                        Id = c.Id,
                        Network = p.Network,
                        Logo = p.Logo,
                        CurrencyType = p.CurrencyType,
                        Currency = c.Currency,
                        RecOrder = c.RecOrder
                    }).ToList();
        }

        private static string GetFeeText(decimal? MinFee, decimal? MaxFee, decimal? FlatFee, bool? IsMinMax, bool? IsFlat, decimal? IssuingFee, string? Currency, string? CurrencyType, string? action)
        {

            if (!string.IsNullOrEmpty(action) && action.ToUpper() == "BANKACCOUNTCREATION")
            {
                return $"{(IssuingFee ?? 0):0.##} {Currency}";
            }
            string GetFeeFormat(decimal? fee)
            {
                return CurrencyType != null && CurrencyType.ToLower() == "crypto" ? $"{fee:0.####}" : $"{fee:0.##}";
            }
            if (IsMinMax == true && IsFlat == false)
            {
                if (MinFee.HasValue && MaxFee.HasValue)
                {
                    return $"{GetFeeFormat(MinFee)} or {GetFeeFormat(MaxFee)}% {Currency} whichever is higher";
                }
                else if (MinFee.HasValue)
                {
                    return $"{GetFeeFormat(MinFee)} {Currency}";
                }
                else
                {
                    return $"{GetFeeFormat(MaxFee)}% {Currency}";
                }
            }
            else if (IsMinMax == false && IsFlat == true)
            {
                return $"{GetFeeFormat(FlatFee)} {Currency}";
            }
            else if (IsMinMax == true && IsFlat == true)
            {
                string feeText = "";

                if (MinFee.HasValue && MaxFee.HasValue)
                {
                    feeText = $"{GetFeeFormat(MinFee)} or {GetFeeFormat(MaxFee)}% {Currency} whichever is higher";
                }
                else if (MinFee.HasValue)
                {
                    feeText = $"{GetFeeFormat(MinFee)} {Currency}";
                }
                else
                {
                    feeText = $"{GetFeeFormat(MaxFee)}% {Currency}";
                }

                if (FlatFee.HasValue)
                {
                    feeText += $" + {GetFeeFormat(FlatFee)} {Currency}";
                }

                return feeText;
            }
            else
            {
                return "No fee";
            }
        }

        private static string FormatFee(decimal fee, string? currencyType)
        {
            return currencyType != null && currencyType.ToLower() == "crypto" ? $"{fee:0.####}" : $"{fee:0.##}";
        }

        private decimal MetafCalculations(string? coin, ProductsEntity? productsEntity)
        {
            decimal amountInBase;
            decimal? oneCoinValueMetaf;
            ExchangeTicker? exchangeTicker = JsonConvert.DeserializeObject<ExchangeTicker>(CommonConnection.ExchangeTicker);
            if (!string.IsNullOrEmpty(productsEntity?.Code) && productsEntity.Code.ToLower() == exchangeTicker?.ExchangeCurrency?.ToLower())
            {
                var configurationData = EnvConfiguration.GetValueFromConfiguration(CommonConnection.DBConnection).FirstOrDefault();
                ConfigurationVm? metafConfigurationData = configurationData?.ValueorJson != null ? JsonConvert.DeserializeObject<ConfigurationVm>(configurationData.ValueorJson) : null;
                if (metafConfigurationData?.FetchFromExchange == true)
                {
                    oneCoinValueMetaf = Task.Run(() => MetfaOneCoinValue(productsEntity.Code)).Result ?? 0;
                }
                else
                {
                    oneCoinValueMetaf = Convert.ToDecimal(metafConfigurationData?.FixedValue);
                }
                amountInBase = _providerService.CryptoToFiatConverter("USDT", CommonConnection.BaseCurrency, oneCoinValueMetaf ?? 0.0M);
            }
            else
            {
                if (string.IsNullOrEmpty(coin))
                {
                    throw new DomainException(MembershipLoggers.Coin_Not_Found);
                }
                amountInBase = _providerService.CryptoToFiatConverter(coin, CommonConnection.BaseCurrency, 1);
            }

            return amountInBase;
        }

        private void FillCryptoConfirmDto(Upgrade upgradeMembership, decimal amountInBase, Confirm withdrawcryptoConfirm, string address, Guid customerId)
        {
            var customerWallet = _memberContext.CustomerWalletEntites.Where(a => a.CustomerId == customerId && a.Id == upgradeMembership.CryptoWalletId).FirstOrDefault();
            if (customerWallet == null)
                throw new DomainException("Customer wallet not found.");

            var membership = _memberContext.commissionsMasterEntities.Where(a => a.Id == upgradeMembership.MembershipId).FirstOrDefault();

            if (membership == null)
                throw new DomainException("Membership not found.");
            if (membership.Amount > customerWallet.Amount)
            {
                string message = $"Insufficient balance";
                throw new DomainException(message);
            }
            withdrawcryptoConfirm.CustomerWalletId = customerWallet.WalletId;
            withdrawcryptoConfirm.Coin = customerWallet.Currency;
            withdrawcryptoConfirm.ExchangeRate = amountInBase;
            withdrawcryptoConfirm.Amount = membership.Amount;
            withdrawcryptoConfirm.Address = address;
            withdrawcryptoConfirm.Network = customerWallet.Network;
        }

        private async Task withdrawfillgas(AdminSweepAddress collectionVault)
        {
            WithdrawalGas withdrawalGas = new WithdrawalGas();

            withdrawalGas.ValutId = collectionVault.VaultId;
            withdrawalGas.WalletAddress = collectionVault.Address;
            withdrawalGas.NetWork = collectionVault.NetWork;

            string? serviceBusClient = _configuration.GetSection("fillgasfee:ServiceBusPublisher").Value;
            string? serviceBusTopic = _configuration.GetSection("fillgasfee:ServiceBusTopic").Value;

            if (serviceBusClient != null && serviceBusTopic != null)
            {
                SBPublisher senders = new SBPublisher(_configuration, _logger, serviceBusClient, serviceBusTopic);
                await senders.SendMessage(withdrawalGas);
            }

        }

        private void WithdrawaCryptoAmountUpdate(CustomerWalletMasterEntity? customerWalletMaster, CustomerWalletEntity customerWallet, decimal amount)
        {
            if (customerWalletMaster != null)
            {
                customerWalletMaster.Available -= amount;
                _memberContext.CustomerWalletMasterEntities.Update(customerWalletMaster);
            }
            if (customerWallet != null)
            {
                customerWallet.Amount -= amount;
                _memberContext.CustomerWalletEntites.Update(customerWallet);
            }
        }

        private (AdminSweepAddress, TransactionEntity) InsertWithdrawaTransactionMethod(Upgrade transactionViewModel, CustomerWalletMasterEntity? customerWalletMaster, CustomerWalletEntity customerWallet, ProductsEntity? productsEntity, decimal? beforeCustomerWalletBalance, CustomerEntity? customer, decimal amount)
        {
            AdminSweepAddress collectionVault = new();
            string txId = GenerateTransaction("W");
            Guid withdrawTransactionId = Guid.NewGuid();
            decimal? rateInBase;
            if (string.IsNullOrEmpty(customerWallet.Currency))
            {
                throw new DomainException(MembershipLoggers.InvalidCustomerwalletCurrency);
            }
            rateInBase = _providerService.CryptoToFiatConverter(customerWallet.Currency, CommonConnection.BaseCurrency, 1);

            decimal price = 1;
            string? TxSubType = productsEntity?.CurrencyType;

            ApprovalClass? approvaladminconguration = JsonConvert.DeserializeObject<ApprovalClass>(CommonConnection.AdminApprovals);
            string? status = (approvaladminconguration?.IsCryptoWithdrawAdminApprovalRequired ?? false) ? "Submitted" : "Approved";
            string? adminstate = null;
            string? fireBlockWithdrawalData = null;
            TransactionEntity? transactionEntity = new();
            var address = _memberContext.ProductPairsEntities.Where(a => productsEntity != null && a.ProductId == productsEntity.Id).Select(a => a.ProviderAddress).FirstOrDefault();
            transactionEntity.AccNoOrCryptoAddress = address;
            if (productsEntity != null)
            {
                fireBlockWithdrawalData = TransactionApproved(productsEntity, ref collectionVault, withdrawTransactionId, status, address ?? string.Empty, amount);
            }
            if (!string.IsNullOrEmpty(fireBlockWithdrawalData))
            {
                transactionEntity.State = "Pending";
                adminstate = "Pending";
                transactionEntity.Remarks = "Waiting for Fireblocks Approval";
                _auditLogInsertion.InsertAuditLog(customer?.Id ?? Guid.Empty, "Exchange", "Withdraw", "", "", "", JsonConvert.SerializeObject(transactionViewModel), "Withdraw Completed " + fireBlockWithdrawalData, Guid.Empty, _logger, _configuration);
            }
            else
            {
                _auditLogInsertion.InsertAuditLog(customer?.Id ?? Guid.Empty, "Exchange", "Withdraw", "", "", "", JsonConvert.SerializeObject(transactionViewModel), "Withdraw Failed " + fireBlockWithdrawalData, Guid.Empty, _logger, _configuration);
                throw new DomainException("Please try after some time");
            }
            transactionEntity = TransactionInsertion(transactionViewModel, customerWalletMaster, customerWallet, productsEntity, beforeCustomerWalletBalance, customer, txId, withdrawTransactionId, rateInBase, price, TxSubType ?? string.Empty, adminstate, fireBlockWithdrawalData, transactionEntity, amount);
            return (collectionVault, transactionEntity);
        }

        private string GenerateTransaction(string txFormat)
        {
            var date = DateTime.UtcNow;
            bool i = true;
            string trxId = string.Empty;
            while (i)
            {
                trxId = GenerateTransactionId.GetTransactionId(txFormat, date);

                var transactionId = _memberContext.TransactionEntities.Where(b => b.TxRef == trxId).FirstOrDefault();
                if (transactionId != null)
                {
                    date = DateTime.UtcNow;
                    i = true;
                }
                else
                {
                    i = false;
                }
            }

            return trxId;
        }

        private string TransactionApproved(ProductsEntity productsEntity, ref AdminSweepAddress collectionVault, Guid withdrawTransactionId, string status, string address, decimal amount)
        {
            //string fireBlockWithdrawalData = string.Empty;
            ResponseModel responseModel = new();

            List<AdminSweepAddress> adminSweepAddresses = JsonConvert.DeserializeObject<List<AdminSweepAddress>>(CommonConnection.CompanyConfiguration) ?? new List<AdminSweepAddress>();
            collectionVault = adminSweepAddresses?.FirstOrDefault(a => a.AddressType == "CardCollectionVault" && a.Coin != null && productsEntity.Code != null && a.Coin.ToUpper() == productsEntity.Code.ToUpper() && a.NetWork == productsEntity.Network) ?? new AdminSweepAddress();
            if (collectionVault != null)
            {
                responseModel = _custodianService.Transfer(collectionVault.VaultId, productsEntity.CoinNetworkId, address, Convert.ToString(amount), withdrawTransactionId.ToString(), "UPGRADE MEMBERSHIP", null, productsEntity.DfnsCoinNetwork);
            }

            return responseModel.ResponseData;
        }

        private TransactionEntity TransactionInsertion(Upgrade transactionViewModel, CustomerWalletMasterEntity? customerWalletMaster, CustomerWalletEntity customerWallet, ProductsEntity? productsEntity, decimal? beforeCustomerWalletBalance, CustomerEntity? customer, string txId, Guid withdrawTransactionId, decimal? rateInBase, decimal price, string TxSubType, string adminstate, string fireBlockWithdrawalData, TransactionEntity transactionEntity, decimal amount)
        {
            transactionEntity.Id = withdrawTransactionId;
            TransactionsData transactionsData = new TransactionsData();
            transactionsData.TxId = txId;
            transactionsData.RateInBase = rateInBase;
            transactionsData.Price = price;
            transactionsData.TxSource = productsEntity?.AppName;
            transactionsData.SourceWallet = "Crypto Wallet";
            transactionsData.TxSubType = TxSubType;
            transactionsData.TxType = "Withdraw";
            transactionsData.status = transactionEntity.State;
            transactionsData.txRefId = fireBlockWithdrawalData;

            transactionEntity = FillUpgradeTransactionInsertion(transactionViewModel, customerWalletMaster, customerWallet, transactionEntity, transactionsData, beforeCustomerWalletBalance, amount);
            transactionEntity.Action = "Withdraw";
            transactionEntity.SourceWallet = "Crypto Wallet";
            transactionEntity.TxActionFrom = "Fireblocks";
            transactionEntity.AdminState = adminstate;
            transactionEntity.Status = RecordStatus.Active;
            transactionEntity.AffilateCustomerId = customer?.ReferralCustomerId;
            transactionEntity.State = "Pending";
            transactionEntity.ProductId = productsEntity?.Id;
            transactionEntity.ProductType = productsEntity?.Type;
            transactionEntity.PaymentType = (customer?.IsSubscribed == true ? "Upgrade Membership" : "Purchase Membership");
            transactionEntity.TypeId = transactionViewModel.MembershipId;
            _memberContext.TransactionEntities.Add(transactionEntity);
            return transactionEntity;
        }

        private void WithdrawCryptoValidations(CustomerWalletEntity customerWallet, decimal amount)
        {
            var customerTransaction = _memberContext.TransactionEntities.Where(a => a.CustomerId == customerWallet.CustomerId && a.CustomerWalletId == customerWallet.Id && a.Action != null && a.Action.ToLower() == "withdraw" && a.TxActionFrom != null && a.TxActionFrom.ToLower() == "fireblocks").OrderByDescending(a => a.TxDate).FirstOrDefault();
            if (customerTransaction != null)
            {
                DateTime lastTransactionDate = customerTransaction.TxDate ?? DateTime.MinValue;
                if (customerTransaction.Volume == amount && (DateTime.UtcNow - lastTransactionDate).TotalMinutes < 15)
                {
                    throw new DomainException("You already requested a withdrawal of this amount in the last 15 minutes. Please wait until the interval ends before making another request.");
                }
            }
        }

        private decimal GetCurrencyInCrypto(string coin, string currency, decimal currencyAmount)
        {
            PollySharpService _pollySharpService = new PollySharpService(_logger);
            string rate = _pollySharpService.GetMethod(CommonConnection.IntegrationURL, CommonConnection.SubUrl + "api/Ticker/Kraken.Public.GetFiatToCryptoTickerValue?price=" + currencyAmount + "&from=" + currency + "&to=" + coin + "").Result;
            return Convert.ToDecimal(rate);
        }

        private async Task SaveCommissionData(AdminMembership saveVaults, string AppName, CommissionsMasterEntity commissionsMaster, List<CommissionEntity> customerCommisions, List<CommissionEntity> comissions)
        {
            if (AppName != null && AppName.ToLower() == "exchange" && saveVaults.Comissions != null)
            {
                bool isCoinwise = CommonConnection.IsCoinwiseExchangeComissions;

                foreach (var vault in saveVaults.Comissions)
                {
                    if (vault.Data != null)
                    {
                        foreach (var vaultData in vault.Data)
                        {
                            var existingCommission = comissions.FirstOrDefault(c => c.ProductId == vaultData.ProductId && c.Action == vault.Action && c.Currency == vaultData.Currency);

                            if (existingCommission != null)
                            {
                                if (isCoinwise)
                                {
                                    // 🔹 COINWISE = TRUE -> update only this product's commission
                                    existingCommission.MinFee = vaultData.MinFee;
                                    existingCommission.MaxFee = vaultData.MaxFee;
                                    existingCommission.FlatFee = vaultData.FlatFee;
                                    existingCommission.IsMinMax = vaultData.IsMinMax;
                                    existingCommission.IsFlat = vaultData.IsFlat;
                                    existingCommission.ModifiedDate = DateTime.UtcNow;
                                    existingCommission.ModifiedBy = saveVaults.ModifiedBy;

                                    _memberContext.CommissionEntities.Update(existingCommission);
                                }
                                else
                                {
                                    // 🔹 COINWISE = FALSE -> update all commissions with same Action
                                    foreach (var customerCommision in comissions.Where(a => a.Action == vault.Action))
                                    {
                                        customerCommision.MinFee = vaultData.MinFee;
                                        customerCommision.MaxFee = vaultData.MaxFee;
                                        customerCommision.FlatFee = vaultData.FlatFee;
                                        customerCommision.IsMinMax = vaultData.IsMinMax;
                                        customerCommision.IsFlat = vaultData.IsFlat;
                                        customerCommision.ModifiedDate = DateTime.UtcNow;
                                        customerCommision.ModifiedBy = saveVaults.ModifiedBy;

                                        _memberContext.CommissionEntities.Update(customerCommision);
                                    }
                                }
                            }
                            else
                            {
                                // 🔹 No existing commission - create new as per current logic
                                foreach (var customerCommision in customerCommisions.Where(a => a.Action == vault.Action))
                                {
                                    var commission = new CommissionEntity
                                    {
                                        Id = Guid.NewGuid(),
                                        ProductId = customerCommision.ProductId,
                                        MembershipType = commissionsMaster.Name,
                                        AppName = AppName,
                                        Action = vault.Action,
                                        Currency = vaultData.Currency,
                                        MinFee = vaultData.MinFee,
                                        MaxFee = vaultData.MaxFee,
                                        IsMinMax = vaultData.IsMinMax,
                                        FlatFee = vaultData.FlatFee,
                                        IsFlat = vaultData.IsFlat,
                                        PRMinFee = vaultData.PRMinFee,
                                        PRMaxFee = vaultData.PRMaxFee,
                                        PRFlatFee = vaultData.PRFlatFee,
                                        IssuingFee = vaultData.IssuingFee,
                                        PRIssuingFee = vaultData.PRIssuingFee,
                                        CardCancellationFee = vaultData.CardCancellationFee,
                                        PRCardCancellationFee = vaultData.PRCardCancellationFee,
                                        MaintenanceFee = vaultData.MaintenanceFee,
                                        PRMaintenanceFee = vaultData.PRMaintenanceFee,
                                        CurrencyType = vaultData.CurrencyType,
                                        UserCreated = saveVaults.ModifiedBy,
                                        CreatedDate = DateTime.UtcNow,
                                        CommissionsMasterId = commissionsMaster.Id,

                                        CommonCardIssuingFee = customerCommision != null ? customerCommision.CommonCardIssuingFee : 0,
                                        PRCommonCardIssuingFee = customerCommision != null ? customerCommision.PRCommonCardIssuingFee : 0,

                                        FreightFee = customerCommision != null ? customerCommision.FreightFee : 0,
                                        NonEEAConsumptionFee = customerCommision != null ? customerCommision.NonEEAConsumptionFee : 0,
                                        PRNonEEAConsumptionFee = customerCommision != null ? customerCommision.PRNonEEAConsumptionFee : 0,

                                        RechargeMinFee = customerCommision != null ? customerCommision.RechargeMinFee : 0,
                                        PRRechargeMinFee = customerCommision != null ? customerCommision.PRRechargeMinFee : 0,
                                        RechargeMaxFee = customerCommision != null ? customerCommision.RechargeMaxFee : 0,
                                        PRRechargeMaxFee = customerCommision != null ? customerCommision.PRRechargeMaxFee : 0,

                                        ATMBalanceInquiryFee = customerCommision != null ? customerCommision.ATMBalanceInquiryFee : 0,
                                        PRATMBalanceInquiryFee = customerCommision != null ? customerCommision.PRATMBalanceInquiryFee : 0,

                                        TransactionFee = customerCommision != null ? customerCommision.TransactionFee : 0,
                                        PRTransactionFee = customerCommision != null ? customerCommision.PRTransactionFee : 0,

                                        MinLimit = customerCommision != null ? customerCommision.MinLimit : 0,
                                        PRMinLimit = customerCommision != null ? customerCommision.PRMinLimit : 0,
                                        MaxLimit = customerCommision != null ? customerCommision.MaxLimit : 0,
                                        PRMaxLimit = customerCommision != null ? customerCommision.PRMaxLimit : 0,

                                        AccountBalanceLimit = customerCommision != null ? customerCommision.AccountBalanceLimit : 0,
                                        PRAccountBalanceLimit = customerCommision != null ? customerCommision.PRAccountBalanceLimit : 0,
                                        MonthlyRechargeLimit = customerCommision != null ? customerCommision.MonthlyRechargeLimit : 0,
                                        PRMonthlyRechargeLimit = customerCommision != null ? customerCommision.PRMonthlyRechargeLimit : 0,
                                        DailyRechargeLimit = customerCommision != null ? customerCommision.DailyRechargeLimit : 0,
                                        PRDailyRechargeLimit = customerCommision != null ? customerCommision.PRDailyRechargeLimit : 0,
                                        DailyPaymentLimit = customerCommision != null ? customerCommision.DailyPaymentLimit : 0,
                                        PRDailyPaymentLimit = customerCommision != null ? customerCommision.PRDailyPaymentLimit : 0,
                                        ATMDailyWithdrawalLimit = customerCommision != null ? customerCommision.ATMDailyWithdrawalLimit : 0,
                                        PRATMDailyWithdrawalLimit = customerCommision != null ? customerCommision.PRATMDailyWithdrawalLimit : 0,

                                        SpendingLimit = customerCommision != null ? customerCommision.SpendingLimit : 0,
                                        PRSpendingLimit = customerCommision != null ? customerCommision.PRSpendingLimit : 0,

                                        RechargeMinLimit = customerCommision != null ? customerCommision.RechargeMinLimit : 0,
                                        PRRechargeMinLimit = customerCommision != null ? customerCommision.PRRechargeMinLimit : 0,
                                        RechargeMaxLimit = customerCommision != null ? customerCommision.RechargeMaxLimit : 0,
                                        PRRechargeMaxLimit = customerCommision != null ? customerCommision.PRRechargeMaxLimit : 0,
                                    };

                                    await _memberContext.CommissionEntities.AddAsync(commission);
                                }
                            }
                        }
                    }
                }
            }
            else if (saveVaults.Comissions != null)
            {
                // 🔹 your existing non-exchange logic unchanged
                foreach (var vault in saveVaults.Comissions)
                {
                    if (vault.Data != null)
                    {
                        foreach (var vaultData in vault.Data)
                        {
                            var existingCommission = comissions.FirstOrDefault(c => c.Id == vaultData.Id && c.Action == vault.Action);

                            if (existingCommission != null)
                            {
                                existingCommission.MinFee = vaultData.MinFee;
                                existingCommission.MaxFee = vaultData.MaxFee;
                                existingCommission.FlatFee = vaultData.FlatFee;
                                existingCommission.IsMinMax = vaultData.IsMinMax;
                                existingCommission.IsFlat = vaultData.IsFlat;
                                existingCommission.IssuingFee = vaultData.IssuingFee;
                                existingCommission.CardCancellationFee = vaultData.CardCancellationFee;
                                existingCommission.MaintenanceFee = vaultData.MaintenanceFee;
                                existingCommission.ModifiedDate = DateTime.UtcNow;
                                existingCommission.ModifiedBy = saveVaults.ModifiedBy;

                                _memberContext.CommissionEntities.Update(existingCommission);
                            }
                            else
                            {
                                var customerCommision = customerCommisions.FirstOrDefault(a => a.ProductId == vaultData.ProductId);
                                var commission = new CommissionEntity
                                {
                                    Id = Guid.NewGuid(),
                                    ProductId = vaultData.ProductId,
                                    MembershipType = commissionsMaster.Name,
                                    AppName = AppName,
                                    Action = vault.Action,
                                    Currency = vaultData.Currency,
                                    MinFee = vaultData.MinFee,
                                    MaxFee = vaultData.MaxFee,
                                    IsMinMax = vaultData.IsMinMax,
                                    FlatFee = vaultData.FlatFee,
                                    IsFlat = vaultData.IsFlat,
                                    PRMinFee = vaultData.PRMinFee,
                                    PRMaxFee = vaultData.PRMaxFee,
                                    PRFlatFee = vaultData.PRFlatFee,
                                    IssuingFee = vaultData.IssuingFee,
                                    PRIssuingFee = vaultData.PRIssuingFee,
                                    CardCancellationFee = vaultData.CardCancellationFee,
                                    PRCardCancellationFee = vaultData.PRCardCancellationFee,
                                    MaintenanceFee = vaultData.MaintenanceFee,
                                    PRMaintenanceFee = vaultData.PRMaintenanceFee,
                                    CurrencyType = vaultData.CurrencyType,
                                    UserCreated = saveVaults.ModifiedBy,
                                    CreatedDate = DateTime.UtcNow,
                                    CommissionsMasterId = commissionsMaster.Id,

                                    CommonCardIssuingFee = customerCommision != null ? customerCommision.CommonCardIssuingFee : 0,
                                    PRCommonCardIssuingFee = customerCommision != null ? customerCommision.PRCommonCardIssuingFee : 0,

                                    FreightFee = customerCommision != null ? customerCommision.FreightFee : 0,
                                    NonEEAConsumptionFee = customerCommision != null ? customerCommision.NonEEAConsumptionFee : 0,
                                    PRNonEEAConsumptionFee = customerCommision != null ? customerCommision.PRNonEEAConsumptionFee : 0,

                                    RechargeMinFee = customerCommision != null ? customerCommision.RechargeMinFee : 0,
                                    PRRechargeMinFee = customerCommision != null ? customerCommision.PRRechargeMinFee : 0,
                                    RechargeMaxFee = customerCommision != null ? customerCommision.RechargeMaxFee : 0,
                                    PRRechargeMaxFee = customerCommision != null ? customerCommision.PRRechargeMaxFee : 0,

                                    ATMBalanceInquiryFee = customerCommision != null ? customerCommision.ATMBalanceInquiryFee : 0,
                                    PRATMBalanceInquiryFee = customerCommision != null ? customerCommision.PRATMBalanceInquiryFee : 0,

                                    TransactionFee = customerCommision != null ? customerCommision.TransactionFee : 0,
                                    PRTransactionFee = customerCommision != null ? customerCommision.PRTransactionFee : 0,

                                    MinLimit = customerCommision != null ? customerCommision.MinLimit : 0,
                                    PRMinLimit = customerCommision != null ? customerCommision.PRMinLimit : 0,
                                    MaxLimit = customerCommision != null ? customerCommision.MaxLimit : 0,
                                    PRMaxLimit = customerCommision != null ? customerCommision.PRMaxLimit : 0,

                                    AccountBalanceLimit = customerCommision != null ? customerCommision.AccountBalanceLimit : 0,
                                    PRAccountBalanceLimit = customerCommision != null ? customerCommision.PRAccountBalanceLimit : 0,
                                    MonthlyRechargeLimit = customerCommision != null ? customerCommision.MonthlyRechargeLimit : 0,
                                    PRMonthlyRechargeLimit = customerCommision != null ? customerCommision.PRMonthlyRechargeLimit : 0,
                                    DailyRechargeLimit = customerCommision != null ? customerCommision.DailyRechargeLimit : 0,
                                    PRDailyRechargeLimit = customerCommision != null ? customerCommision.PRDailyRechargeLimit : 0,
                                    DailyPaymentLimit = customerCommision != null ? customerCommision.DailyPaymentLimit : 0,
                                    PRDailyPaymentLimit = customerCommision != null ? customerCommision.PRDailyPaymentLimit : 0,
                                    ATMDailyWithdrawalLimit = customerCommision != null ? customerCommision.ATMDailyWithdrawalLimit : 0,
                                    PRATMDailyWithdrawalLimit = customerCommision != null ? customerCommision.PRATMDailyWithdrawalLimit : 0,

                                    SpendingLimit = customerCommision != null ? customerCommision.SpendingLimit : 0,
                                    PRSpendingLimit = customerCommision != null ? customerCommision.PRSpendingLimit : 0,

                                    RechargeMinLimit = customerCommision != null ? customerCommision.RechargeMinLimit : 0,
                                    PRRechargeMinLimit = customerCommision != null ? customerCommision.PRRechargeMinLimit : 0,
                                    RechargeMaxLimit = customerCommision != null ? customerCommision.RechargeMaxLimit : 0,
                                    PRRechargeMaxLimit = customerCommision != null ? customerCommision.PRRechargeMaxLimit : 0,
                                };
                                await _memberContext.CommissionEntities.AddAsync(commission);
                            }
                        }
                    }
                }
            }

            // 🔹 Status / flags logic unchanged
            switch ((AppName ?? string.Empty).ToLower())
            {
                case "wallets":
                    commissionsMaster.IsVaultSetUp = true;
                    break;
                case "payments":
                    commissionsMaster.IsPaymentsSetUp = true;
                    break;
                case "cards":
                    commissionsMaster.IsCardsSetUp = true;
                    break;
                case "exchange":
                    commissionsMaster.IsExchangeSetUp = true;
                    break;
                case "banks":
                    commissionsMaster.IsBankSetUp = true;
                    break;
            }

            if (commissionsMaster.Status != RecordStatus.Active
                && commissionsMaster.IsVaultSetUp == true
                && commissionsMaster.IsCardsSetUp == true
                && commissionsMaster.IsPaymentsSetUp == true
                && commissionsMaster.IsExchangeSetUp == true
                && commissionsMaster.IsBankSetUp == true)
            {
                commissionsMaster.Status = RecordStatus.Active;
            }

            _memberContext.commissionsMasterEntities.Update(commissionsMaster);
            await _memberContext.SaveChangesAsync();
        }


        #endregion Private methods
    }
}