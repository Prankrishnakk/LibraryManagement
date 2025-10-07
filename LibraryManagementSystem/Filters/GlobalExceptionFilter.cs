using LibraryManagementSystem.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http.Filters;

namespace LibraryManagementSystem.Filters
{
    public class GlobalExceptionFilter : ExceptionFilterAttribute
    {
        public override void OnException(HttpActionExecutedContext context)
        {
            var response = new ApiResponse<string>(
                $"An unexpected error occurred: {context.Exception.Message}", false);

            context.Response = context.Request.CreateResponse(HttpStatusCode.InternalServerError, response);
        }
    }
}