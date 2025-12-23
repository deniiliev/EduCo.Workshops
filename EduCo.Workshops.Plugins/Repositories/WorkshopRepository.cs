using System;
using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Messages;
using Microsoft.Xrm.Sdk.Query;
using EduCo.Workshops.Plugins.Utilities;

namespace EduCo.Workshops.Plugins.Repositories
{
    internal sealed class WorkshopRepository
    {
        private readonly IOrganizationService _service;

        public WorkshopRepository(IOrganizationService service) => _service = service;

        public (int? max, int current, string rowVersion) GetCapacitySnapshot(Guid workshopId)
        {
            var e = _service.Retrieve(
                Schema.Workshop.LogicalName,
                workshopId,
                new ColumnSet(Schema.Workshop.MaxParticipants, Schema.Workshop.CurrentParticipants)
            );

            var max = e.GetAttributeValue<int?>(Schema.Workshop.MaxParticipants);
            var current = e.GetAttributeValue<int?>(Schema.Workshop.CurrentParticipants) ?? 0;

            return (max, current, e.RowVersion);
        }

        /// <summary>
        /// </summary>
        public void UpdateCurrentParticipantsIfRowVersionMatches(Guid workshopId, int newValue, string rowVersion)
        {
            var target = new Entity(Schema.Workshop.LogicalName, workshopId)
            {
                RowVersion = rowVersion
            };
            target[Schema.Workshop.CurrentParticipants] = newValue;

            var req = new UpdateRequest
            {
                Target = target,
                ConcurrencyBehavior = ConcurrencyBehavior.IfRowVersionMatches
            };

            _service.Execute(req);
        }

        public void SetCurrentParticipants(Guid workshopId, int value)
        {
            var target = new Entity(Schema.Workshop.LogicalName, workshopId);
            target[Schema.Workshop.CurrentParticipants] = value;
            _service.Update(target);
        }
    }
}
