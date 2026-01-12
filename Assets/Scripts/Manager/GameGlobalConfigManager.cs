using System.Collections.Generic;
using System.Linq;
using QFramework;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.Tilemaps;
using XiaoBei.Enemy.Config;

namespace XiaoBei {


    /// <summary>
    /// 游戏全局配置管理器
    /// </summary>
    public class GameGlobalConfigManager : Singleton<GameGlobalConfigManager> {

        private static ItemIdConfigGlobalSO itemIdConfigGlobalSo;
        public static ItemIdConfigGlobalSO ItemIdConfigGlobalSo => itemIdConfigGlobalSo;


        private static GameConfigGlobalSO gameConfigGlobal;
        public static GameConfigGlobalSO GameConfigGlobalSo => gameConfigGlobal;

        private GameGlobalConfigManager() { }

        public override void OnSingletonInit() {
            if (gameConfigGlobal.IsNull()) {
                gameConfigGlobal = ResManager.LoadAsset<GameConfigGlobalSO>("Assets/Art/DefaultPackage/Configs/SO/GameGlobalConfig.asset");
                LogTools.LogGreen($"读取 [游戏全局配置] 成功 ");
            }

            if (itemIdConfigGlobalSo.IsNull()) {
                itemIdConfigGlobalSo = ResManager.LoadAsset<ItemIdConfigGlobalSO>("Assets/Art/DefaultPackage/Configs/SO/ItemGlobalConfig.asset");
                LogTools.LogGreen($"读取 [游戏全局ID表] 成功 ");
            }
        }

        /// <summary>
        /// 获取锻造概率的配置
        /// </summary>
        /// <param name="level">目标等级</param>
        /// <param name="type">类型 1 获取强化概率 2获取精炼概率</param>
        /// <returns></returns>
        public ForgingProbability GetForgingProbability(int level, int type) {
            if (gameConfigGlobal.IsNull()) {
                LogTools.LogError($"[游戏全局配置] 为空,请检查");
            }

            List<ForgingProbability> forgingProbabilities = null;
            if (type == 1) {
                forgingProbabilities = gameConfigGlobal.Intensifications;
            }

            if (type == 2) {
                forgingProbabilities = gameConfigGlobal.Refines;
            }

            if (forgingProbabilities.IsNullOrEmpty()) {
                LogTools.LogError($"[游戏全局配置] 锻造概率为空,请检查");
            }

            return forgingProbabilities.Find(e => e.level == level);
        }


        /// <summary>
        /// 获取对应id的特殊装备词条
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public SpecialAttributeSO GetSpecialAttribute(SpecialAttributeTermsEnum _specialAttributeTermsEnum) {
            SpecialAttributeSO so = gameConfigGlobal.SpecialAttributeListSo.list.FindLast(e => e.valueEnum == _specialAttributeTermsEnum);
            if (so.IsNull()) {
                LogTools.LogError($"没有找到{_specialAttributeTermsEnum}的特殊装备词条");
                return null;
            }

            return so;
        }


        /// <summary>
        /// 根据等级获取等级配置信息
        /// </summary>
        /// <param name="level"></param>
        /// <returns></returns>
        public LevelConfigItem GetLevelConfigItemByLevel(int level) {
            if (gameConfigGlobal.LevelConfigItems.IsNullOrEmpty()) {
                LogTools.LogError("levelConfigItems is null or empty");
            }

            LevelConfigItem levelConfig = gameConfigGlobal.LevelConfigItems.LastOrDefault(item => item.level == level);
            if (levelConfig == null) {
                levelConfig = new LevelConfigItem() {
                    level = level,
                    needExp = 9999999999999
                };
            }

            return levelConfig;
        }


        /// <summary>
        /// 从 attributeTermsEnums 获取 randomAffixCount 条不重复的词条
        /// </summary>
        /// <param name="randomAffixCount"></param>
        /// <param name="attributeTermsEnums"></param>
        /// <returns></returns>
        public List<AdditionalAttributeStruct> GetRandomAttributes(int randomAffixCount, List<AttributeTermsEnum> attributeTermsEnums) {
            List<AttributeTermsEnum> tempAttributeTermsEnums = new();
            tempAttributeTermsEnums.AddRange(attributeTermsEnums);
            List<AdditionalAttributeStruct> additionalAttributes = new List<AdditionalAttributeStruct>();
            for (int i = 0; i < randomAffixCount; i++) {
                int randomIndex = Random.Range(0, tempAttributeTermsEnums.Count);
                AttributeTermsEnum attributeTermsEnum = tempAttributeTermsEnums[randomIndex];
                tempAttributeTermsEnums.RemoveAt(randomIndex);
                AdditionalAttributeStruct additionalAttributeStruct = new AdditionalAttributeStruct() {
                    valueEnum = attributeTermsEnum
                };
                additionalAttributes.Add(additionalAttributeStruct);
            }

            return additionalAttributes;
        }
    }


}