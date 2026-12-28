namespace SPTushonka.SeasonBackport.Lamps;

internal static class CullingLightExtensions
{
    public const float NotApplied = -1f;

    extension(CullingLightObject light)
    {
        public bool TryApplyLampIntensity(float intensity)
        {
            light._intensityMultiplier = intensity;
            if (!light.enabled)
            {
                return false;
            }

            if (light._lastMultiplier == NotApplied)
            {
                light.UpdateIntensity();
            }
            else if (light._lastIntensityMultiplier != intensity)
            {
                light._lastIntensityMultiplier = intensity;
                if (light._lastMultiplier != 0f)
                {
                    light.UpdateCullingObject(light._lastMultiplier, light._lastShadowMultiplier);
                }
            }

            return true;
        }

        public void CheckVolumetricIntensity()
        {
            var volumetricLight = light._volumetricLight;
            if (volumetricLight != null && volumetricLight.isActiveAndEnabled)
            {
                volumetricLight.CheckIntensity();
            }
        }
    }
}
