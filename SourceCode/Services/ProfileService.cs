using System.IO;
using System.Text.Json;

namespace AutoPartsApp.Services;

public class UserProfile
{
    public string Username { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string AvatarPath { get; set; } = string.Empty;
    public DateTime LoginTime { get; set; } = DateTime.Now;
    public double TotalWorkedMinutes { get; set; } = 0;
}

public class ProfileService
{
    private static readonly string FilePath =
        Path.Combine(AppContext.BaseDirectory, "profiles.json");

    private List<UserProfile> _profiles = [];

    public ProfileService()
    {
        Load();
    }

    private void Load()
    {
        if (!File.Exists(FilePath)) return;
        try
        {
            var json = File.ReadAllText(FilePath);
            _profiles = JsonSerializer.Deserialize<List<UserProfile>>(json) ?? [];
        }
        catch { _profiles = []; }
    }

    private void Save()
    {
        var json = JsonSerializer.Serialize(_profiles, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(FilePath, json);
    }

    public UserProfile GetOrCreate(string username)
    {
        var profile = _profiles.FirstOrDefault(p =>
            p.Username.Equals(username, StringComparison.OrdinalIgnoreCase));
        if (profile == null)
        {
            profile = new UserProfile { Username = username };
            _profiles.Add(profile);
            Save();
        }
        return profile;
    }

    public void Update(UserProfile profile)
    {
        var existing = _profiles.FirstOrDefault(p =>
            p.Username.Equals(profile.Username, StringComparison.OrdinalIgnoreCase));
        if (existing != null)
            _profiles.Remove(existing);
        _profiles.Add(profile);
        Save();
    }

    public void RecordLogin(string username)
    {
        var profile = GetOrCreate(username);
        profile.LoginTime = DateTime.Now;
        Update(profile);
    }

    public void AddWorkedTime(string username, double minutes)
    {
        var profile = GetOrCreate(username);
        profile.TotalWorkedMinutes += minutes;
        Update(profile);
    }
}
