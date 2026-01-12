using System;
using Assets.HeroEditor4D.Common.Scripts.CharacterScripts;
using Assets.HeroEditor4D.Common.Scripts.Enums;
using UnityEngine;
using QFramework;
using XiaoBei.Entity.Player;
using XiaoBei.Tools;

namespace XiaoBei {

    public partial class Go_CreateCharacter : ViewController {

        public Character4D character4D;

        /// <summary>
        /// 当前用户选择的职业
        /// </summary>
        private JobEnum currentSelectJob = JobEnum.Warrior;

        private void Start() {
            SetDrag(false);
            LogTools.LogGreen($"character4D");


            Button_Back.onClick.AddListener(() => { ShowOrHide(false); });

            Btn_Confirm.onClick.AddListener(OnConfirm);

            Tog_Job_1.onValueChanged.AddListener((e) => {
                if (e) {
                    OnSelectJob(JobEnum.Warrior);
                }
            });
            Tog_Job_2.onValueChanged.AddListener((e) => {
                if (e) {
                    OnSelectJob(JobEnum.Mage);
                }
            });
            Tog_Job_3.onValueChanged.AddListener((e) => {
                if (e) {
                    OnSelectJob(JobEnum.Archer);
                }
            });

        }

        private void OnSelectJob(JobEnum mage) {
            currentSelectJob = mage;
            LogTools.LogGreen($"当前选择的职业是:{currentSelectJob}");
        }

        /// <summary>
        /// 确认创建
        /// </summary>
        private void OnConfirm() {
            string inputNameText = InputField_UserName.text;
            if (inputNameText.IsNullOrEmpty()) {
                MessageManager.ShowTips("请输入角色名称", false, TipsType.Error);
                return;
            }

            MessageManager.OpenMessageBox($"确认以{TextTools.TextColorToColor($"[{InputField_UserName.text}]", Color.cyan)}的身份开始游戏吗?",
                () => { CreateNewCharacter(); },
                () => { });


        }

        /// <summary>
        /// 显示或者隐藏
        /// </summary>
        /// <param name="flag"></param>
        public void ShowOrHide(bool flag) {
            if (flag) {
                character4D.Parts.ForEach(i => i.ResetEquipment());
                new CharacterAppearance().Setup(character4D);
                InputField_UserName.text = String.Empty;
                this.Show();
            } else {
                this.Hide();
                characterCreateSelectPanel.ShowOrHideAllCharacterModel(true);
            }

            characterCreateSelectPanel.RefreshUI();

        }

        /// <summary>
        /// 创建新角色
        /// </summary>
        private void CreateNewCharacter() {
            GameDataSaveConstant.ArchiveSlotIndex = selectSlotIndex;
            PlayerBaseInfoData playerBaseInfoData = new PlayerBaseInfoData();
            playerBaseInfoData.playerName = InputField_UserName.text;
            playerBaseInfoData.modelJson = character4D.ToJson();
            playerBaseInfoData.jobEnum = currentSelectJob;
            playerBaseInfoData.Save();
            ShowOrHide(false);
            characterCreateSelectPanel.RefreshUI();
        }

        private int selectSlotIndex = -1;
        private CharacterCreateSelectPanel characterCreateSelectPanel;

        public void SetIndex(int _selectSlotIndex, CharacterCreateSelectPanel _characterCreateSelectPanel) {
            selectSlotIndex = _selectSlotIndex;
            characterCreateSelectPanel = _characterCreateSelectPanel;
        }
    }

}