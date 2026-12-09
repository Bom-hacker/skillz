using System;
using System.Globalization;
using UnityEngine;

public static class RoutineUtil
{
    public static readonly string[] WeekdayNames =
        { "Sonntag", "Montag", "Dienstag", "Mittwoch", "Donnerstag", "Freitag", "Samstag" };

    public static RoutineData Find(string id)
    {
        if (string.IsNullOrEmpty(id) || DataManager.Instance == null || DataManager.Instance.CurrentData == null)
            return null;
        return DataManager.Instance.CurrentData.routines.Find(r => r.id == id);
    }

    // ---------- Zeitplan ----------

    public static string DayKey(DateTime day)
    {
        return day.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
    }

    public static bool IsDue(RoutineData routine, DateTime today)
    {
        switch (routine.repeat)
        {
            case "Weekly":
                return (int)today.DayOfWeek == routine.weekday;
            case "Monthly":
                int lastDay = DateTime.DaysInMonth(today.Year, today.Month);
                return today.Day == Mathf.Clamp(routine.dayOfMonth, 1, lastDay);
            default:
                return true; // Daily
        }
    }

    // Aktiv und heute dran: nur dann können Aufgaben bearbeitet werden
    public static bool IsAvailable(RoutineData routine)
    {
        return routine.isActive && IsDue(routine, DateTime.Today);
    }

    public static string ScheduleText(RoutineData routine)
    {
        switch (routine.repeat)
        {
            case "Weekly": return "Jeden " + WeekdayNames[Mathf.Clamp(routine.weekday, 0, 6)];
            case "Monthly": return "Am " + routine.dayOfMonth + ". jedes Monats";
            default: return "Jeden Tag";
        }
    }

    // Setzt fällige Routinen zurück, sobald ein neuer Durchlauf beginnt.
    public static bool RefreshPeriods()
    {
        if (DataManager.Instance == null || DataManager.Instance.CurrentData == null) return false;

        DateTime today = DateTime.Today;
        string key = DayKey(today);
        bool changed = false;

        foreach (RoutineData routine in DataManager.Instance.CurrentData.routines)
        {
            if (!IsDue(routine, today) || routine.periodKey == key) continue;

            routine.periodKey = key;
            routine.rewardGiven = false;
            foreach (RoutineTaskData task in routine.tasks)
            {
                task.progress = 0f;
                task.timerStartUtc = "";
            }
            changed = true;
        }

        if (changed) DataManager.Instance.SaveData();
        return changed;
    }

    // ---------- Fortschritt ----------

    public static bool IsRunning(RoutineTaskData task)
    {
        return !string.IsNullOrEmpty(task.timerStartUtc);
    }

    // Fortschritt inklusive laufendem Timer (Timer: in Minuten)
    public static float EffectiveProgress(RoutineTaskData task)
    {
        float progress = task.progress;

        if (task.type == "Timer" && IsRunning(task) &&
            DateTime.TryParse(task.timerStartUtc, CultureInfo.InvariantCulture,
                DateTimeStyles.RoundtripKind, out DateTime start))
        {
            progress += Mathf.Max(0f, (float)(DateTime.UtcNow - start).TotalMinutes);
        }

        return progress;
    }

    public static bool IsTaskDone(RoutineTaskData task)
    {
        float target = task.type == "Check" ? 1f : task.target;
        return target > 0f && EffectiveProgress(task) >= target;
    }

    public static int DoneCount(RoutineData routine)
    {
        int count = 0;
        foreach (RoutineTaskData task in routine.tasks)
            if (IsTaskDone(task)) count++;
        return count;
    }

    public static bool IsRoutineDone(RoutineData routine)
    {
        return routine.tasks.Count > 0 && DoneCount(routine) == routine.tasks.Count;
    }

    // ---------- Texte ----------

    public static string TaskStatusText(RoutineTaskData task)
    {
        switch (task.type)
        {
            case "Counter":
                return Mathf.FloorToInt(task.progress) + "/" + Mathf.RoundToInt(task.target);
            case "Timer":
                return FormatProgress(Mathf.Min(EffectiveProgress(task), task.target)) + "/" + FormatTarget(task.target);
            default:
                return ""; // Check: nur das Symbol
        }
    }

    public static string FormatProgress(float minutes)
    {
        int total = Mathf.Max(0, Mathf.FloorToInt(minutes));
        return (total / 60) + ":" + (total % 60).ToString("00") + "h";
    }

    public static string FormatTarget(float minutes)
    {
        int total = Mathf.Max(0, Mathf.RoundToInt(minutes));
        return total % 60 == 0
            ? (total / 60) + "h"
            : (total / 60) + ":" + (total % 60).ToString("00") + "h";
    }

    // ---------- Aktionen ----------

    // Tippen auf den Knopf einer Aufgabe: abhaken, zählen oder Timer starten/stoppen
    public static void Press(string routineId, string taskId)
    {
        RoutineData routine = Find(routineId);
        if (routine == null || !IsAvailable(routine)) return;

        RoutineTaskData task = routine.tasks.Find(t => t.id == taskId);
        if (task == null) return;

        switch (task.type)
        {
            case "Check":
                task.progress = task.progress >= 1f ? 0f : 1f;
                break;

            case "Counter":
                // Ist der Zähler voll, nimmt ein Tipp einen wieder zurück
                task.progress = task.progress >= task.target
                    ? Mathf.Max(0f, task.target - 1f)
                    : task.progress + 1f;
                break;

            case "Timer":
                if (IsRunning(task))
                    StopTimer(task);
                else if (!IsTaskDone(task))
                    task.timerStartUtc = DateTime.UtcNow.ToString("o", CultureInfo.InvariantCulture);
                break;
        }

        AfterChange(routine);
    }

    // Beendet Timer, die ihr Ziel erreicht haben (wird jede Sekunde aufgerufen)
    public static void TickTimers()
    {
        if (DataManager.Instance == null || DataManager.Instance.CurrentData == null) return;

        foreach (RoutineData routine in DataManager.Instance.CurrentData.routines)
        {
            bool finished = false;

            foreach (RoutineTaskData task in routine.tasks)
            {
                if (task.type == "Timer" && IsRunning(task) && EffectiveProgress(task) >= task.target)
                {
                    StopTimer(task);
                    finished = true;
                }
            }

            if (finished) AfterChange(routine);
        }
    }

    private static void StopTimer(RoutineTaskData task)
    {
        task.progress = Mathf.Min(EffectiveProgress(task), task.target);
        task.timerStartUtc = "";
    }

    // Prüft, ob die Routine geschafft ist: dann einmal XP für alle Skills der Aufgaben
    private static void AfterChange(RoutineData routine)
    {
        if (!routine.rewardGiven && IsRoutineDone(routine))
        {
            routine.rewardGiven = true;
            foreach (RoutineTaskData task in routine.tasks)
                SkillUtil.AddXP(task.skillId, task.xp, false);
        }

        DataManager.Instance.SaveData();
    }
}