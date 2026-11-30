using UnityEngine;
using TMPro;

namespace Peakingu
{
    /// <summary>
    /// Cartel informativo en el mundo (por ejemplo "F = Dash").
    /// Edita el texto desde el Inspector y se sincroniza en Editor y en runtime.
    /// </summary>
    public class SignPost : MonoBehaviour
    {
        [TextArea(2, 4)]
        [SerializeField] private string signText = "F = Dash";
        [SerializeField] private TextMeshProUGUI label;

        public string SignText
        {
            get => signText;
            set
            {
                signText = value;
                ApplyText();
            }
        }

        private void Awake()
        {
            ApplyText();
        }

        private void OnValidate()
        {
            ApplyText();
        }

        private void ApplyText()
        {
            if (label == null) label = GetComponentInChildren<TextMeshProUGUI>(true);
            if (label != null) label.text = signText;
        }

#if UNITY_EDITOR
        public void ConfigureInEditor(TextMeshProUGUI targetLabel, string text)
        {
            label = targetLabel;
            signText = text;
            ApplyText();
            UnityEditor.EditorUtility.SetDirty(this);
        }
#endif
    }
}
