using UnityEngine;
using QFramework;

namespace XiaoBei {

    public partial class Go_EquipRunePanel : ViewController {
        private void Start() {
            Btn_Close.onClick.AddListener(() => { this.Hide(); });
        }


    }

}