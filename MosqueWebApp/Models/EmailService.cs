using MosqueWebApp.Models;

namespace MosqueWebApp.Models
{
    public class EmailService
    {
        private static List<EmailHistoryViewModel> _emailHistory = new List<EmailHistoryViewModel>();
        private static int _emailIdCounter = 1;

        public async Task<bool> SendEmailAsync(string recipientEmail, string subject, string message, EmailPriority priority = EmailPriority.Normal)
        {
            try
            {
                // Simulate email sending delay
                await Task.Delay(1000);

                // Add to history
                var emailRecord = new EmailHistoryViewModel
                {
                    Id = _emailIdCounter++,
                    RecipientEmail = recipientEmail,
                    Subject = subject,
                    Status = "Sent",
                    SentDate = DateTime.Now,
                    Priority = priority
                };

                _emailHistory.Add(emailRecord);

                // Simulate 95% success rate
                return new Random().Next(1, 101) <= 95;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> SendTemplateEmailAsync(string recipientEmail, EmailTemplate template, Dictionary<string, string> parameters = null)
        {
            var templateData = GetEmailTemplate(template);
            var subject = ReplaceParameters(templateData.Subject, parameters);
            var body = ReplaceParameters(templateData.Body, parameters);

            return await SendEmailAsync(recipientEmail, subject, body);
        }

        public List<EmailHistoryViewModel> GetEmailHistory()
        {
            return _emailHistory.OrderByDescending(e => e.SentDate).ToList();
        }

        public EmailTemplateViewModel GetEmailTemplate(EmailTemplate template)
        {
            return template switch
            {
                EmailTemplate.MaterialRequest => new EmailTemplateViewModel
                {
                    TemplateName = "Material Request Confirmation",
                    Subject = "Material Request Submitted - {RequestType}",
                    Body = @"Dear User,

Your material request has been successfully submitted.

Request Details:
- Equipment Type: {RequestType}
- Quantity: {Quantity}
- Description: {Description}
- Contact Email: {ContactEmail}
- Submission Date: {SubmissionDate}

Your request will be reviewed by the mosque administration team.

Best regards,
Mosque Management System",
                    Description = "Sent when a material request is submitted"
                },

                EmailTemplate.FileUpload => new EmailTemplateViewModel
                {
                    TemplateName = "File Upload Confirmation",
                    Subject = "File Upload Successful - {FileName}",
                    Body = @"Dear User,

Your file has been successfully uploaded to the system.

Upload Details:
- File Name: {FileName}
- Category: {Category}
- Upload Date: {UploadDate}
- File Size: {FileSize}
- Uploader: {UploaderName}

The file is now available in the system.

Best regards,
Mosque Management System",
                    Description = "Sent when a file is successfully uploaded"
                },

                EmailTemplate.TwoFactorEnabled => new EmailTemplateViewModel
                {
                    TemplateName = "2FA Enabled",
                    Subject = "Two-Factor Authentication Enabled",
                    Body = @"Dear User,

Two-factor authentication has been successfully enabled on your account.

Security Details:
- Enabled Date: {EnabledDate}
- Device: {DeviceInfo}

Your account is now more secure. You will need to use your authenticator app to log in.

If you did not enable this feature, please contact support immediately.

Best regards,
Security Team",
                    Description = "Sent when 2FA is enabled"
                },

                EmailTemplate.TwoFactorDisabled => new EmailTemplateViewModel
                {
                    TemplateName = "2FA Disabled",
                    Subject = "Two-Factor Authentication Disabled",
                    Body = @"Dear User,

Two-factor authentication has been disabled on your account.

Security Details:
- Disabled Date: {DisabledDate}
- Device: {DeviceInfo}

Your account security has been reduced. We recommend re-enabling 2FA for better protection.

If you did not disable this feature, please contact support immediately.

Best regards,
Security Team",
                    Description = "Sent when 2FA is disabled"
                },

                EmailTemplate.SecurityAlert => new EmailTemplateViewModel
                {
                    TemplateName = "Security Alert",
                    Subject = "Security Alert - {AlertType}",
                    Body = @"Dear User,

A security event has been detected on your account.

Alert Details:
- Alert Type: {AlertType}
- Date/Time: {AlertDate}
- Device/IP: {DeviceInfo}
- Action Taken: {ActionTaken}

If this was not you, please contact support immediately.

Best regards,
Security Team",
                    Description = "Sent for security alerts"
                },

                EmailTemplate.General => new EmailTemplateViewModel
                {
                    TemplateName = "General Notification",
                    Subject = "Notification - {NotificationType}",
                    Body = @"Dear User,

{Message}

Best regards,
Mosque Management System",
                    Description = "General purpose notification template"
                },

                _ => new EmailTemplateViewModel
                {
                    TemplateName = "Default",
                    Subject = "Notification",
                    Body = "Default notification message.",
                    Description = "Default template"
                }
            };
        }

        private string ReplaceParameters(string text, Dictionary<string, string> parameters)
        {
            if (parameters == null) return text;

            foreach (var param in parameters)
            {
                text = text.Replace($"{{{param.Key}}}", param.Value);
            }

            return text;
        }

        public List<EmailTemplateViewModel> GetAllTemplates()
        {
            var templates = new List<EmailTemplateViewModel>();
            foreach (EmailTemplate template in Enum.GetValues<EmailTemplate>())
            {
                templates.Add(GetEmailTemplate(template));
            }
            return templates;
        }
    }
}