using QFramework;
using UnityEngine;

namespace Dungeon {

    public class DungeonData : Singleton<DungeonData> {

        private DungeonData() { }
        public DungeonPlayerData dungeonPlayerData;

        /// <summary>
        /// 初始化关卡数据
        /// </summary>
        /// <param name="_dungeonLevel"></param>
        /// <param name="_dungeonConfigSo"></param>
        public void Init(int _dungeonLevel) {
            LogTools.LogGreen($"初始化地牢,级别是:{_dungeonLevel}");
            dungeonPlayerData = new DungeonPlayerData();
            dungeonPlayerData.dungeonLevel = _dungeonLevel;
            dungeonPlayerData.surplusEnemyCount = 0;

            //生成波次
            dungeonPlayerData.maxWave = Random.Range(5, 8 + 1);
        }

    }

}