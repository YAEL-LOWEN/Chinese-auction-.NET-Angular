using System.IdentityModel.Tokens.Jwt;

namespace Server
{
    public class CustomMiddleware
    {

        private readonly RequestDelegate _next;
        private readonly ILogger<CustomMiddleware> _logger;

        public CustomMiddleware(RequestDelegate next, ILogger<CustomMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        //public async Task InvokeAsync(HttpContext context)
        //{
        //    // Custom logic before request processing
        //    _logger.LogInformation("Request Incoming: " + context.Request.Path);

        //    // Call the next middleware
        //    await _next(context);

        //    // Custom logic after request processing
        //    _logger.LogInformation("Response Sent: " + context.Response.StatusCode);
        //}

        //public string GetUserIdFromToken(string token)
        //{
        //    // מפענח את ה-JWT
        //    var handler = new JwtSecurityTokenHandler();
        //    var jwtToken = handler.ReadJwtToken(token);

        //    // מחלץ את ה-Claim של ה-userId
        //    var userIdClaim = jwtToken.Claims.FirstOrDefault(c => c.Type == "UserId");

        //    // מחזיר את הערך
        //    return userIdClaim?.Value;
        //}

        
          //}

            public async Task InvokeAsync(HttpContext context)
            {
                var authorizationHeader = context.Request.Headers["Authorization"].FirstOrDefault();

                if (!string.IsNullOrEmpty(authorizationHeader) && authorizationHeader.StartsWith("Bearer "))
                {
                    var token = authorizationHeader.Substring("Bearer ".Length).Trim();

                    // חילוץ המידע מהטוקן
                    var userId = ExtractUserIdFromToken(token);

                    if (!string.IsNullOrEmpty(userId))
                    {
                        // הוספת ה-userId ל-HttpContext
                        context.Items["UserId"] = userId;
                    }
                }

                
            
            await _next(context);
            }

            private string ExtractUserIdFromToken(string token)
            {
               
                var handler = new JwtSecurityTokenHandler();
                if (handler.CanReadToken(token))
                {
                    var jwtToken = handler.ReadJwtToken(token);
                    var userIdClaim = jwtToken.Claims.FirstOrDefault(c => c.Type == "UserId");
                    return userIdClaim?.Value;
                }

                return null;
            }
        




    }
}
