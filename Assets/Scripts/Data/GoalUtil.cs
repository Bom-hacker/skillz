using System.Globalization;
using UnityEngine;

public static class GoalUtil
{
    public static GoalData Find(string id)
    {
        if (string.IsNullOrEmpty(id) || DataManager.Instance == null || DataManager.Instance.CurrentData == null)
            return null;
        return DataManager.Instance.CurrentData.goals.Find(g => g.id == id);
    }

    public static float Progress01(GoalData goal)
    {
        if (goal.isCompleted) return 1f;
        if (goal.targetValue <= 0f) return 0f;
        return Mathf.Clamp01(goal.currentValue / goal.targetValue);
    }

    // Platzhalter-Werte: mit dem Team abstimmen!
    public static int DefaultXp(string difficulty)
    {
        switch (difficulty)
        {
            case "Easy": return 50;
            case "Hard": return 200;
            default: return 100;
        }
    }

    public static string FormatValue(float value)
    {
        return value.ToString("0.##", CultureInfo.CurrentCulture);
    }

    public static string ProgressText(GoalData goal)
    {
        string unit = string.IsNullOrEmpty(goal.unit) ? "" : " " + goal.unit;
        return FormatValue(goal.currentValue) + "/" + FormatValue(goal.targetValue) + unit;
    }

    // Akzeptiert Komma und Punkt
    public static bool TryParse(string text, out float value)
    {
        value = 0f;
        if (string.IsNullOrWhiteSpace(text)) return false;
        return float.TryParse(text.Trim().Replace(',', '.'), NumberStyles.Float,
            CultureInfo.InvariantCulture, out value);
    }

    // Setzt den Fortschritt. Beim ersten Erreichen des Ziels gibt es einmalig XP.
    public static void SetProgress(string goalId, float newValue)
    {
        GoalData goal = Find(goalId);
        if (goal == null) return;

        goal.currentValue = Mathf.Max(0f, newValue);

        if (!goal.isCompleted && goal.targetValue > 0f && goal.currentValue >= goal.targetValue)
        {
            goal.isCompleted = true;
            SkillUtil.AddXP(goal.skillId, goal.xpReward, false);
        }

        DataManager.Instance.SaveData();
    }
}