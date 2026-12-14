using Microsoft.AspNetCore.Mvc.Filters;

namespace StudentManagementMVC.Filters
{
    public class LogActionFilters : IActionFilter
    {
        private readonly ILogger<LogActionFilters> logger;  
        public LogActionFilters(ILogger<LogActionFilters> logger)
        {
            this.logger = logger;
        }

        public void OnActionExecuted(ActionExecutedContext context)
        {
            logger.LogWarning("AFTER ACTION FILTER REACHED");
        }

        public void OnActionExecuting(ActionExecutingContext context)
        {
            logger.LogWarning("BEFORE ACTION FILTER REACHED");
        }
    }
}
