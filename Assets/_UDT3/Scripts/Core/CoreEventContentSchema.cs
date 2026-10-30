namespace UDT3.Core
{
    // Content Asset metadata. These versions do not change the RunState save format.
    public static class CoreEventContentSchema
    {
        public const int LegacyVersion = 1;
        public const int CurrentVersion = 2;

        public static bool IsSupported(int version)
        {
            return version == LegacyVersion || version == CurrentVersion;
        }
    }
}
