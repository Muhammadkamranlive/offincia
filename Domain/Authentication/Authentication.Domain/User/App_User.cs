namespace Authentication.Domain;

public class App_User
{
    // Primary Info
    public int Id             { get; set; }                               // Primary key
    public string FirstName   { get; set; }
    public string? MiddleName { get; set; }
    public string LastName    { get; set; }

    // Authentication & Access
    public string Email             { get; set; }
    public string? PhoneNumber      { get; set; }
    public string? PasswordHash     { get; set; }
    public string? DefaultPassword  { get; set; }
    public bool IsActive            { get; set; } = true;
    public bool IsEmailVerified     { get; set; } = false;
    public bool IsPhoneVerified     { get; set; } = false;

    // Role and Identity
    public int? Authroizer           { get; set; }
    public int EmployeeId            { get; set; }
    public int TenantId              { get; set; } = 1;                    // Multi-Tenant
    public string Role               { get; set; }                         // Generic Role

    // Company & Work Info
    public string? CompanyName        { get; set; }
    public string? CompanyDesignation { get; set; }
    public string? Department         { get; set; }
    public string? ReportingTo        { get; set; }                  // Manager / Supervisor
    public string? EmploymentType     { get; set; }               // e.g., FullTime, PartTime, Contract
    public decimal? HourlyRate        { get; set; }
    public string? SSN                { get; set; }
    public DateTime? StartDate        { get; set; }
    public DateTime? EndDate          { get; set; }

    // Profile & Address
    public string? ImageUrl          { get; set; }
    public string? ProfileStatus     { get; set; }                // Active, Suspended, OnLeave
    public string? Address           { get; set; }
    public string? City              { get; set; }
    public string? State             { get; set; }
    public string? Country           { get; set; }
    public string? ZipCode           { get; set; }

    // System & Security
    public bool LoginResetEnabled  { get; set; } = false;
    public bool TwoFactorEnabled   { get; set; } = false;
    public string? LastLoginIp     { get; set; }
    public DateTime? LastLoginAt   { get; set; }
    public string BrowserType      { get; set; }
    public string OSType           { get; set; }
    
    // Custom Fields
    public string? CustomFieldsJson       { get; set; }             // For dynamic, module-specific data
    // Audit
    public DateTime CreatedAt             { get; set; } 
    public DateTime? UpdatedAt            { get; set; }
    public int? CreatedBy                 { get; set; }
    public int? UpdatedBy                 { get; set; }
}
