using System;
using System.Web;
using System.Web.Caching;

/// <summary>
/// Chong do mat khau: sai 5 lan / 10 phut cho cung (IP + ten dang nhap) -> tam khoa 5 phut;
/// 1 IP sai qua 30 lan / 10 phut -> tam khoa ca IP. Dem trong bo nho may chu (Cache).
/// LUU Y: App_Code bien dich bang C# 5.
/// </summary>
public static class LoginThrottle
{
    private const int MaxPerUser = 5, MaxPerIp = 30;
    private static readonly TimeSpan Window = TimeSpan.FromMinutes(10), LockFor = TimeSpan.FromMinutes(5);

    /// <summary>Tra ve thong bao neu dang bi tam khoa, null neu duoc thu.</summary>
    public static string Check(string ip, string username)
    {
        if (HttpRuntime.Cache[LockKey(ip, username)] != null || HttpRuntime.Cache[LockKey(ip, null)] != null)
            return "Bạn đăng nhập sai quá nhiều lần. Vui lòng thử lại sau 5 phút hoặc dùng “Quên mật khẩu”.";
        return null;
    }

    public static void Failed(string ip, string username)
    {
        if (Bump(CountKey(ip, username)) >= MaxPerUser) Lock(LockKey(ip, username));
        if (Bump(CountKey(ip, null)) >= MaxPerIp) Lock(LockKey(ip, null));
    }

    public static void Succeeded(string ip, string username)
    {
        HttpRuntime.Cache.Remove(CountKey(ip, username));
    }

    private static int Bump(string key)
    {
        lock (typeof(LoginThrottle))
        {
            var counter = HttpRuntime.Cache[key] as int[];
            if (counter == null)
            {
                counter = new int[1];
                HttpRuntime.Cache.Insert(key, counter, null, DateTime.UtcNow.Add(Window), Cache.NoSlidingExpiration);
            }
            return ++counter[0];
        }
    }

    private static void Lock(string key)
    {
        HttpRuntime.Cache.Insert(key, true, null, DateTime.UtcNow.Add(LockFor), Cache.NoSlidingExpiration);
    }

    private static string CountKey(string ip, string user) { return "dn-sai:" + ip + ":" + (user ?? "*").Trim().ToLowerInvariant(); }
    private static string LockKey(string ip, string user) { return "dn-khoa:" + ip + ":" + (user ?? "*").Trim().ToLowerInvariant(); }
}
