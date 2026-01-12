using UnityEngine;

namespace XiaoBei.Tools {

    public class TextTools {


        /// <summary>
        /// 添加富文本颜色
        /// </summary>
        /// <param name="str"></param>
        /// <param name="color"></param>
        /// <returns></returns>
        public static string TextColorToColor(string str, Color color) {
            //color 转十六进制
            string hex = ColorUtility.ToHtmlStringRGBA(color);
            return $"<color=#{hex}>{str}</color>";
        }
    }

}