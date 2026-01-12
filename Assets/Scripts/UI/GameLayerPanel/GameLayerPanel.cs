using Dungeon;
using QFramework;
using UniRx;
using UnityEngine.SceneManagement;
using XiaoBei;
using XiaoBei.Entity.Player;
using XiaoBei.Tools;

namespace XiaoBei {

    public class GameLayerPanelData : UIPanelData { }


    public partial class GameLayerPanel : UIPanel {

        private PlayerBaseInfoData _baseInfoData;

        private LevelConfigItem nextLevelConfig;
        private PlayerController playerController;

        public Go_FightUI fightUI;
        public Go_HomeUI homeUI;


        private void TestButtons() {

            Btn_Skill_1.onClick.AddListener(() => {
                if (int.TryParse(Input_Skill.text, out int skillId)) {
                    playerController.UseSkill(skillId, playerController.transform.position);
                }
            });

            Btn_GoHome.onClick.AddListener(() => { SceneTools.ShowMainScene(); });


            Btn_CharacterAttributePanel.onClick.AddListener(() => { UIKit.OpenPanel<EquipmentPanel>(); });
            Btn_OpenInventory.onClick.AddListener(() => { UIKit.OpenPanel<InventoryPanel>(); });

            Btn_OpenQuestList.onClick.AddListener(() => { UIKit.OpenPanel<QuestPanel>(); });

            Btn_OpenGameLog.onClick.AddListener(() => { UIKit.OpenPanel<GameLogPanel>(); });

            Btn_OpenSelectLevel.onClick.AddListener(() => { UIKit.OpenPanel<SelectLevelPanel>(); });


            Btn_GoHome.onClick.AddListener(() => { SceneTools.ShowMainScene(); });

            Btn_OpenTalentTree.onClick.AddListener(() => { UIKit.OpenPanel<TalentTreePanel>(); });

            Btn_SelectCharacter.onClick.AddListener(() => {
                UIKit.OpenPanel<CharacterCreateSelectPanel>(new CharacterCreateSelectPanelData(){isShowBackBtn = true});
            });
        }

        protected override void OnInit(IUIData uiData = null) {
            mData = uiData as GameLayerPanelData ?? new GameLayerPanelData();

            _baseInfoData = GameDataManager.Instance.PlayerBaseInfoData;
            playerController = GameLayerController.Instance.PlayerController;

            // Btn_OpenInventoryPanel.onClick.AddListener(() => {
            //     UIKit.OpenPanel<InventoryPanel>();
            // });
            SetDrag(false);

            RegisterUserLevelInfo();
            fightUI.Hide();

            TestButtons();

        }


        private void RegisterUserLevelInfo() {
            _baseInfoData.level.Subscribe(level => {
                Text_Level.text = level.ToString();
                nextLevelConfig = GameGlobalConfigManager.Instance.GetLevelConfigItemByLevel(level + 1);
            }).AddTo(gameObject);

            _baseInfoData.currentExp.Subscribe(exp => {
                //计算经验条
                float needExpPercent = (float)exp / nextLevelConfig.needExp;
                Img_Exp.fillAmount = needExpPercent;
                Text_CurrentExp.text = $"{exp}/{nextLevelConfig.needExp} <b>{(int)(needExpPercent * 100)}%</b> ";

                //判断是否升级
                if (exp >= nextLevelConfig.needExp) {
                    _baseInfoData.currentExp.Value = _baseInfoData.currentExp.Value - nextLevelConfig.needExp;
                    _baseInfoData.level.Value++;
                    GameLayerController.Instance.PlayerController.OnLevelUp();
                }
            }).AddTo(gameObject);

        }


        protected override void OnOpen(IUIData uiData = null) { }

        protected override void OnShow() { }

        protected override void OnHide() { }

        protected override void OnClose() { }


    }

}