using System;
using System.Text;
using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Query;
using EduCo.Workshops.Plugins.Base;

namespace EduCo.Workshops.Plugins
{
    public class NearbyWorkshopsPlugin : PluginBase
    {
        protected override void Execute(
            IPluginExecutionContext context,
            IOrganizationService service,
            ITracingService tracing,
            IServiceProvider serviceProvider)
        {
            if (context.PrimaryEntityName != "educo_workshop")
                return;

            if (context.MessageName != "Create" && context.MessageName != "Update")
                return;

            if (context.Depth > 1)
                return;

            Entity target = null;

            if (context.InputParameters.Contains("Target") &&
                context.InputParameters["Target"] is Entity)
            {
                target = (Entity)context.InputParameters["Target"];
            }

            if (target == null || !target.Contains("educo_workshopdate"))
                return;

            var workshopDate = target.GetAttributeValue<DateTime>("educo_workshopdate").Date;
            var workshopId = target.Id;

            var qe = new QueryExpression("educo_workshop")
            {
                ColumnSet = new ColumnSet("educo_name", "educo_workshopdate")
            };

            var sevenDaysBefore = workshopDate.AddDays(-7);
            var sevenDaysAfter = workshopDate.AddDays(7);

            qe.Criteria.AddCondition("educo_workshopdate", ConditionOperator.OnOrAfter, sevenDaysBefore);
            qe.Criteria.AddCondition("educo_workshopdate", ConditionOperator.OnOrBefore, sevenDaysAfter);
            qe.Criteria.AddCondition("educo_workshopid", ConditionOperator.NotEqual, workshopId);

            var results = service.RetrieveMultiple(qe);

            var sb = new StringBuilder();
            foreach (var w in results.Entities)
            {
                var name = w.GetAttributeValue<string>("educo_name");
                var date = w.GetAttributeValue<DateTime?>("educo_workshopdate")?.ToShortDateString();
                if (!string.IsNullOrEmpty(name))
                {
                    sb.AppendLine($"{name} ({date})");
                }
            }

            var updateWorkshop = new Entity("educo_workshop", workshopId);
            updateWorkshop["educo_nearbyworkshops"] = sb.ToString();
            service.Update(updateWorkshop);
        }
    }
}
