using ServerApp.Endpoints.Resources;
using ServerApp.Security;

namespace ServerApp.Endpoints;

public class PartnerApi
{
    public static async Task<IResult> SendPasscode(string id)
    {
        await OtpHelper.MailPasscodeAsync(id);
        return Results.NoContent();
    }

    public static IResult SendToken(LoginEntry login)
    {
        if(OtpHelper.VerifyPasscode(login.PartnerId, login.Passcode))
        {
            string token = JwtHelper.CreateToken(login.PartnerId);
            return Results.Text(token);
        }
        return Results.Unauthorized();
    }
}