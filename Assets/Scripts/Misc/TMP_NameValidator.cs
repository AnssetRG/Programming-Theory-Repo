using System;
using UnityEngine;

namespace TMPro
{
    [Serializable]
    [CreateAssetMenu(fileName = "InputValidator - Name.asset", menuName = "TextMeshPro/Input Validators/Name", order = 100)]
    public class TMP_NameValidator : TMP_InputValidator
    {
        public override char Validate(ref string text, ref int pos, char ch)
        {
            Debug.Log(char.IsLetterOrDigit(ch));

            if (char.IsLetterOrDigit(ch))
            {
                text += ch;

                pos++;

                return ch;
            }

            return '\0'; // Reject the character
        }
    }
}
