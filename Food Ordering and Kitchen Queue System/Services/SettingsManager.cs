using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Food_Ordering_and_Kitchen_Queue_System.DBContext;
using Food_Ordering_and_Kitchen_Queue_System.Helpers;
using Food_Ordering_and_Kitchen_Queue_System.Interfaces;
using Food_Ordering_and_Kitchen_Queue_System.Models;

namespace Food_Ordering_and_Kitchen_Queue_System.Services
{
    public class SettingsManager : ISettingsManager
    {
        private readonly IDatabase database;
        private readonly IActivityLogger logger;

        public SettingsManager(IDatabase database, IActivityLogger logger)
        {
            this.database = database;
            this.logger = logger;
        }

        public SystemSettings GetSettings()
        {
            Dictionary<string, string> values = database
                .Query("SELECT SettingKey, SettingValue FROM Settings",
                    row => new KeyValuePair<string, string>(row.Get<string>("SettingKey"), row.Get<string>("SettingValue")))
                .ToDictionary(pair => pair.Key, pair => pair.Value);

            return new SystemSettings
            {
                TaxRate = ToDecimal(values["TaxRate"]),
                ServiceChargeRate = ToDecimal(values["ServiceChargeRate"]),
                SeniorPwdDiscountRate = ToDecimal(values["SeniorPwdDiscountRate"]),
                MaxPromoDiscountRate = ToDecimal(values["MaxPromoDiscountRate"]),
                PricesIncludeTax = bool.Parse(values["PricesIncludeTax"]),
                LateThresholdMinutes = int.Parse(values["LateThresholdMinutes"]),
                EditAllowedUntil = (OrderStatus)Enum.Parse(typeof(OrderStatus), values["EditAllowedUntil"]),
                MaxQuantityPerItem = int.Parse(values["MaxQuantityPerItem"]),
                ConfirmBeforeCancel = bool.Parse(values["ConfirmBeforeCancel"]),
                RequireManagerApproval = bool.Parse(values["RequireManagerApproval"]),
                StoreName = values["StoreName"],
                StoreAddress = values["StoreAddress"],
                ReceiptFooter = values["ReceiptFooter"]
            };
        }

        public void SaveSettings(User user, SystemSettings settings, ICollection<int> enabledPaymentMethodIds)
        {
            user.Demand(Permission.ManageSettings);
            InputValidator.RequirePercentage(settings.TaxRate, "The tax rate");
            InputValidator.RequirePercentage(settings.ServiceChargeRate, "The service charge");
            InputValidator.RequirePercentage(settings.SeniorPwdDiscountRate, "The senior citizen / PWD discount");
            InputValidator.RequirePercentage(settings.MaxPromoDiscountRate, "The maximum manual discount");
            InputValidator.RequirePositive(settings.LateThresholdMinutes, "The late order target");
            InputValidator.RequirePositive(settings.MaxQuantityPerItem, "The maximum quantity per item");
            if (enabledPaymentMethodIds.Count == 0)
            {
                throw new BusinessRuleException("Please keep at least one payment method checked.");
            }

            var values = new Dictionary<string, string>
            {
                { "TaxRate", ToText(settings.TaxRate) },
                { "ServiceChargeRate", ToText(settings.ServiceChargeRate) },
                { "SeniorPwdDiscountRate", ToText(settings.SeniorPwdDiscountRate) },
                { "MaxPromoDiscountRate", ToText(settings.MaxPromoDiscountRate) },
                { "PricesIncludeTax", settings.PricesIncludeTax.ToString() },
                { "LateThresholdMinutes", settings.LateThresholdMinutes.ToString() },
                { "EditAllowedUntil", settings.EditAllowedUntil.ToString() },
                { "MaxQuantityPerItem", settings.MaxQuantityPerItem.ToString() },
                { "ConfirmBeforeCancel", settings.ConfirmBeforeCancel.ToString() },
                { "RequireManagerApproval", settings.RequireManagerApproval.ToString() },
                { "StoreName", InputValidator.RequireText(settings.StoreName, "The store name", 60) },
                { "StoreAddress", InputValidator.LimitText(settings.StoreAddress, "The address", 150) },
                { "ReceiptFooter", InputValidator.LimitText(settings.ReceiptFooter, "The receipt footer", 200) }
            };

            database.InTransaction(session =>
            {
                foreach (KeyValuePair<string, string> pair in values)
                {
                    session.Execute("UPDATE Settings SET SettingValue = @Value WHERE SettingKey = @Key",
                        new { pair.Value, pair.Key });
                }
                foreach (PaymentMethod method in GetPaymentMethods(false))
                {
                    session.Execute("UPDATE PaymentMethods SET IsEnabled = @IsEnabled WHERE PaymentMethodId = @Id",
                        new { IsEnabled = enabledPaymentMethodIds.Contains(method.PaymentMethodId), Id = method.PaymentMethodId });
                }
                logger.Log(session, user, ActivityType.Settings, "Changed the service settings");
            });
        }

        public List<PaymentMethod> GetPaymentMethods(bool enabledOnly)
        {
            return database.Query(
                @"SELECT PaymentMethodId, Name, IsCash, IsEnabled FROM PaymentMethods
                  WHERE IsEnabled = 1 OR @EnabledOnly = 0
                  ORDER BY PaymentMethodId",
                row =>
                {
                    PaymentMethod method = PaymentMethod.Create(row.Get<bool>("IsCash"));
                    method.PaymentMethodId = row.Get<int>("PaymentMethodId");
                    method.Name = row.Get<string>("Name");
                    method.IsEnabled = row.Get<bool>("IsEnabled");
                    return method;
                },
                new { EnabledOnly = enabledOnly });
        }

        public void AddPaymentMethod(User user, string name)
        {
            user.Demand(Permission.ManageSettings);
            string methodName = InputValidator.RequireText(name, "The payment method", 50);
            if (GetPaymentMethods(false).Any(m => m.Name.Equals(methodName, StringComparison.CurrentCultureIgnoreCase)))
            {
                throw new BusinessRuleException("That payment method already exists.");
            }

            database.InTransaction(session =>
            {
                session.Execute("INSERT INTO PaymentMethods (Name, IsCash) VALUES (@Name, 0)", new { Name = methodName });
                logger.Log(session, user, ActivityType.Settings, "Added payment method " + methodName);
            });
        }

        private static decimal ToDecimal(string value)
        {
            return decimal.Parse(value, CultureInfo.InvariantCulture);
        }

        private static string ToText(decimal value)
        {
            return value.ToString(CultureInfo.InvariantCulture);
        }
    }
}
