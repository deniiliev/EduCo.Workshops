using System;
using System.Linq;
using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Query;
using EduCo.Workshops.Plugins.Base;

namespace EduCo.Workshops.Plugins
{
    public class WorkshopParticipantLimitPlugin : PluginBase
    {
        protected override void Execute(
            IPluginExecutionContext context,
            IOrganizationService service,
            ITracingService tracing,
            IServiceProvider provider)
        {
            var message = context.MessageName;
            var entityName = context.PrimaryEntityName;

            if (entityName != "educo_workshopregistration")
                return;

            if (message == "Create")
            {
                HandleCreate(context, service, tracing);
            }
            else if (message == "Delete")
            {
                HandleDelete(context, service, tracing);
            }
        }

        private void HandleCreate(IPluginExecutionContext context,
            IOrganizationService service, ITracingService tracing)
        {
            if (!(context.InputParameters["Target"] is Entity target))
                return;

            if (!target.Contains("educo_workshopid"))
                return;

            var workshopRef = target.GetAttributeValue<EntityReference>("educo_workshopid");
            var contactRef = target.GetAttributeValue<EntityReference>("educo_contactid");

            if (contactRef != null)
            {
                var dupQuery = new QueryExpression("educo_workshopregistration")
                {
                    ColumnSet = new ColumnSet(false)
                };
                dupQuery.Criteria.AddCondition("educo_workshopid", ConditionOperator.Equal, workshopRef.Id);
                dupQuery.Criteria.AddCondition("educo_contactid", ConditionOperator.Equal, contactRef.Id);

                var duplicates = service.RetrieveMultiple(dupQuery);

                if (duplicates.Entities.Count > 0)
                {
                    throw new InvalidPluginExecutionException(
                        "This contact is already registered for this workshop.");
                }
            }

            var workshop = service.Retrieve(
                "educo_workshop",
                workshopRef.Id,
                new ColumnSet("educo_maxparticipants"));

            var maxParticipants = workshop.GetAttributeValue<int?>("educo_maxparticipants");

            bool unlimited = (!maxParticipants.HasValue || maxParticipants.Value <= 0);

            var countQuery = new QueryExpression("educo_workshopregistration")
            {
                ColumnSet = new ColumnSet(false)
            };
            countQuery.Criteria.AddCondition("educo_workshopid", ConditionOperator.Equal, workshopRef.Id);
            var registrations = service.RetrieveMultiple(countQuery);
            int currentCount = registrations.Entities.Count;

            if (!unlimited && currentCount >= maxParticipants.Value)
            {
                throw new InvalidPluginExecutionException(
                    $"Maximum of {maxParticipants.Value} participants reached for this workshop.");
            }

            var update = new Entity("educo_workshop", workshopRef.Id);
            update["educo_currentparticipants"] = currentCount + 1;
            service.Update(update);
        }

        private void HandleDelete(IPluginExecutionContext context,
            IOrganizationService service, ITracingService tracing)
        {
            if (!(context.InputParameters["Target"] is EntityReference targetRef))
                return;

            if (!context.PreEntityImages.Contains("PreImage"))
                return;

            var preImage = context.PreEntityImages["PreImage"];

            if (!preImage.Contains("educo_workshopid"))
                return;

            var workshopRef = preImage.GetAttributeValue<EntityReference>("educo_workshopid");

            var countQuery = new QueryExpression("educo_workshopregistration")
            {
                ColumnSet = new ColumnSet(false)
            };
            countQuery.Criteria.AddCondition("educo_workshopid", ConditionOperator.Equal, workshopRef.Id);
            var registrations = service.RetrieveMultiple(countQuery);

            var update = new Entity("educo_workshop", workshopRef.Id);
            update["educo_currentparticipants"] = registrations.Entities.Count;
            service.Update(update);
        }
    }
}
