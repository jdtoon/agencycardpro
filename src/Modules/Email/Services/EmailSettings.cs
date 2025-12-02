namespace AgencyCardPro.Modules.Email.Services;

/// <summary>
/// Configuration for email sending via Amazon SES or SMTP.
/// </summary>
public class EmailSettings
{
    public const string SectionName = "Email";
    
    /// <summary>
    /// Email provider: "SES" or "SMTP"
    /// </summary>
    public string Provider { get; set; } = "SES";
    
    /// <summary>
    /// From email address (must be verified in SES)
    /// </summary>
    public string FromEmail { get; set; } = "";
    
    /// <summary>
    /// From display name
    /// </summary>
    public string FromName { get; set; } = "";
    
    /// <summary>
    /// AWS Region for SES (e.g., "eu-west-1", "us-east-1")
    /// </summary>
    public string AwsRegion { get; set; } = "eu-west-1";
    
    /// <summary>
    /// AWS Access Key ID. If empty, uses IAM role/instance profile.
    /// </summary>
    public string? AwsAccessKey { get; set; }
    
    /// <summary>
    /// AWS Secret Access Key. If empty, uses IAM role/instance profile.
    /// </summary>
    public string? AwsSecretKey { get; set; }
    
    /// <summary>
    /// Default subject line template for quote emails.
    /// Supports: {ReferenceNumber}, {ClientName}, {AgencyName}
    /// </summary>
    public string DefaultSubjectTemplate { get; set; } = "Your Rate Quote {ReferenceNumber}";
    
    /// <summary>
    /// Whether to attach PDF automatically to quote emails.
    /// </summary>
    public bool AttachPdf { get; set; } = true;
    
    /// <summary>
    /// Maximum attachment size in MB (SES limit is 10MB)
    /// </summary>
    public int MaxAttachmentSizeMb { get; set; } = 10;
}
