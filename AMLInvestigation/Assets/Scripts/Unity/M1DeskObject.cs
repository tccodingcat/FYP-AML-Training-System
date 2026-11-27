using UnityEngine;

namespace AmlTrainer.Unity
{
    public enum DeskObjectKind { Computer, Folder, Notebook }

    public sealed class M1DeskObject : MonoBehaviour
    {
        public DeskObjectKind Kind;
        public string DisplayName;
        public Renderer Accent;
        public Material RestMaterial, HoverMaterial;

        public void Highlight(bool enabled)
        {
            if (Accent != null) Accent.sharedMaterial = enabled ? HoverMaterial : RestMaterial;
        }
    }
}
