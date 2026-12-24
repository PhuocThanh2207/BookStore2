namespace BookStore.Domain.Entities
{
    /// <summary>Ma dinh danh 7 menu trong khu vuc quan tri (/admin).</summary>
    public static class AdminMenuCodes
    {
        public const string Home = "home";
        public const string Categories = "categories";
        public const string Books = "books";
        public const string Orders = "orders";
        public const string Accounts = "accounts";
        public const string Chat = "chat";
        public const string Dashboard = "dashboard";
        public const string Reviews = "reviews";
        public const string Audit = "audit";

        public static string Normalize(string code) => (code ?? "").Trim().ToLowerInvariant();
    }

    /// <summary>Mot muc menu quan tri (bang AdminMenus).</summary>
    public class AdminMenu
    {
        public string Code { get; private set; }
        public string Title { get; private set; }
        public string Url { get; private set; }
        public string Icon { get; private set; }
        public string Description { get; private set; }
        public int SortOrder { get; private set; }

        public AdminMenu(string code, string title, string url, string icon, string description, int sortOrder)
        {
            Code = AdminMenuCodes.Normalize(code);
            Title = title ?? "";
            Url = url ?? "";
            Icon = icon ?? "";
            Description = description ?? "";
            SortOrder = sortOrder;
        }
    }
}
