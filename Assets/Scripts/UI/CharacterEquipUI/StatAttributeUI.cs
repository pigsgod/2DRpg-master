using UnityEngine;
using QFramework;
using UnityEngine.UI;
using XiaoBei;
using XiaoBei.Entity.Player;

namespace XiaoBei {

    public partial class StatAttributeUI : ViewController {

        public AttributeTermsEnum attributesEnum;

        private Text Text_Name;
        private Text Text_Value;


        PlayerAttributesData playerAttributesData => GameDataManager.Instance.PlayerAttributesData;

        public void RefreshUI() {
            InitUI();
            AdditionalAttributeStruct additionalAttributeStructEntity = playerAttributesData.GetPlayerAttribute(attributesEnum);
            Text_Value.text = additionalAttributeStructEntity.value.ToString();

            if (ItemParameterTools.IsAttributesEnumIsPercent(additionalAttributeStructEntity.valueEnum)) {
                Text_Value.text += "%";
            }

        }

        private bool isInit = false;

        private void InitUI() {
            SetDrag(false);
            if (!isInit) {
                isInit = true;
                Text_Name = transform.Find("Text_Name").GetComponent<Text>();
                Text_Value = transform.Find("Text_Value").GetComponent<Text>();
            }
        }
    }

}