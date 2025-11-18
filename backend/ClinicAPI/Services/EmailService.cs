using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using ClinicAPI.DTOs;

namespace ClinicAPI.Services;

public class EmailService : IEmailService
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<EmailService> _logger;

    public EmailService(IConfiguration configuration, ILogger<EmailService> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }

    public async Task SendAppointmentConfirmation(AppointmentDto appointment)
    {
        var subject = "Konfirmim Rezervimi / Booking Confirmation / Conferma Prenotazione";
        var body = $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset=""utf-8"">
    <style>
        body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; }}
        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
        .header {{ background-color: #4F46E5; color: white; padding: 20px; text-align: center; }}
        .content {{ padding: 20px; background-color: #f9f9f9; }}
        .details {{ background-color: white; padding: 15px; margin: 10px 0; border-left: 4px solid #4F46E5; }}
        .footer {{ text-align: center; padding: 20px; color: #666; font-size: 12px; }}
    </style>
</head>
<body>
    <div class=""container"">
        <div class=""header"">
            <h1>Konfirmim Rezervimi</h1>
            <p>Appointment Confirmation | Conferma Prenotazione</p>
        </div>

        <div class=""content"">
            <h2>Përshëndetje / Hello / Ciao {appointment.PatientName},</h2>

            <p><strong>Shqip:</strong> Rezervimi juaj është konfirmuar me sukses!</p>
            <p><strong>English:</strong> Your appointment has been confirmed successfully!</p>
            <p><strong>Italiano:</strong> La tua prenotazione è stata confermata con successo!</p>

            <div class=""details"">
                <h3>Detajet e Rezervimit / Appointment Details / Dettagli Prenotazione</h3>
                <p><strong>Data / Date:</strong> {appointment.AppointmentDate:dd/MM/yyyy}</p>
                <p><strong>Ora / Time / Ora:</strong> {appointment.AppointmentTime:hh\\:mm}</p>
                <p><strong>Mjeku / Doctor / Dottore:</strong> {appointment.DoctorName}</p>
                <p><strong>Specialiteti / Specialty / Specialità:</strong> {appointment.DoctorSpecialization}</p>
                <p><strong>Shërbimi / Service / Servizio:</strong> {appointment.ServiceName}</p>
                <p><strong>Kohëzgjatja / Duration / Durata:</strong> {appointment.DurationMinutes} minuta/minutes/minuti</p>
            </div>

            <p><strong>Shqip:</strong> Ju lutem mbërrini 10 minuta para kohe. Në rast anulimi, ju lutemi na kontaktoni të paktën 24 orë përpara.</p>
            <p><strong>English:</strong> Please arrive 10 minutes early. In case of cancellation, please contact us at least 24 hours in advance.</p>
            <p><strong>Italiano:</strong> Si prega di arrivare 10 minuti prima. In caso di cancellazione, contattaci almeno 24 ore prima.</p>
        </div>

        <div class=""footer"">
            <p>© 2024 Klinika. Të gjitha të drejtat të rezervuara / All rights reserved / Tutti i diritti riservati</p>
        </div>
    </div>
</body>
</html>";

        await SendEmail(appointment.PatientEmail, subject, body);
    }

    public async Task SendAppointmentReminder(AppointmentDto appointment)
    {
        var subject = "Kujtesë Rezervimi / Appointment Reminder / Promemoria Appuntamento";
        var body = $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset=""utf-8"">
    <style>
        body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; }}
        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
        .header {{ background-color: #F59E0B; color: white; padding: 20px; text-align: center; }}
        .content {{ padding: 20px; background-color: #f9f9f9; }}
        .details {{ background-color: white; padding: 15px; margin: 10px 0; border-left: 4px solid #F59E0B; }}
    </style>
</head>
<body>
    <div class=""container"">
        <div class=""header"">
            <h1>Kujtesë për Rezervimin Tuaj</h1>
            <p>Appointment Reminder | Promemoria Appuntamento</p>
        </div>

        <div class=""content"">
            <p><strong>Shqip:</strong> Ky është një kujtesë për rezervimin tuaj nesër.</p>
            <p><strong>English:</strong> This is a reminder for your appointment tomorrow.</p>
            <p><strong>Italiano:</strong> Questo è un promemoria per il tuo appuntamento domani.</p>

            <div class=""details"">
                <h3>Detajet / Details / Dettagli</h3>
                <p><strong>Data / Date:</strong> {appointment.AppointmentDate:dd/MM/yyyy}</p>
                <p><strong>Ora / Time / Ora:</strong> {appointment.AppointmentTime:hh\\:mm}</p>
                <p><strong>Mjeku / Doctor / Dottore:</strong> {appointment.DoctorName}</p>
            </div>
        </div>
    </div>
</body>
</html>";

        await SendEmail(appointment.PatientEmail, subject, body);
    }

    public async Task SendAppointmentCancellation(AppointmentDto appointment, string reason)
    {
        var subject = "Anulim Rezervimi / Appointment Cancellation / Cancellazione Appuntamento";
        var body = $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset=""utf-8"">
</head>
<body>
    <h2>Rezervimi juaj është anuluar / Your appointment has been cancelled / Il tuo appuntamento è stato cancellato</h2>
    <p><strong>Arsyeja / Reason / Motivo:</strong> {reason}</p>
    <p><strong>Data / Date:</strong> {appointment.AppointmentDate:dd/MM/yyyy}</p>
    <p><strong>Ora / Time / Ora:</strong> {appointment.AppointmentTime:hh\\:mm}</p>
</body>
</html>";

        await SendEmail(appointment.PatientEmail, subject, body);
    }

    private async Task SendEmail(string toEmail, string subject, string body)
    {
        try
        {
            var emailSettings = _configuration.GetSection("EmailSettings");

            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(
                emailSettings["SenderName"],
                emailSettings["SenderEmail"]
            ));
            message.To.Add(MailboxAddress.Parse(toEmail));
            message.Subject = subject;

            var bodyBuilder = new BodyBuilder { HtmlBody = body };
            message.Body = bodyBuilder.ToMessageBody();

            using var client = new SmtpClient();
            await client.ConnectAsync(
                emailSettings["SmtpServer"],
                int.Parse(emailSettings["SmtpPort"]!),
                SecureSocketOptions.StartTls
            );

            await client.AuthenticateAsync(
                emailSettings["Username"],
                emailSettings["Password"]
            );

            await client.SendAsync(message);
            await client.DisconnectAsync(true);

            _logger.LogInformation($"Email sent successfully to {toEmail}");
        }
        catch (Exception ex)
        {
            _logger.LogError($"Failed to send email to {toEmail}: {ex.Message}");
        }
    }
}
