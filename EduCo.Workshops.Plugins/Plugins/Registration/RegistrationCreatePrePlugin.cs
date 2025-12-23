using System;
using Microsoft.Xrm.Sdk;
using EduCo.Workshops.Plugins.PluginBase;
using EduCo.Workshops.Plugins.Repositories;
using EduCo.Workshops.Plugins.Services;
using EduCo.Workshops.Plugins.Utilities;

namespace EduCo.Workshops.Plugins.Base
{
    public sealed class RegistrationCreatePrePlugin : PluginBase
    {
        protected override void Execute(IPluginExecutionContext context, IOrganizationService service, ITracingService tracing, IServiceProvider serviceProvider)
        {
            if (!string.Equals(context.MessageName, "Create", StringComparison.OrdinalIgnoreCase)) return;

            if (!(context.InputParameters.TryGetValue("Target", out var targetObj) && targetObj is Entity target)) return;
            if (!string.Equals(target.LogicalName, Schema.Registration.LogicalName, StringComparison.OrdinalIgnoreCase)) return;

            var workshopRef = target.GetAttributeValue<EntityReference>(Schema.Registration.WorkshopLookup);
            var contactRef = target.GetAttributeValue<EntityReference>(Schema.Registration.ContactLookup);

            if (workshopRef == null || contactRef == null)
                throw new InvalidPluginExecutionException("Workshop and Contact are required.");

            var regs = new RegistrationRepository(service);
            var workshops = new WorkshopRepository(service);
            var capacity = new WorkshopCapacityService(workshops);
            var regService = new RegistrationService(regs, capacity);

            regService.ValidateNoDuplicate(workshopRef.Id, contactRef.Id);

            regService.ReserveCapacity(workshopRef.Id, tracing);
        }
    }
}
