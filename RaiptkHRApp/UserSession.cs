namespace RaiptkHRApp
{
    public class UserSession
    {
        public int UserId { get; set; }
        public int EmployeeId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;

        public bool IsSuperAdmin => Role == "SuperAdmin";
        public bool IsAdmin => Role == "Admin" || IsSuperAdmin;
    }
}