using System;
using Microsoft.Xrm.Sdk;
using EduCo.Workshops.Plugins.PluginBase;
using EduCo.Workshops.Plugins.Repositories;
using EduCo.Workshops.Plugins.Services;
using EduCo.Workshops.Plugins.Utilities;

namespace EduCo.Workshops.Plugins.Base
{
    public sealed class RegistrationDeletePostPlugin : PluginBase
    {
        protected override void Execute(IPluginExecutionContext context, IOrganizationService service, ITracingService tracing, IServiceProvider serviceProvider)
        {
            if (!string.Equals(context.MessageName, "Delete", StringComparison.OrdinalIgnoreCase)) return;

            if (!context.PreEntityImages.TryGetValue(Schema.PreImageName, out var preImage) || preImage == null)
                throw new InvalidPluginExecutionException("PreImage is required for delete.");

            var workshop = preImage.GetAttributeValue<EntityReference>(Schema.Registration.WorkshopLookup);
            if (workshop == null) return;

            var regs = new RegistrationRepository(service);
            var workshops = new WorkshopRepository(service);
            var capacity = new WorkshopCapacityService(workshops);
            var regService = new RegistrationService(regs, capacity);

            regService.Reconcile(workshop.Id, tracing);
        }
    }
}
