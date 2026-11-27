// DiscountLimitPlugin: enforces the maximum discount a user may grant on an opportunity line,
// whichever channel the change comes from (form, API, import, Power Automate or a Copilot Studio agent).
//
// Registration:
//   Message: Create, Update    Table: opportunityproduct    Stage: PreOperation (20)    Mode: Synchronous
//   Filtering attributes (Update): manualdiscountamount, priceperunit, quantity
//   Pre-image "PreImage" (Update): priceperunit, quantity, manualdiscountamount, opportunityid
//   Unsecure config (JSON): {"defaultMaxPercent": 10, "managerRoleName": "CTSO Sales Manager", "managerMaxPercent": 25}
//
// Author: Engineer Verduga
using System;
using System.Linq;
using System.Runtime.Serialization.Json;
using System.Text;
using System.IO;
using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Query;

namespace Contoso.Sales.Plugins
{
    [System.Runtime.Serialization.DataContract]
    public sealed class DiscountLimitConfig
    {
        [System.Runtime.Serialization.DataMember] public decimal defaultMaxPercent { get; set; } = 10m;
        [System.Runtime.Serialization.DataMember] public string managerRoleName { get; set; } = "CTSO Sales Manager";
        [System.Runtime.Serialization.DataMember] public decimal managerMaxPercent { get; set; } = 25m;
    }

    public sealed class DiscountLimitPlugin : IPlugin
    {
        private readonly DiscountLimitConfig _config;

        public DiscountLimitPlugin(string unsecureConfig, string secureConfig)
        {
            _config = string.IsNullOrWhiteSpace(unsecureConfig)
                ? new DiscountLimitConfig()
                : Deserialize(unsecureConfig);
        }

        public void Execute(IServiceProvider serviceProvider)
        {
            var context = (IPluginExecutionContext)serviceProvider.GetService(typeof(IPluginExecutionContext));
            var tracing = (ITracingService)serviceProvider.GetService(typeof(ITracingService));
            var factory = (IOrganizationServiceFactory)serviceProvider.GetService(typeof(IOrganizationServiceFactory));

            if (context.Stage != 20 || !(context.InputParameters["Target"] is Entity target)) return;
            if (context.Depth > 2) return; // guard against recursion triggered by other plug-ins

            // Merge the target with the pre-image so the calculation sees the full row on Update.
            var preImage = context.PreEntityImages.Contains("PreImage") ? context.PreEntityImages["PreImage"] : null;
            decimal price = GetMoney(target, preImage, "priceperunit");
            decimal quantity = GetDecimal(target, preImage, "quantity");
            decimal discount = GetMoney(target, preImage, "manualdiscountamount");

            decimal gross = price * quantity;
            if (gross <= 0m || discount <= 0m)
            {
                tracing.Trace("No discount or zero gross amount: nothing to validate.");
                return;
            }

            decimal discountPercent = Math.Round(discount / gross * 100m, 2);
            // Use the SYSTEM context only to read the initiating user's roles.
            var service = factory.CreateOrganizationService(null);
            decimal allowed = UserHasRole(service, context.InitiatingUserId, _config.managerRoleName)
                ? _config.managerMaxPercent
                : _config.defaultMaxPercent;

            tracing.Trace($"Discount {discountPercent}% vs allowed {allowed}% for user {context.InitiatingUserId}.");

            if (discountPercent > allowed)
            {
                // InvalidPluginExecutionException rolls back the transaction and surfaces the message
                // to the app, the API caller, the flow or the agent.
                throw new InvalidPluginExecutionException(
                    OperationStatus.Failed,
                    $"Discount of {discountPercent}% exceeds your approval limit of {allowed}%. " +
                    "Submit the deal for discount approval instead.");
            }
        }

        private static bool UserHasRole(IOrganizationService service, Guid userId, string roleName)
        {
            var query = new QueryExpression("role")
            {
                ColumnSet = new ColumnSet("roleid"),
                Criteria = { Conditions = { new ConditionExpression("name", ConditionOperator.Equal, roleName) } },
                TopCount = 1
            };
            var link = query.AddLink("systemuserroles", "roleid", "roleid");
            link.LinkCriteria.AddCondition("systemuserid", ConditionOperator.Equal, userId);

            // Roles can also be granted through teams; check team membership as well.
            if (service.RetrieveMultiple(query).Entities.Any()) return true;

            var teamQuery = new QueryExpression("role")
            {
                ColumnSet = new ColumnSet("roleid"),
                Criteria = { Conditions = { new ConditionExpression("name", ConditionOperator.Equal, roleName) } },
                TopCount = 1
            };
            var teamRoles = teamQuery.AddLink("teamroles", "roleid", "roleid");
            var membership = teamRoles.AddLink("teammembership", "teamid", "teamid");
            membership.LinkCriteria.AddCondition("systemuserid", ConditionOperator.Equal, userId);
            return service.RetrieveMultiple(teamQuery).Entities.Any();
        }

        private static decimal GetMoney(Entity target, Entity pre, string attribute)
        {
            var value = target.Contains(attribute) ? target[attribute] : pre?.Contains(attribute) == true ? pre[attribute] : null;
            return (value as Money)?.Value ?? 0m;
        }

        private static decimal GetDecimal(Entity target, Entity pre, string attribute)
        {
            var value = target.Contains(attribute) ? target[attribute] : pre?.Contains(attribute) == true ? pre[attribute] : null;
            return value is decimal d ? d : 0m;
        }

        private static DiscountLimitConfig Deserialize(string json)
        {
            using (var ms = new MemoryStream(Encoding.UTF8.GetBytes(json)))
            {
                return (DiscountLimitConfig)new DataContractJsonSerializer(typeof(DiscountLimitConfig)).ReadObject(ms);
            }
        }
    }
}
