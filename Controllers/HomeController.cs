using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Password_Security_Analyzer.Models;
using System.Security.Cryptography;
using System.Text;

public class HomeController : Controller
{
    private readonly AppDbContext _db;

    public HomeController(AppDbContext db)
    {
        _db = db;
    }

    // =========================
    // BREACH CACHE (LOAD ONCE)
    // =========================
    private static readonly Lazy<HashSet<string>> BreachedPasswords = new(() =>
    {
        var path = Path.Combine(
            Directory.GetCurrentDirectory(),
            "Properties",
            "wordlists",
            "rockyou.txt"
        );

         return System.IO.File.ReadLines(path)
            .Select(Hash)
            .ToHashSet();
    });
    public IActionResult Welcome()
    {
        return View();
    }

    // =========================
    // INDEX
    // =========================
    public IActionResult Index()
    {
        return View();
    }

    // =========================
    // CHECK PASSWORD
    // =========================
    [HttpPost]
    public async Task<IActionResult> Check(string password)
    {
        if (string.IsNullOrWhiteSpace(password))
            return View("Index");

        var result = AnalyzePassword(password);

        _db.Passes.Add(result.dbModel);
        await _db.SaveChangesAsync();

        ViewBag.Strength = result.strength;
        ViewBag.Breached = result.breached;

        return View("Index");
    }

    // =========================
    // GENERATE PASSWORD
    // =========================
    [HttpPost]
    public IActionResult GeneratePassword()
    {
        var result = Generate(14);

        var analysis = AnalyzePassword(result.password);

        ViewBag.GeneratedPassword = result.password;
        ViewBag.GeneratedStrength = analysis.strength;
        ViewBag.GeneratedBreached = analysis.breached;

        return View("Index");
    }

    // =========================
    // CORE ANALYSIS
    // =========================
    private (string strength, bool breached, Pass dbModel) AnalyzePassword(string password)
    {
        var hash = Hash(password);
        var strength = CheckStrength(password);
        var breached = IsBreached(password);

        return (strength, breached, new Pass
        {
            PasswordHash = hash,
            Strength = strength,
            IsBreached = breached
        });
    }

    // =========================
    // BREACH CHECK
    // =========================
    private static bool IsBreached(string password)
    {
        return BreachedPasswords.Value.Contains(Hash(password));
    }

    // =========================
    // PASSWORD STRENGTH
    // =========================
    private static string CheckStrength(string password)
    {
        int score = 0;

        if (password.Length >= 8) score++;
        if (password.Any(char.IsUpper)) score++;
        if (password.Any(char.IsLower)) score++;
        if (password.Any(char.IsDigit)) score++;
        if (password.Any(ch => !char.IsLetterOrDigit(ch))) score++;

        return score switch
        {
            <= 2 => "Weak ❌",
            3 => "Medium ⚠️",
            _ => "Strong ✅"
        };
    }

    // =========================
    // PASSWORD GENERATOR
    // =========================
    private static readonly Random _random = new();

    private static (string password, string strength) Generate(int length)
    {
        const string chars =
            "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789!@#$%^&*()-_=+";

        var password = new string(Enumerable.Range(0, length)
            .Select(_ => chars[_random.Next(chars.Length)])
            .ToArray());

        var strength = CheckStrength(password);

        return (password, strength);
    }

    // =========================
    // HASH FUNCTION
    // =========================
    private static string Hash(string input)
    {
        using var sha256 = SHA256.Create();

        var bytes = sha256.ComputeHash(
            Encoding.UTF8.GetBytes(input)
        );

        return Convert.ToHexString(bytes).ToLower();
    }
    public async Task<IActionResult> Records()
    {
        var data = await _db.Passes
            .OrderByDescending(x => x.Id)
            .ToListAsync();

        return View(data);
    }
    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var record = await _db.Passes.FindAsync(id);

        if (record != null)
        {
            _db.Passes.Remove(record);
            await _db.SaveChangesAsync();
        }

        return RedirectToAction("Records");
    }

}