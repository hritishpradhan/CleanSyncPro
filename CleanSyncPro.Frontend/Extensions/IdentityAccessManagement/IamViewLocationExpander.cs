using Microsoft.AspNetCore.Mvc.Razor;

namespace CleanSyncPro.Frontend.Extensions.IdentityAccessManagement
{
    /// <summary>
    /// Custom view location expander to find both views and partial views in IAM folder structure
    /// </summary>
    public class IamViewLocationExpander : IViewLocationExpander
    {
        public IEnumerable<string> ExpandViewLocations(ViewLocationExpanderContext context, IEnumerable<string> viewLocations)
        {
            var controllerName = context.Values["controller"];

            if (controllerName == "Admin")
            {
                var iamViewLocations = new[]
                {
                   "~/Views/{1}/{0}.cshtml",
                   "~/Views/Shared/{0}.cshtml"

                };

                return iamViewLocations.Concat(viewLocations);
            }

            return viewLocations;
        }

        public void PopulateValues(ViewLocationExpanderContext context)
        {
            context.Values["controller"] = context.ActionContext.RouteData.Values["controller"]?.ToString();
        }
    }
}
