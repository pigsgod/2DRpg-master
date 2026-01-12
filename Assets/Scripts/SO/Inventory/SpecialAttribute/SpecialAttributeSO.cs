using System;
using UnityEngine;
using UnityEngine.Serialization;

namespace XiaoBei {

    [Serializable]
    public class SpecialAttributeSO {

        public SpecialAttributeTermsEnum valueEnum;

        [TextArea(3, 5)]
        public string desc;

        public Color descColor = Color.green;
    }

}