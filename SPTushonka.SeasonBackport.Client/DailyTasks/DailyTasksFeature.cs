namespace SPTushonka.SeasonBackport.DailyTasks;

public static class DailyTasksFeature
{
    public static void Enable()
    {
        new DailyTaskCreatePatch().Enable();
        new ExpiredTaskStatusPatch().Enable();
    }
}
