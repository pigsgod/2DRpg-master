#region

using System.Collections;
using FrameworkExten;
using QFramework;
using UniFramework.Event;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using XiaoBei;
using YooAsset;

#endregion

public class GameManager : MonoSingleton<GameManager> {

    /// <summary>
    /// 资源系统运行模式
    /// </summary>
    public static EPlayMode PlayMode = EPlayMode.EditorSimulateMode;

    public bool OnInit = false;

    private void Awake() {
        LogTools.LogCyan($"资源系统运行模式：{PlayMode}");
        Application.targetFrameRate = 200;
        Application.runInBackground = true;

        //设置存档槽索引
        GameDataSaveConstant.ArchiveSlotIndex = 0;

        if (PlayMode == EPlayMode.EditorSimulateMode) {
            LocalSaveManager.SetStorePath(E_StoreMode.BETA);
        } else {
            LocalSaveManager.SetStorePath(E_StoreMode.RTL);
        }


    }

    private IEnumerator Start() {
        // 初始化事件系统
        UniEvent.Initalize();

        // 初始化YooAssets资源系统
        YooAssets.Initialize();

        PatchOperation operation = new(YooAssetsConstant.DefaultPackage, EDefaultBuildPipeline.BuiltinBuildPipeline.ToString(), GameManager.PlayMode);
        YooAssets.StartOperation(operation);


        yield return operation;


        //
        //修改Qframework的UI界面加载方式
        UIKit.Config.PanelLoaderPool = new YooAssetsPanelLoaderPool();

        GameGlobalConfigManager gameGlobalConfigManager = GameGlobalConfigManager.Instance;
        ObjectPoolManager objectPoolManager = ObjectPoolManager.Instance;
        QuestManager questManager = QuestManager.Instance;

        // UIKit.OpenPanel<LoadPanel>();

        //todo 默认使用存档1进行游戏
        EnterGame(1);


        // UIKit.OpenPanel<GameLayerPanel>(UILevel.Bg);

        // //
        // //初始化调试按钮

        // // //刷新当前角色属性
        // GameDataManager.Instance.PlayerAttributesData.RefreshPlayerAttributes();
        // ObjectPoolManager objectPoolManager = ObjectPoolManager.Instance;
        // QuestManager questManager = QuestManager.Instance;
        //
        // EnumEventSystem.Global.Send(GameEventEnum.RefreshQuestRemind);
        //
        // OnInit = true;
    }


    private void InitDebugButton() {
        Button button = ResManager.LoadAsset<GameObject>("Assets/Art/DefaultPackage/UIPrefab/Common/Btn_Debug.prefab").InstantiateWithParent(UIKit.Root.Bg).GetComponent<Button>();
        button.GetOrAddComponent<Button>().onClick.AddListener(() => { UIKit.OpenPanel<DebugPanel>(); });
    }


    /// <summary>
    /// 选择完角色后的进入游戏
    /// </summary>
    /// <param name="selectSlotIndex"></param>
    public void EnterGame(int selectSlotIndex) {
        GameDataSaveConstant.ArchiveSlotIndex = selectSlotIndex;
        LogTools.LogGreen($"进入游戏 当前存档是 :{selectSlotIndex}");


        //读取存档
        GameDataManager.Instance.LoadAllData();

        //判断我是否在FightScene场景中 
        //如果不在 则进行加载, 如果在场景中 则重新加载场景
        UIKit.CloseAllPanel();
        SceneManager.LoadScene("Scenes/FightScene");
        LogTools.LogGreen($"重新载入场景...");
        // InitDebugButton();


        
        // SceneManager.LoadScene("Scenes/FightScene");


        // UIKit.OpenPanel<GameLayerPanel>(UILevel.Bg);
        // //
        // //初始化调试按钮
        // // InitDebugButton();
        // // //刷新当前角色属性
        // GameDataManager.Instance.PlayerAttributesData.RefreshPlayerAttributes();
        // ObjectPoolManager objectPoolManager = ObjectPoolManager.Instance;
        // QuestManager questManager = QuestManager.Instance;
        //
        // EnumEventSystem.Global.Send(GameEventEnum.RefreshQuestRemind);
        //
        // OnInit = true;
    }
}