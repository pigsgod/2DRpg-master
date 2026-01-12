using System;
using Assets.HeroEditor4D.Common.Scripts.CharacterScripts;
using UnityEngine;
using QFramework;
using UnityEngine.EventSystems;
using XiaoBei.Entity.Player;
using XiaoBei.Tools;

namespace XiaoBei {

    public partial class Slot_Character : MonoBehaviour {
        private void OnEnable() {
            // SetDrag(false);
        }

        private CharacterCreateSelectPanel characterCreateSelectPanel;

        public Character4D character4D;

        /// <summary>
        /// 当前槽位的下标
        /// </summary>
        private int slotIndex;


        /// <summary>
        /// 是否是空槽位
        /// </summary>
        public bool isEmptySlot = false;

        public void OnInit(int _slotIndex, CharacterCreateSelectPanel _characterCreateSelectPanel) {
            characterCreateSelectPanel = _characterCreateSelectPanel;
            slotIndex = _slotIndex;

            RefreshUI(slotIndex);
        }


        public void RefreshUI(int _slotIndex) {
            GameDataSaveConstant.ArchiveSlotIndex = slotIndex;
            PlayerBaseInfoData playerBaseInfoData = null;
            try {
                //读取角色存档
                playerBaseInfoData = LocalSaveManager.Load<PlayerBaseInfoData>(GameDataSaveConstant.PlayerBaseInfoData, new PlayerBaseInfoData(), GameDataSaveConstant.PlayerDataSavePath);
            }
            catch (Exception e) { }

            //如果用户名为空 则视为没有存档
            if (playerBaseInfoData.IsNull() || playerBaseInfoData.playerName.IsNull()) {
                LogTools.LogGreen($"当前槽位为空");
                isEmptySlot = true;
                return;
            } else {
                isEmptySlot = false;
            }

            character4D.FromJson(playerBaseInfoData.modelJson, true);
            character4D.RefreshModel(playerBaseInfoData);

            Go_Character_Empty.Hide();
            Go_Character_Info.Hide();

            Go_Character_Empty.gameObject.SetActive(isEmptySlot);
            Go_Character_Info.gameObject.SetActive(!isEmptySlot);


            Text_CharacterName.text = playerBaseInfoData.playerName;
            Text_JobName.text = JobTools.GetDescription(playerBaseInfoData.jobEnum);
            Text_Lv.text = $"Lv: {playerBaseInfoData.level.Value}";

            LogTools.LogGreen($"读取到的角色名为:{playerBaseInfoData.playerName}");

        }

        public void SetSelect(bool b) {
            Img_Select.gameObject.SetActive(b);
        }
    }

}