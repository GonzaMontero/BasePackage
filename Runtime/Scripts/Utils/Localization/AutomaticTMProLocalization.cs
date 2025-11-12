using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

namespace Template.Utils.Localization
{
    [RequireComponent(typeof(TextMeshPro))]
    public class AutomaticTMProLocalization : MonoBehaviour
    {
        public string Key;

        private TextMeshProUGUI textField;

        private void Start()
        {
            textField = GetComponent<TextMeshProUGUI>();

            string s = Localization.ReplaceKey(Key);

            textField.text = s;

            CommandManager.Get().OnSettingsChanged.AddListener(
                () => textField.text = Localization.ReplaceKey(Key)
            );
        }

        private void OnDestroy()
        {
            CommandManager.Get().OnSettingsChanged.RemoveListener(
                () => textField.text = Localization.ReplaceKey(Key)
            );
        }
    }
}