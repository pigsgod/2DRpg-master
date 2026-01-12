using Assets.HeroEditor4D.Common.Scripts.CharacterScripts;
using QFramework;
using Sirenix.OdinInspector;
using UnityEngine;
using XiaoBei.Entity.Player;
using XiaoBei.Tools;

namespace XiaoBei {

    public partial class PlayerController : MonoBehaviour {


        private AnimationEvents animationEvents;

        private float timer; //当前倒计时变量


        public void OnInit() {
            GameLayerController.Instance.PlayerController = this;
            RegisterUIEvent();
            InitPlayerDirection();
            EnumEventSystem.Global.Send(UIEventEnum.RefreshPlayerEquipUI);
            character.RefreshModel();
        }


        private void Update() {
            // timer += Time.deltaTime;
            // if (timer > attackInterval) { //时间间隔
            //     timer = 0;
            //     Attack();
            //     return;
            // }
            // UpdatePlayerControls();

            ChangeState();
            Actions();
        }

        private void FixedUpdate() {
            // if (!GameManager.Instance.OnInit) {
            //     return;
            // }

            UpdatePlayerControls();
        }


        private void RegisterUIEvent() {
            if (animationEvents.IsNull()) {
                animationEvents = character.GetComponent<AnimationEvents>();
            }

            animationEvents.OnEvent += OnCharacterAnimationEvent;

            EnumEventSystem.Global.Register(UIEventEnum.RefreshPlayerEquipUI, OnRefreshPlayerEquipUI)
            .UnRegisterWhenGameObjectDestroyed(gameObject);
        }


        /// <summary>
        /// 穿戴装备后刷新角色模型
        /// </summary>
        /// <param name="arg1"></param>
        /// <param name="arg2"></param>
        private void OnRefreshPlayerEquipUI(int arg1, object[] arg2) {
            character.RefreshModel();
        }


        /// <summary>
        ///     角色动画事件回调
        /// </summary>
        /// <param name="eventName"></param>
        private void OnCharacterAnimationEvent(string eventName) {

            // LogTools.LogGreen("OnCharacterAnimationEvent:   " + eventName + "_character.WeaponType:   " + character.WeaponType);

            //获取当前人物装备的武器ID
            // string weaponExteriorId = GameDataManager.Instance.PlayerCharacterProperty.Weapon.exteriorId;
            // 如果携带的是法杖之类的 则转为法杖攻击

            switch (eventName) {
                case "Shot":
                case "Fire":
                    ShotAttack();
                    break;

                case "Slash":
                    SlashAttack();
                    break;
            }


        }


        public void SetPositon(Vector2 position) {
            transform.Position(position);
        }
    }

}