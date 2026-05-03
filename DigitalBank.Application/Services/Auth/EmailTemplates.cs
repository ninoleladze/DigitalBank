namespace DigitalBank.Application.Services.Auth
{
    public static class EmailTemplates
    {
        private static string Wrap(string firstName, string heading, string subheading, string bodyContent)
        {
            return $"""
                <!DOCTYPE html>
                <html lang="en">
                <head>
                  <meta charset="UTF-8">
                  <meta name="viewport" content="width=device-width,initial-scale=1">
                  <title>{heading}</title>
                </head>
                <body style="margin:0;padding:0;background-color:#04040a;font-family:Arial,Helvetica,sans-serif;-webkit-font-smoothing:antialiased;">
                  <table width="100%" cellpadding="0" cellspacing="0" border="0" style="background-color:#04040a;">
                    <tr>
                      <td align="center" style="padding:48px 16px;">

                        <table width="560" cellpadding="0" cellspacing="0" border="0" style="max-width:560px;width:100%;">

                          <!-- HEADER -->
                          <tr>
                            <td style="background:linear-gradient(135deg,#1a1040 0%,#2d1b69 50%,#1a1040 100%);border-radius:20px 20px 0 0;padding:36px 44px;text-align:center;border:1px solid rgba(99,102,241,0.25);border-bottom:none;">
                              <table cellpadding="0" cellspacing="0" border="0" style="margin:0 auto 24px;">
                                <tr>
                                  <td style="background:linear-gradient(135deg,#6366f1,#4f46e5);border-radius:14px;width:44px;height:44px;text-align:center;vertical-align:middle;">
                                    <span style="font-size:22px;line-height:44px;display:block;">💳</span>
                                  </td>
                                  <td style="padding-left:13px;vertical-align:middle;">
                                    <span style="color:#ffffff;font-size:21px;font-weight:700;letter-spacing:-0.5px;">DigitalBank</span>
                                  </td>
                                </tr>
                              </table>
                              <div style="width:48px;height:1px;background:linear-gradient(90deg,transparent,rgba(99,102,241,0.6),transparent);margin:0 auto;"></div>
                            </td>
                          </tr>

                          <!-- BODY -->
                          <tr>
                            <td style="background-color:#080812;border-left:1px solid rgba(99,102,241,0.18);border-right:1px solid rgba(99,102,241,0.18);padding:44px;">
                              <p style="color:#94a3b8;font-size:14px;margin:0 0 6px 0;">Hi {firstName},</p>
                              <h1 style="color:#f1f5f9;font-size:24px;font-weight:700;margin:0 0 10px 0;letter-spacing:-0.4px;line-height:1.25;">{heading}</h1>
                              <p style="color:#64748b;font-size:14px;line-height:1.7;margin:0 0 36px 0;">{subheading}</p>

                              {bodyContent}

                              <table width="100%" cellpadding="0" cellspacing="0" border="0" style="margin-top:36px;border-top:1px solid #0f1629;padding-top:0;">
                                <tr><td style="padding-top:28px;">
                                  <p style="color:#334155;font-size:12px;line-height:1.7;margin:0;">
                                    If you didn't request this, you can safely ignore this email.<br>
                                    For security questions, contact our support team.
                                  </p>
                                </td></tr>
                              </table>
                            </td>
                          </tr>

                          <!-- FOOTER -->
                          <tr>
                            <td style="background-color:#060610;border:1px solid rgba(99,102,241,0.12);border-radius:0 0 20px 20px;padding:24px 44px;text-align:center;">
                              <table cellpadding="0" cellspacing="0" border="0" style="margin:0 auto 10px;">
                                <tr>
                                  <td style="padding:0 12px;">
                                    <span style="color:#4b5563;font-size:11px;">🔒 256-bit SSL</span>
                                  </td>
                                  <td style="color:#1f2937;font-size:11px;">·</td>
                                  <td style="padding:0 12px;">
                                    <span style="color:#4b5563;font-size:11px;">🏦 FDIC Insured</span>
                                  </td>
                                  <td style="color:#1f2937;font-size:11px;">·</td>
                                  <td style="padding:0 12px;">
                                    <span style="color:#4b5563;font-size:11px;">🛡️ 2FA Protected</span>
                                  </td>
                                </tr>
                              </table>
                              <p style="color:#374151;font-size:11px;margin:0;">© {DateTime.UtcNow.Year} DigitalBank. All rights reserved.</p>
                            </td>
                          </tr>

                        </table>

                      </td>
                    </tr>
                  </table>
                </body>
                </html>
                """;
        }

        public static string VerificationEmail(string firstName, string code)
        {
            var body = $"""
                <table width="100%" cellpadding="0" cellspacing="0" border="0">
                  <tr>
                    <td align="center">

                      <p style="color:#94a3b8;font-size:13px;margin:0 0 20px 0;text-align:center;text-transform:uppercase;letter-spacing:0.08em;font-weight:600;">Your verification code</p>

                      <table cellpadding="0" cellspacing="0" border="0" style="margin:0 auto;">
                        <tr>
                          <td style="background:linear-gradient(145deg,#1e1b4b,#312e81);border-radius:18px;padding:28px 44px;text-align:center;border:1px solid rgba(99,102,241,0.4);box-shadow:0 0 40px rgba(99,102,241,0.2);">
                            <div style="height:1px;background:linear-gradient(90deg,transparent,rgba(255,255,255,0.25),transparent);margin-bottom:20px;"></div>
                            <span style="color:#e0e7ff;font-size:46px;font-weight:700;letter-spacing:16px;font-family:'Courier New',Courier,monospace;display:block;">{code}</span>
                            <div style="height:1px;background:linear-gradient(90deg,transparent,rgba(99,102,241,0.4),transparent);margin-top:20px;"></div>
                          </td>
                        </tr>
                      </table>

                      <table cellpadding="0" cellspacing="0" border="0" style="margin:20px auto 0;">
                        <tr>
                          <td style="background-color:#0f172a;border-radius:99px;padding:8px 20px;border:1px solid #1e293b;">
                            <span style="color:#64748b;font-size:12px;">⏱&nbsp; This code does not expire</span>
                          </td>
                        </tr>
                      </table>

                    </td>
                  </tr>
                </table>
                """;

            return Wrap(firstName,
                "Verify your email address",
                "Enter the code below in the DigitalBank app to activate your account and start banking.",
                body);
        }

        public static string PasswordResetEmail(string firstName, string code)
        {
            var body = $"""
                <table width="100%" cellpadding="0" cellspacing="0" border="0">
                  <tr>
                    <td align="center">

                      <p style="color:#94a3b8;font-size:13px;margin:0 0 20px 0;text-align:center;text-transform:uppercase;letter-spacing:0.08em;font-weight:600;">Your password reset code</p>

                      <table cellpadding="0" cellspacing="0" border="0" style="margin:0 auto;">
                        <tr>
                          <td style="background:linear-gradient(145deg,#450a0a,#7f1d1d);border-radius:18px;padding:28px 44px;text-align:center;border:1px solid rgba(239,68,68,0.35);box-shadow:0 0 40px rgba(239,68,68,0.12);">
                            <div style="height:1px;background:linear-gradient(90deg,transparent,rgba(255,255,255,0.2),transparent);margin-bottom:20px;"></div>
                            <span style="color:#fecaca;font-size:46px;font-weight:700;letter-spacing:16px;font-family:'Courier New',Courier,monospace;display:block;">{code}</span>
                            <div style="height:1px;background:linear-gradient(90deg,transparent,rgba(239,68,68,0.3),transparent);margin-top:20px;"></div>
                          </td>
                        </tr>
                      </table>

                      <table cellpadding="0" cellspacing="0" border="0" style="margin:20px auto 0;">
                        <tr>
                          <td style="background-color:#1c0505;border-radius:99px;padding:8px 20px;border:1px solid #3b0808;">
                            <span style="color:#991b1b;font-size:12px;">⚠️&nbsp; Expires in <strong style="color:#b91c1c;">15 minutes</strong></span>
                          </td>
                        </tr>
                      </table>

                    </td>
                  </tr>
                </table>
                """;

            return Wrap(firstName,
                "Reset your password",
                "We received a request to reset the password for your DigitalBank account. Use the code below.",
                body);
        }
    }
}
