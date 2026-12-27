namespace PomodoroTray.Tests;

public sealed class PomodoroSettingsTests : IDisposable
{
    private readonly TempFolder _temp = new();
    public void Dispose() => _temp.Dispose();

    private static PomodoroSettings AllChanged() => new()
    {
        WorkMinutes = 1, ShortBreakMinutes = 2, LongBreakMinutes = 3, SessionsBeforeLongBreak = 5, AutoStartNext = false, PlaySound = false,
        ShowNotification = true, ShortBreakStartSound = "a", LongBreakStartSound = "b", WorkStartSound = "c",
    };

    [Fact]
    public void Saved_settings_come_back()
    {
        var file = _temp.File(@"new\settings.json");
        AllChanged().Save(file);
        Assert.Equivalent(AllChanged(), PomodoroSettings.Load(file), strict: true);
    }

    [Fact]
    public void A_clone_has_every_setting() => Assert.Equivalent(AllChanged(), AllChanged().Clone(), strict: true);

    [Fact]
    public void A_missing_or_damaged_file_gives_the_defaults()
    {
        var file = _temp.File("settings.json");
        Assert.Equal(25, PomodoroSettings.Load(file).WorkMinutes);
        File.WriteAllText(file, "{ not json");
        Assert.Equal(25, PomodoroSettings.Load(file).WorkMinutes);
    }

    [Fact]
    public void Settings_from_an_older_version_keep_notifications_off()
    {
        File.WriteAllText(_temp.File("old.json"), """{ "WorkMinutes": 30 }""");
        var loaded = PomodoroSettings.Load(_temp.File("old.json"));
        Assert.Equal((30, false, true), (loaded.WorkMinutes, loaded.ShowNotification, loaded.AutoStartNext));
    }

    [Fact]
    public void A_sound_that_cannot_be_played_is_reported()
    {
        Assert.False(TransitionSound.TryPlayFile(null));
        Assert.False(TransitionSound.TryPlayFile(_temp.File("gone.wav")));
        File.WriteAllText(_temp.File("bad.wav"), "not a sound");
        Assert.False(TransitionSound.TryPlayFile(_temp.File("bad.wav")));
    }
}
