using E_Commerce.Application.Common;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ApiBaseController : ControllerBase
    {
        public static ActionResult<T> ToActionResult<T>(Result<T> result)
        {
            if(result.IsSuccess)
                return new OkObjectResult(result.data);

            // to declare error cleanly
            return ToProblem(result.Errors);

        }

        public static ActionResult ToActionResult(Result result)
        {
            if (result.IsSuccess)
                return new OkResult();

            // to declare error cleanly
            return ToProblem(result.Errors);

        }

        protected static ObjectResult ToProblem(IReadOnlyList<Error> errors)
        {
            var firstError = errors[0];


            var statusCode = firstError.ErrorType switch
            {
                ErrorType.Validation => StatusCodes.Status400BadRequest,
                ErrorType.NotFound => StatusCodes.Status404NotFound,
                ErrorType.Conflict => StatusCodes.Status409Conflict,
                ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
                ErrorType.Forbidden => StatusCodes.Status403Forbidden,
                _ => StatusCodes.Status500InternalServerError
            };

            var problem = new ProblemDetails
            {
                Status = statusCode,
                Title = firstError.code,
                Detail = firstError.Description,
                Extensions =
                { ["errors"] = errors }
            };                              // we made that to let status code unified
            return new ObjectResult(problem) { StatusCode = statusCode };
        }
    }
}
