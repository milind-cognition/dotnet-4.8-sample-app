using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace DescopeSampleApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SampleController : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var authorizationHeader = Request.Headers["Authorization"].ToString();
            if (!string.IsNullOrEmpty(authorizationHeader) && authorizationHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
            {
                var sessionToken = authorizationHeader.Substring("Bearer ".Length).Trim();
                if (!string.IsNullOrEmpty(sessionToken))
                {
                    // Validate the session token
                    var tokenValidator = new TokenValidator("P2dI0leWLEC45BDmfxeOCSSOWiCt");
                    try
                    {
                        var claimsPrincipal = await tokenValidator.ValidateSession(sessionToken);
                        return Ok("This is a sample API endpoint.");
                    }
                    catch (SecurityTokenValidationException ex)
                    {
                        return Unauthorized();
                    }
                }
            }

            return Unauthorized();
        }
    }
}
