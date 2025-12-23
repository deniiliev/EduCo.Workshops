using System;
using Microsoft.Xrm.Sdk;
using EduCo.Workshops.Plugins.PluginBase;
using EduCo.Workshops.Plugins.Repositories;
using EduCo.Workshops.Plugins.Services;
using EduCo.Workshops.Plugins.Utilities;

namespace EduCo.Workshops.Plugins.Base
{
    public sealed class RegistrationUpdatePrePlugin : PluginBase
    {
        protected override void Execute(IPluginExecutionContext context, IOrganizationService service, ITracingService tracing, IServiceProvider serviceProvider)
        {
            if (!string.Equals(context.MessageName, "Update", StringComparison.OrdinalIgnoreCase)) return;

            if (!(context.InputParameters.TryGetValue("Target", out var targetObj) && targetObj is Entity target)) return;
            if (!string.Equals(target.LogicalName, Schema.Registration.LogicalName, StringComparison.OrdinalIgnoreCase)) return;

            if (!context.PreEntityImages.TryGetValue(Schema.PreImageName, out var preImage) || preImage == null)
                throw new InvalidPluginExecutionException("PreImage is required for update validation.");

            var oldWorkshop = preImage.GetAttributeValue<EntityReference>(Schema.Registration.WorkshopLookup);
            var oldContact = preImage.GetAttributeValue<EntityReference>(Schema.Registration.ContactLookup);

            var newWorkshop = target.Contains(Schema.Registration.WorkshopLookup)
                ? target.GetAttributeValue<EntityReference>(Schema.Registration.WorkshopLookup)
                : oldWorkshop;

            var newContact = target.Contains(Schema.Registration.ContactLookup)
                ? target.GetAttributeValue<EntityReference>(Schema.Registration.ContactLookup)
                : oldContact;

            if (newWorkshop == null || newContact == null)
                throw new InvalidPluginExecutionException("Workshop and Contact are required.");

            var regs = new RegistrationRepository(service);
            var workshops = new WorkshopRepository(service);
            var capacity = new WorkshopCapacityService(workshops);
            var regService = new RegistrationService(regs, capacity);

            var registrationId = target.Id;
            regService.ValidateNoDuplicate(newWorkshop.Id, newContact.Id, excludeRegistrationId: registrationId);

            var workshopChanged = oldWorkshop != null && newWorkshop.Id != oldWorkshop.Id;

            if (workshopChanged)
            {
                regService.ReserveCapacity(newWorkshop.Id, tracing);
                regService.ReleaseCapacity(oldWorkshop.Id, tracing);
            }
        }
    }
}
