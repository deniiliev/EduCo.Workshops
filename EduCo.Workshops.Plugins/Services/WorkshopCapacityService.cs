using System;
using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Organization;
using EduCo.Workshops.Plugins.Repositories;
using EduCo.Workshops.Plugins.Utilities;

namespace EduCo.Workshops.Plugins.Services
{
    internal sealed class WorkshopCapacityService
    {
        private const int MaxRetries = 4;
        private readonly WorkshopRepository _workshops;

        public WorkshopCapacityService(WorkshopRepository workshops) => _workshops = workshops;

        public void ReserveSeatOrThrow(Guid workshopId, ITracingService tracing)
        {
            for (int attempt = 1; attempt <= MaxRetries; attempt++)
            {
                var (max, current, rowVersion) = _workshops.GetCapacitySnapshot(workshopId);

                var isUnlimited = !max.HasValue || max.Value <= 0;
                if (!isUnlimited && current >= max.Value)
                    throw new InvalidPluginExecutionException("This workshop has reached the maximum number of participants.");

                var next = current + 1;

                try
                {
                    _workshops.UpdateCurrentParticipantsIfRowVersionMatches(workshopId, next, rowVersion);
                    tracing.Trace($"Capacity reserved. Workshop={workshopId}, {current}->{next}, attempt={attempt}");
                    return;
                }
                catch (Exception ex)
                {
                    tracing.Trace($"ReserveSeat attempt {attempt} failed (likely concurrency). {ex.Message}");
                    if (attempt == MaxRetries) throw;
                }
            }
        }

        public void ReleaseSeat(Guid workshopId, ITracingService tracing)
        {
            for (int attempt = 1; attempt <= MaxRetries; attempt++)
            {
                var (_, current, rowVersion) = _workshops.GetCapacitySnapshot(workshopId);
                var next = Math.Max(0, current - 1);

                try
                {
                    _workshops.UpdateCurrentParticipantsIfRowVersionMatches(workshopId, next, rowVersion);
                    tracing.Trace($"Capacity released. Workshop={workshopId}, {current}->{next}, attempt={attempt}");
                    return;
                }
                catch (Exception ex)
                {
                    tracing.Trace($"ReleaseSeat attempt {attempt} failed (likely concurrency). {ex.Message}");
                    if (attempt == MaxRetries) throw;
                }
            }
        }

        public void ReconcileToExact(Guid workshopId, int exactCount, ITracingService tracing)
        {
            _workshops.SetCurrentParticipants(workshopId, exactCount);
            tracing.Trace($"Capacity reconciled. Workshop={workshopId}, exact={exactCount}");
        }
    }
}
