using UnityEngine;
using QFramework;
using XiaoBei.Tools;

namespace XiaoBei {

    public partial class Go_LogCell : ViewController {

        public Sprite Bg_1;

        public Sprite Bg_2;

        public void SetData(GameLogStruct gameLogStruct) {
            SetDrag(false);
            Text_Time.text = DateTools.TimestampFormat(gameLogStruct.timestamp);
            Text_Value.text = gameLogStruct.value;

            switch (gameLogStruct.tipsType) {
                case TipsType.Red:
                    Img_Bg.sprite = Bg_2;
                    break;
                default:
                    Img_Bg.sprite = Bg_1;
                    break;
            }
        }
    }

}