using System;

namespace PomodoroTray
{
    /// <summary>The order of the phases, and how long each one lasts.</summary>
    internal static class PomodoroCycle
    {
        /// <summary>The phase after <paramref name="phase"/>. Counts a work session that ends.</summary>
        public static PomodoroPhases Next(PomodoroPhases phase, ref int completedWorkSessions, PomodoroSettings settings)
        {
            if (phase != PomodoroPhases.Work)
            {
                return PomodoroPhases.Work;
            }

            completedWorkSessions++;
            return completedWorkSessions % Math.Max(1, settings.SessionsBeforeLongBreak) == 0
                ? PomodoroPhases.LongBreak
                : PomodoroPhases.ShortBreak;
        }

        public static int Minutes(PomodoroPhases phase, PomodoroSettings settings) => phase switch
        {
            PomodoroPhases.ShortBreak => settings.ShortBreakMinutes,
            PomodoroPhases.LongBreak => settings.LongBreakMinutes,
            _ => settings.WorkMinutes
        };
    }
}