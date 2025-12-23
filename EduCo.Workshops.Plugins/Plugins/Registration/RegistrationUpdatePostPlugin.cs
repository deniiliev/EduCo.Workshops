using System;
using Microsoft.Xrm.Sdk;
using EduCo.Workshops.Plugins.PluginBase;
using EduCo.Workshops.Plugins.Repositories;
using EduCo.Workshops.Plugins.Services;
using EduCo.Workshops.Plugins.Utilities;

namespace EduCo.Workshops.Plugins.Base
{
    public sealed class RegistrationUpdatePostPlugin : PluginBase
    {
        protected override void Execute(IPluginExecutionContext context, IOrganizationService service, ITracingService tracing, IServiceProvider serviceProvider)
        {
            if (!string.Equals(context.MessageName, "Update", StringComparison.OrdinalIgnoreCase)) return;

            if (!context.PreEntityImages.TryGetValue(Schema.PreImageName, out var preImage) || preImage == null)
                return;

            var oldWorkshop = preImage.GetAttributeValue<EntityReference>(Schema.Registration.WorkshopLookup);

            if (!(context.InputParameters.TryGetValue("Target", out var targetObj) && targetObj is Entity target)) return;
            if (!string.Equals(target.LogicalName, Schema.Registration.LogicalName, StringComparison.OrdinalIgnoreCase)) return;

            var current = service.Retrieve(Schema.Registration.LogicalName, target.Id, new Microsoft.Xrm.Sdk.Query.ColumnSet(Schema.Registration.WorkshopLookup));
            var newWorkshop = current.GetAttributeValue<EntityReference>(Schema.Registration.WorkshopLookup);

            var regs = new RegistrationRepository(service);
            var workshops = new WorkshopRepository(service);
            var capacity = new WorkshopCapacityService(workshops);
            var regService = new RegistrationService(regs, capacity);

            if (oldWorkshop != null)
                regService.Reconcile(oldWorkshop.Id, tracing);

            if (newWorkshop != null && (oldWorkshop == null || newWorkshop.Id != oldWorkshop.Id))
                regService.Reconcile(newWorkshop.Id, tracing);
        }
    }
}