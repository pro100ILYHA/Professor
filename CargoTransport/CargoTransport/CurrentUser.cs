namespace CargoTransport
{
    public static class CurrentUser
    {
        public static int UserID { get; set; }
        public static string Login { get; set; }
        public static string Role { get; set; }
        public static bool IsAdmin => Role == "admin";
    }
}