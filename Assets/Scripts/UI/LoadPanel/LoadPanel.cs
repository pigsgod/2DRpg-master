using System;
using System.Collections;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using FrameworkExten;
using UnityEngine;
using UnityEngine.UI;
using QFramework;
using UniFramework.Event;
using UniRx;
using UnityEngine.SceneManagement;
using YooAsset;

namespace XiaoBei {

    public class LoadPanelData : UIPanelData { }

    public partial class LoadPanel : UIPanel {

        private AsyncOperation operation;

        protected override void OnInit(IUIData uiData = null) {
            mData = uiData as LoadPanelData ?? new LoadPanelData();
            SetDrag(false);
            // LoadAsyncScene();

            float loadingTime = 0.1f;
            Slider_LoadingBar.value = 0f;
            Slider_LoadingBar.DOValue(100, loadingTime).OnUpdate(() => { Text_LoadingValue.text = $"<color=#00FFFF>Loading...</color> {(int)Slider_LoadingBar.value}%"; }).OnComplete(() => {
                CloseSelf();
                // SceneManager.LoadScene("Scenes/FightScene");
                // InitDebugButton();

                UIKit.OpenPanel<CharacterCreateSelectPanel>();
            });


        }


        private void InitDebugButton() {
            Button button = ResManager.LoadAsset<GameObject>("Assets/Art/DefaultPackage/UIPrefab/Common/Btn_Debug.prefab").InstantiateWithParent(UIKit.Root.Bg).GetComponent<Button>();
            button.GetOrAddComponent<Button>().onClick.AddListener(() => { UIKit.OpenPanel<DebugPanel>(); });
        }

        // private float tarValue;
        // private float currValue = 0f;
        //
        // private void LoadAsyncScene() {
        //     var progressObservable = new ScheduledNotifier<float>();
        //     var loadSceneAsync = SceneManager.LoadSceneAsync("Scenes/FightScene");
        //     loadSceneAsync.allowSceneActivation = false;
        //
        //     loadSceneAsync.AsAsyncOperationObservable(progressObservable)
        //         .Subscribe(operation => {
        //             Debug.Log("场景加载完毕");
        //         });
        //     progressObservable.Subscribe(progress => {
        //         tarValue = progress * 100f;
        //     });
        //
        //     Observable.EveryUpdate().Subscribe(_ => {
        //         if (currValue < tarValue) {
        //             currValue++;
        //             Slider_LoadingBar.value = currValue;
        //             Text_LoadingValue.text = $"<color=#00FFFF>Loading...</color> {currValue}%";
        //             return;
        //         }
        //
        //         if (currValue >= 90f) {
        //             currValue++;
        //             Slider_LoadingBar.value = currValue;
        //             Text_LoadingValue.text = $"<color=#00FFFF>Loading...</color> {currValue}%";
        //             if (currValue >= 100f) {
        //                 // loadSceneAsync.allowSceneActivation = true;
        //             }
        //         }
        //     });
        // }


        protected override void OnOpen(IUIData uiData = null) { }

        protected override void OnShow() { }

        protected override void OnHide() { }

        protected override void OnClose() { }
    }

}