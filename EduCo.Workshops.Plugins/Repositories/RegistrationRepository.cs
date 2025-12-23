using System;
using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Query;
using EduCo.Workshops.Plugins.Utilities;

namespace EduCo.Workshops.Plugins.Repositories
{
    internal sealed class RegistrationRepository
    {
        private readonly IOrganizationService _service;

        public RegistrationRepository(IOrganizationService service) => _service = service;

        public bool Exists(Guid workshopId, Guid contactId, Guid? excludeRegistrationId = null)
        {
            var qe = new QueryExpression(Schema.Registration.LogicalName)
            {
                ColumnSet = new ColumnSet(false),
                TopCount = 1
            };

            qe.Criteria.AddCondition(Schema.Registration.WorkshopLookup, ConditionOperator.Equal, workshopId);
            qe.Criteria.AddCondition(Schema.Registration.ContactLookup, ConditionOperator.Equal, contactId);

            if (excludeRegistrationId.HasValue)
                qe.Criteria.AddCondition(Schema.Registration.Id, ConditionOperator.NotEqual, excludeRegistrationId.Value);

            var result = _service.RetrieveMultiple(qe);
            return result.Entities.Count > 0;
        }

        public int CountByWorkshop(Guid workshopId)
        {
            var qe = new QueryExpression(Schema.Registration.LogicalName)
            {
                ColumnSet = new ColumnSet(false)
            };
            qe.Criteria.AddCondition(Schema.Registration.WorkshopLookup, ConditionOperator.Equal, workshopId);

            // For case study volumes, this is fine. In large volumes you’d use FetchXML aggregate count.
            return _service.RetrieveMultiple(qe).Entities.Count;
        }
    }
}
