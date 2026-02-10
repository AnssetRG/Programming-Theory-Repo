using UnityEditor;
using UnityEngine;

namespace Assets.Scripts.System
{
    [CreateAssetMenu(fileName = "Stored Data", menuName = "Scriptable Obejcts/General/Stored Data", order = 0)]
    public class StoredData : ScriptableObject
    {
        private string userName;

        public string UserName
        {
            get
            {
                return userName;
            }

            set
            {
                userName = value;
            }
        }

    }
}