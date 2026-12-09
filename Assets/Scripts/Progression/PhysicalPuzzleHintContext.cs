using UnityEngine;

namespace GrandNocturne.Progression
{
    public sealed class PhysicalPuzzleHintContext : MonoBehaviour
    {
        [SerializeField] private MirrorAlignmentZone roomOneAlignment;
        [SerializeField] private MirrorAlignmentZone roomTwoAlignment;

        public bool IsRoomOneAligned => roomOneAlignment != null && roomOneAlignment.IsAligned;
        public bool IsRoomTwoAligned => roomTwoAlignment != null && roomTwoAlignment.IsAligned;
    }
}
