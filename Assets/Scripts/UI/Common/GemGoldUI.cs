using UnityEngine;
using QFramework;
using UniRx;
using XiaoBei.Entity.Player;

namespace XiaoBei {

    public partial class GemGoldUI : ViewController {

        private PlayerCommonData playerCommonData;

        private void Start() {
            playerCommonData = GameDataManager.Instance.PlayerCommonData;
            playerCommonData.goldAmount.Subscribe(e => { OnGoldAmountChange(); }).AddTo(this);
            playerCommonData.gemAmount.Subscribe(e => { OnGemAmountChange(); }).AddTo(this);
        }

        /// <summary>
        /// 当钻石数量改变时
        /// </summary>
        private void OnGemAmountChange() {
            Text_Gem_Value.text = GameDataManager.Gem().ToString();
        }

        /// <summary>
        /// 当金币数量改变时
        /// </summary>
        private void OnGoldAmountChange() {
            Text_Gold_Value.text = GameDataManager.Coin().ToString();
        }
    }

}