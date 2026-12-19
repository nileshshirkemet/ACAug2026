using System.Collections.Concurrent;
using System.Net.Mail;
using System.Security.Cryptography;

namespace ServerApp.Security;

public class OtpHelper
{
    private const string suffix = "@sales.met.edu";

    private readonly static ConcurrentDictionary<string, int> passcodes = [];

    public static async Task MailPasscodeAsync(string receiver)
    {
        int digits = RandomNumberGenerator.GetInt32(100000, 1000000);
        using var transport = new SmtpClient("localhost", 2525);
        await transport.SendMailAsync(
            from: "app" + suffix,
            recipients: receiver + suffix,
            subject: "OTP",
            body: digits.ToString()
        );
        passcodes.TryAdd(receiver, digits);
    }

    public static bool VerifyPasscode(string receiver, int digits)
    {
        return passcodes.TryRemove(receiver, out int value) && value == digits;
    }
}