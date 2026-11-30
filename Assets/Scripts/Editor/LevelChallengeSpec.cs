namespace Peakingu.EditorTools
{
    public enum ChallengeType
    {
        HuecoHorizontal,
        EscalonVertical,
        SeccionGanchoHorizontal,
        SeccionGanchoVertical,
        DobleHidrodash
    }

    public struct ChallengeSpec
    {
        public string name;
        public ChallengeType type;
        public float xStart;
        public float xEnd;
        public float yStart;
        public float yEnd;
        public float size;
        public string requiredMechanic;
        public float theoreticalMaxReach;
    }
}
