using System;
using System.Collections.Generic;
using QFramework;
using XiaoBei.Tools;

namespace XiaoBei {

    public class MessageManager {

        /// <summary>
        /// 游戏日志列表 通过游戏中tips类型进行分类
        /// </summary>
        public static List<GameLogStruct> gameLogStructs;


        static MessageManager() {
            gameLogStructs = new List<GameLogStruct>();
        }


        /// <summary>
        /// 显示Tips 消息
        /// </summary>
        /// <param name="isSaveLog">是否写入到日志中</param>
        /// <param name="value"></param>
        /// <param name="tipsType"></param>
        /// <param name="time"></param>
        public static void ShowTips(string value, bool isSaveLog = false, TipsType tipsType = TipsType.Default, float time = 1f) {
            ObjectPoolManager.Instance.GetGameObjectByType<Go_Tips>().Self(self => {
                self.transform.SetParent(UIKit.Root.PopUI);
                self.Identity();
                self.SetData(value, tipsType, time);
            });
            if (isSaveLog) {
                AddGameLog(value, tipsType);
            }
        }

        public static void OpenMessageBox(string textContent) {
            OpenMessageBox(textContent, "确定", null);
        }

        public static void OpenMessageBox(string textContent, Action onBtn1Call, Action onBtn2Call) {
            OpenMessageBox(textContent, "确定", onBtn1Call, "取消", onBtn2Call);

        }

        public static void OpenMessageBox(string textContent, Action onBtn1Call) {
            OpenMessageBox(textContent, "确定", onBtn1Call, null, null);
        }

        public static void OpenMessageBox(string textContent, string btn1Text, Action onBtn1Call) {
            OpenMessageBox(textContent, btn1Text, onBtn1Call, null, null);
        }

        /// <summary>
        /// 弹出对话框
        /// </summary>
        /// <param name="onBtn1Call">按钮1回调</param>
        /// <param name="onBtn2Call">按钮2回调</param>
        /// <param name="textContent">提示文本</param>
        /// <param name="btn1Text">按钮1文本</param>
        /// <param name="btn2Text">按钮2文本</param>
        public static void OpenMessageBox(string textContent, string btn1Text, Action onBtn1Call, string btn2Text, Action onBtn2Call) {
            UIKit.OpenPanel<MessageBoxPanel>(UILevel.Common, new MessageBoxPanelData() {
                onBtn1Call = onBtn1Call,
                onBtn2Call = onBtn2Call,
                textContent = textContent,
                btn1Text = btn1Text,
                btn2Text = btn2Text
            });
        }

        /// <summary>
        /// 添加记录到 日志中
        /// </summary>
        /// <param name="log"></param>
        /// <param name="tipsType"></param>
        public static void AddGameLog(string log, TipsType tipsType) {
            //获取11位时间戳

            GameLogStruct logStruct = new() { value = log, tipsType = tipsType, timestamp = DateTools.GetCurrentTimeSeconds() };
            //如果 gameLogStructs 数量不超过 300条 则直接添加
            if (gameLogStructs.Count < 300) {
                gameLogStructs.Add(logStruct);
            } else {
                //如果 gameLogStructs 数量超过 300条 则删除第一个
                gameLogStructs.RemoveAt(0);
                gameLogStructs.Add(logStruct);
            }
        }

    }

}