using System;
using Microsoft.Xrm.Sdk;
using EduCo.Workshops.Plugins.Repositories;

namespace EduCo.Workshops.Plugins.Services
{
    internal sealed class RegistrationService
    {
        private readonly RegistrationRepository _regs;
        private readonly WorkshopCapacityService _capacity;

        public RegistrationService(RegistrationRepository regs, WorkshopCapacityService capacity)
        {
            _regs = regs;
            _capacity = capacity;
        }

        public void ValidateNoDuplicate(Guid workshopId, Guid contactId, Guid? excludeRegistrationId = null)
        {
            if (_regs.Exists(workshopId, contactId, excludeRegistrationId))
                throw new InvalidPluginExecutionException("This contact is already registered for this workshop.");
        }

        public void ReserveCapacity(Guid workshopId, ITracingService tracing)
        {
            _capacity.ReserveSeatOrThrow(workshopId, tracing);
        }

        public void ReleaseCapacity(Guid workshopId, ITracingService tracing)
        {
            _capacity.ReleaseSeat(workshopId, tracing);
        }

        public int CountParticipants(Guid workshopId) => _regs.CountByWorkshop(workshopId);

        public void Reconcile(Guid workshopId, ITracingService tracing)
        {
            var exact = _regs.CountByWorkshop(workshopId);
            _capacity.ReconcileToExact(workshopId, exact, tracing);
        }
    }
}
