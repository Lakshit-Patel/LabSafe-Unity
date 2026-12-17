using UnityEngine;

namespace LabSafe
{
    public sealed class Hazard : MonoBehaviour
    {
        public string station;
        [TextArea] public string issue;
        [TextArea] public string correction;
        [TextArea] public string choiceA;
        [TextArea] public string choiceB;
        public bool correctIsA = true;
        public GameObject resolvedVisual;
        public bool Resolved { get; private set; }
        public bool Correct { get; private set; }

        public bool Review(bool selectedA)
        {
            if (Resolved) return false;
            Resolved = true;
            Correct = selectedA == correctIsA;
            if (resolvedVisual != null) resolvedVisual.SetActive(true);
            return true;
        }
    }
}
