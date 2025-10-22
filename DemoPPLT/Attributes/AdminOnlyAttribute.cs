using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

public class AdminOnlyAttribute : ActionFilterAttribute
{
    public override void OnActionExecuting(ActionExecutingContext context)
    {
        var role = context.HttpContext.Session.GetString("UserRole");

        if (role != "Admin")
        {
            context.Result = new ContentResult()
            {
                Content = " Bạn không có quyền thực hiện hành động này!"
            };
        }

        base.OnActionExecuting(context);
    }
}
