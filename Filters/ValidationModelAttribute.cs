using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace DFA_EF_COREMVC.Filters
{
    // Returns 400 with ModelState for invalid models (good for API) but our controllers still re-render views.
    public class ValidateModelAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            if (!context.ModelState.IsValid)
            {
                // For MVC views we typically want to re-render the view rather than 400,
                // but this global filter ensures APIs get consistent responses.
                // If request expects HTML, do nothing and let controller return View(model).
                var acceptsHtml = context.HttpContext.Request.Headers["Accept"].ToString().Contains("text/html");
                if (!acceptsHtml)
                {
                    context.Result = new BadRequestObjectResult(context.ModelState);
                }
            }
        }
    }
}
