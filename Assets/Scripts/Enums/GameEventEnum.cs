using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace XiaoBei {

    public enum GameEventEnum {


        Start = UIEventEnum.End + 1,

        /// <summary>
        /// 怪物死亡
        /// </summary>
        EnemyDie,

        /// <summary>
        /// 任务计数发生变化
        /// </summary>
        QuestCountChanges,


        /// <summary>
        /// 刷新NPC头顶上的任务提醒
        /// </summary>
        RefreshQuestRemind

    }

}