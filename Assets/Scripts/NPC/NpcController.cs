using System;
using System.Collections.Generic;
using Enemy.Quest;
using UnityEngine;
using QFramework;
using UniRx;
using UniRx.Triggers;
using XiaoBei.Enemy.Config;

namespace XiaoBei {

    public partial class NpcController : ViewController {

        private bool interactive = false;


        [Header("NPC配置文件")] public NpcConcigSO NpcConcigSo;

        private void Awake() {
            EnumEventSystem.Global.Register(GameEventEnum.RefreshQuestRemind, OnRefreshQuestRemind);
        }

        /// <summary>
        /// 任务发布者
        /// </summary>
        private QuestPromulgator questPromulgator;

        private void Start() {


            HitBox.OnTriggerEnter2DAsObservable().Subscribe(collider2D => {
                if (collider2D.IsPlayerByTag()) {
                    interactive = true;
                    // LogTools.LogGreen($"玩家进入了NPC {this.name}");
                    // UIManager.Instance.ShowPanel<NpcPanel>();
                }
            });


            HitBox.OnTriggerExit2DAsObservable().Subscribe(collider2D => {
                if (collider2D.IsPlayerByTag()) {
                    interactive = false;
                    UIKit.ClosePanel<NPCDialogPanel>();
                    UIKit.ClosePanel<WarehousePanel>();
                    UIKit.ClosePanel<DecompositionPanel>();
                }
            });


            Text_Name.text = NpcConcigSo.npcName;
            Text_Name.color = NpcConcigSo.nameColor;
            Text_Desc.text = NpcConcigSo.npcDesc;
            Text_Desc.color = NpcConcigSo.descColor;
            NpcModel.FromJson(NpcConcigSo.npcModelJson, true);
            questPromulgator = this.GetOrAddComponent<QuestPromulgator>();
            questPromulgator.SetQuestConfigSos(NpcConcigSo);

            // OnRefreshQuestRemind(0,null);
        }

        /// <summary>
        /// 刷新任务提醒
        /// </summary>
        private void OnRefreshQuestRemind(int i, object[] objects) {
            List<QuestConfigSO> questConfigSos = questPromulgator.IsAvailableQuest();
            ShowQuestRemind(0);
            //如果有未接受任务
            if (questConfigSos.IsNotNullAndEmpty()) {
                ShowQuestRemind(1);
            }

            //如果有对话任务
            if (questPromulgator.IsAvailableDialogue()) {
                ShowQuestRemind(3);
            }
        }

        /// <summary>
        /// 显示NPC头顶上的任务图标
        /// </summary>
        /// <param name="_type">0隐藏全部  1 向下箭头  2感叹号 3问号</param>
        public void ShowQuestRemind(int _type) {
            //todo
            return;
            Img_questionIndicator.Hide();
            Img_exclamationIndicator.Hide();
            Img_downArrowIndicator.Hide();
            switch (_type) {
                case 1:
                    Img_downArrowIndicator.Show();
                    break;
                case 2:
                    Img_exclamationIndicator.Show();
                    break;
                case 3:
                    Img_questionIndicator.Show();
                    break;
            }
        }

        private void Update() {
            //如果玩家按下G键 则显示NPC对话框
            if (interactive) {
                if (Input.GetKeyDown(KeyCode.G)) {
                    // LogTools.LogMagenta($" 玩家按下了G键 显示NPC对话框 {this.name}");
                    // questGiver?.StartDialogueWithPlayer();
                    EnumEventSystem.Global.Send(GameEventEnum.QuestCountChanges, QuestType.Dialogue, NpcConcigSo.npcName);
                    UIKit.OpenPanel<NPCDialogPanel>(new NPCDialogPanelData() {
                        NpcConfig = NpcConcigSo,
                        QuestPromulgator = questPromulgator
                    });
                }
            }
        }
    }

}