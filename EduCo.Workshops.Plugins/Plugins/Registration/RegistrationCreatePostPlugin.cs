using System;
using Microsoft.Xrm.Sdk;
using EduCo.Workshops.Plugins.PluginBase;
using EduCo.Workshops.Plugins.Repositories;
using EduCo.Workshops.Plugins.Services;
using EduCo.Workshops.Plugins.Utilities;

namespace EduCo.Workshops.Plugins.Base
{
    public sealed class RegistrationCreatePostPlugin : PluginBase
    {
        protected override void Execute(IPluginExecutionContext context, IOrganizationService service, ITracingService tracing, IServiceProvider serviceProvider)
        {
            if (!string.Equals(context.MessageName, "Create", StringComparison.OrdinalIgnoreCase)) return;

            if (!(context.InputParameters.TryGetValue("Target", out var targetObj) && targetObj is Entity target)) return;
            if (!string.Equals(target.LogicalName, Schema.Registration.LogicalName, StringComparison.OrdinalIgnoreCase)) return;

            var workshopRef = target.GetAttributeValue<EntityReference>(Schema.Registration.WorkshopLookup);
            if (workshopRef == null) return;

            var regs = new RegistrationRepository(service);
            var workshops = new WorkshopRepository(service);
            var capacity = new WorkshopCapacityService(workshops);
            var regService = new RegistrationService(regs, capacity);

            regService.Reconcile(workshopRef.Id, tracing);
        }
    }
}
