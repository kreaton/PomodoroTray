namespace PomodoroTray.Tests;

public class PomodoroCycleTests
{
    private static List<PomodoroPhases> Run(int sessionsBeforeLongBreak, int steps)
    {
        var settings = new PomodoroSettings { SessionsBeforeLongBreak = sessionsBeforeLongBreak };
        var (phase, completed) = (PomodoroPhases.Work, 0);
        var phases = new List<PomodoroPhases>();
        for (int i = 0; i < steps; i++)
            phases.Add(phase = PomodoroCycle.Next(phase, ref completed, settings));
        return phases;
    }

    [Fact]
    public void The_long_break_comes_after_the_chosen_number_of_sessions()
    {
        const PomodoroPhases W = PomodoroPhases.Work, S = PomodoroPhases.ShortBreak, L = PomodoroPhases.LongBreak;
        Assert.Equal([S, W, L, W, S, W, L], Run(2, 7));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(0)]      // from a settings file edited by hand
    public void Every_break_can_be_long(int sessions) =>
        Assert.Equal(PomodoroPhases.LongBreak, Run(sessions, 1)[0]);

    [Fact]
    public void Skipping_before_the_start_begins_work_without_counting_a_session()
    {
        int completed = 0;
        Assert.Equal(PomodoroPhases.Work, PomodoroCycle.Next(PomodoroPhases.Inactive, ref completed, new()));
        Assert.Equal(0, completed);
    }

    [Fact]
    public void Each_phase_has_its_own_length()
    {
        var settings = new PomodoroSettings { WorkMinutes = 50, ShortBreakMinutes = 7, LongBreakMinutes = 20 };
        Assert.Equal([50, 7, 20, 50], new[] { PomodoroPhases.Work, PomodoroPhases.ShortBreak, PomodoroPhases.LongBreak, PomodoroPhases.Inactive }
            .Select(p => PomodoroCycle.Minutes(p, settings)));
    }

    [Theory]
    [InlineData(180 * 60, "180")]      // the longest work interval
    [InlineData(99 * 60 + 1, "100")]
    [InlineData(99 * 60, "99")]
    [InlineData(1500, "25")]
    [InlineData(1441, "25")]
    [InlineData(61, "2")]
    [InlineData(60, "1")]
    [InlineData(59, "59")]
    [InlineData(0, "0")]
    public void The_icon_shows_minutes_and_then_seconds(int seconds, string label) =>
        Assert.Equal(label, TrayApplicationContext.IconLabel(seconds));

    [Theory]
    [InlineData(5)]
    [InlineData(25 * 60)]
    [InlineData(100 * 60)]
    [InlineData(144 * 60)]
    [InlineData(180 * 60)]
    public void The_digits_stay_inside_the_circle(int seconds)
    {
        using var icon = TrayApplicationContext.DrawIcon(seconds, PomodoroPhases.Work);
        using var bitmap = icon.ToBitmap();
        var digits = Enumerable.Range(0, 32 * 32).Select(i => (X: i % 32, Y: i / 32)).Where(p => bitmap.GetPixel(p.X, p.Y).B > 150).ToList();
        Assert.NotEmpty(digits);
        Assert.All(digits, p => Assert.True(double.Hypot(p.X - 15.5, p.Y - 15.5) < 15, $"digit at {p}"));
    }
}
