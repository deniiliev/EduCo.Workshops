using Microsoft.Xrm.Sdk;
using System;

namespace EduCo.Workshops.Plugins.Base
{
    public abstract class PluginBase : IPlugin
    {
        public void Execute(IServiceProvider serviceProvider)
        {
            var context = (IPluginExecutionContext)serviceProvider.GetService(typeof(IPluginExecutionContext));
            var factory = (IOrganizationServiceFactory)serviceProvider.GetService(typeof(IOrganizationServiceFactory));
            var service = factory.CreateOrganizationService(context.UserId);
            var tracing = (ITracingService)serviceProvider.GetService(typeof(ITracingService));

            try
            {
                Execute(context, service, tracing, serviceProvider);
            }
            catch (Exception ex)
            {
                tracing.Trace(ex.ToString());
                throw;
            }
        }

        protected abstract void Execute(
            IPluginExecutionContext context,
            IOrganizationService service,
            ITracingService tracing,
            IServiceProvider serviceProvider);
    }
}
