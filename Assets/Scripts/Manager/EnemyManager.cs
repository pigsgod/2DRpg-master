using System.Collections.Generic;
using System.Linq;
using QFramework;
using UnityEngine;
using XiaoBei;
using XiaoBei.Enemy.Config;

[MonoSingletonPath("[MonoSingleton]/SkillManager")]
public class EnemyManager : MonoSingleton<EnemyManager> {


    /// <summary>
    /// 普通敌人配置列表
    /// </summary>
    private List<EnemyConfigSO> normalEnemyConfigList = new();

    /// <summary>
    /// Boss敌人列表
    /// </summary>
    private List<EnemyConfigSO> bossEnemyConfigList = new();

    /// <summary>
    /// 全部敌人列表
    /// </summary>
    private List<EnemyConfigSO> allEnemyConfigList = new();


    public override void OnSingletonInit() {
        if (normalEnemyConfigList.IsNullOrEmpty()) {
            EnemyListSO enemyListSo = ResManager.LoadAsset<EnemyListSO>("Assets/Art/DefaultPackage/Configs/SO/List/EnemyListSO.asset");
            normalEnemyConfigList = enemyListSo.list.Where(e => e.isBoss == false).ToList();
            bossEnemyConfigList = enemyListSo.list.Where(e => e.isBoss == true).ToList();
            allEnemyConfigList = enemyListSo.list;
        }
    }

    /// <summary>
    /// 获取怪物的预制体
    /// </summary>
    /// <param name="enemyId"></param>
    /// <returns></returns>
    public GameObject GetEnemyPrefabById(int dungeonLevel, string enemyId, Vector2 startPosition) {
        EnemyConfigSO enemyConfigSo = allEnemyConfigList.Find(e => e.enemyId.Equals(enemyId));
        GameObject enemyPrefab = enemyConfigSo.enemyPrefab;
        //从怪物对象池中获取对象 如果没有对象池则创建一个新的对象池
        GameObject enemyObject = ObjectPoolManager.Instance.GetEnemyObject(dungeonLevel, enemyConfigSo, startPosition);
        return enemyObject;
    }

    /// <summary>
    /// 随机获取一个怪物
    /// </summary>
    /// <returns></returns>
    public GameObject GetRandomNormalEnemyPrefab(int dungeonLevel, Vector2 enemyStartPosition) {
        EnemyConfigSO enemyConfigSo = allEnemyConfigList.GetRandomItem();
        return GetEnemyPrefabById(dungeonLevel, enemyConfigSo.enemyId, enemyStartPosition);
        // return GetEnemyPrefabById("Enemy_1");
    }

    /// <summary>
    /// 从对象池中获取全部普通的怪物 测试使用
    /// </summary>
    /// <returns></returns>
    public List<GameObject> GetAllNormalEnemys() {
        List<GameObject> enemys = new();
        allEnemyConfigList.ForEach(e => {
            GameObject enemyObject = ObjectPoolManager.Instance.GetEnemyObject(100, e, Vector2.zero);
            enemys.Add(enemyObject);
        });
        return enemys;
    }

    /// <summary>
    /// 创建训练木桩
    /// </summary>
    public GameObject CreateScarecrow(Vector2 startPosition) {

        return GetEnemyPrefabById(100, "Enemy_0", startPosition);
        // GetEnemyPrefabById("Enemy_0",new Vector2(3f,5f));
        // GetEnemyPrefabById("Enemy_0",new Vector2(3f,0f));
        // GetEnemyPrefabById("Enemy_0",new Vector2(-0.5f,-3.5f));
        // GetEnemyPrefabById("Enemy_0",new Vector2(4f,-3.5f));
        // GetEnemyPrefabById("Enemy_0",new Vector2(-8f,1.2f));
        return null;
    }


    /// <summary>
    /// 批量创建普通怪物
    /// </summary>
    /// <param name="enemyId">怪物ID</param>
    /// <param name="startPosition"> 怪物创建坐标</param>
    /// <param name="radius"> 半径 </param>
    /// <param name="enemyCount"> 数量 </param>
    public void BatchGetNormalEnemyById(int dungeonLevel, string enemyId, Vector2 startPosition, float radius, int enemyCount) {
        for (int i = 0; i < enemyCount; i++) {
            Vector2 randomPosition = startPosition + new Vector2(Random.Range(-radius, radius), Random.Range(-radius, radius));
            GameObject enemyObject = GetEnemyPrefabById(dungeonLevel, enemyId, randomPosition);
        }
    }

    /// <summary>
    /// 创建普通怪物根据ID
    /// </summary>
    /// <param name="dungeonLevel"></param>
    /// <param name="enemyId"></param>
    /// <param name="startPosition"></param>
    public void CreateNormalEnemyById(int dungeonLevel, string enemyId, Vector2 startPosition) {
        GameObject enemyObject = GetEnemyPrefabById(dungeonLevel, enemyId, startPosition);
    }

    /// <summary>
    /// 随机创建普通怪物
    /// </summary>
    /// <param name="enemyLevel"></param>
    /// <param name="startPosition"></param>
    public GameObject RandomCreateNormalEnemy(int enemyLevel, Vector2 startPosition) {
        string enemyId = normalEnemyConfigList.Where(e => !e.enemyId.Equals("Enemy_0")).ToList().GetRandomItem().enemyId;
        return GetEnemyPrefabById(enemyLevel, enemyId, startPosition);
    }

    /// <summary>
    /// 随机创建一个Boss怪物
    /// </summary>
    /// <param name="enemyLevel"></param>
    /// <param name="startPosition"></param>
    public GameObject RandomCreateBossEnemy(int enemyLevel, Vector2 startPosition) {
        string enemyId = bossEnemyConfigList.ToList().GetRandomItem().enemyId;
        return GetEnemyPrefabById(enemyLevel, enemyId, startPosition);
    }


}