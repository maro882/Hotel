using Hotel_Managment_System.Dtos.res;
using Microsoft.AspNetCore.Mvc;

namespace Hotel_Managment_System.Utilities
{
    public class ApiResponseHelper
    {
        public static IActionResult Success(object Data, int StatusCode = 200)
        {
            return new ObjectResult(
                new ApiResponse
                {
                    Data = Data,
                    Errors = null,
                    StatusCode = StatusCode
                }
                )
            {
                StatusCode = StatusCode
            };

        }
        public static IActionResult Failure(object Errors, int StatusCode = 400)
        {
            return new ObjectResult(
                new ApiResponse
                {
                    Data = null,
                    Errors = Errors,
                    StatusCode = StatusCode
                }
                )
            {
                StatusCode = StatusCode
            };
        }
        public static ApiResponse FailureObject(object Errors, int StatusCode = 400)
        {
            return new ApiResponse
            {
                Data = null,
                Errors = Errors,
                StatusCode = StatusCode
            };
        }
        public static ApiResponse SuccessObject(object Data, int StatusCode = 200)
        {
            return new ApiResponse
            {
                Data = Data,
                Errors = null,
                StatusCode = StatusCode
            };
        }
    }
}
