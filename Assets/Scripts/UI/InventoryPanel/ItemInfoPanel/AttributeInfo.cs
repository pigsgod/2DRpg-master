using System;
using QFramework;
using UnityEngine;

namespace XiaoBei {

    public partial class AttributeInfo : ViewController {
        private void OnEnable() {
            SetDrag(false);
        }

        public void SetData(string title, string value) {
            Text_PropertyName.text = title;
            Text_PropertyValue.text = "+" + value;
        }

        public void SetColor(Color titleColor, Color valueColor) {
            Text_PropertyName.color = titleColor;
            Text_PropertyValue.color = valueColor;
        }

        public void SetData(AdditionalAttributeStruct additional, string title, string value) {

            // if (ItemParameterTools.IsAttributesEnumIsPercent(additional.attributesEnum)) {
            if (additional.isPercentage) {
                Text_PropertyName.text = title;
                Text_PropertyValue.text = "+" + value + "%";
            } else {
                Text_PropertyName.text = title;
                Text_PropertyValue.text = "+" + value;
            }
        }
    }

}