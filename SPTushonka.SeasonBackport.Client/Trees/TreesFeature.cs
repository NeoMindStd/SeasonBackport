namespace SPTushonka.SeasonBackport.Trees;

public static class TreesFeature
{
    public static void Enable()
    {
        new TreeMotionVectorModePatch().Enable();
        new TreeMotionVectorSetPatch().Enable();
        new TreeMotionVectorUpdatePatch().Enable();
    }
}
