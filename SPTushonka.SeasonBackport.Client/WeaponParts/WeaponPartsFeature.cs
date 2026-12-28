namespace SPTushonka.SeasonBackport.WeaponParts;

public static class WeaponPartsFeature
{
    public static void Enable()
    {
        new StreamingAnimatorDonorPatch().Enable();
        new StreamingAnimatorClearPatch().Enable();
    }
}
