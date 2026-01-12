#region

using System;
using QFramework;
using UnityEngine;

#endregion

public static class GameObjectPoolExtend {

    /// <summary>
    ///     把该对象回收到对象池中
    /// </summary>
    /// <param name="self"></param>
    /// <typeparam name="T"></typeparam>
    public static void RecycleToPool(this GameObject self) {
        if (self.TryGetComponent(out PooledObject pooledObject)) {
            pooledObject.Pool.ReturnObject(self.gameObject);
        }
    }

    /// <summary>
    ///     把该对象延迟回收到对象池中
    /// </summary>
    /// <param name="self"></param>
    /// <param name="time"></param>
    /// <typeparam name="T"></typeparam>
    /// <returns></returns>
    public static GameObject RecycleToPool(this GameObject self, float time, Action action = null) {
        ActionKit.Delay(time, () => {
            if (self.TryGetComponent(out PooledObject pooledObject)) {
                action?.Invoke();
                pooledObject.Pool.ReturnObject(self);
            }
        }).StartGlobal();
        return self;
    }

    /// <summary>
    ///     判断是否是玩家
    /// </summary>
    /// <param name="self"></param>
    /// <returns></returns>
    public static Collider2D IsPlayerByTag(this Collider2D self) {
        if (self.CompareTag("Player")) {
            return self;
        }

        // Debug.Log("IsPlayerByTag: " + self.name + " tag: " + self.tag);
        return null;
    }


    /// <summary>
    ///     判断对方是否是敌人
    /// </summary>
    /// <param name="self"></param>
    /// <returns></returns>
    public static Collider2D IsEnemyByTag(this Collider2D self) {
        if (self.CompareTag("Enemy")) {
            return self;
        }

        // Debug.Log("IsPlayerByTag: " + self.name + " tag: " + self.tag);
        return null;
    }

    public static GameObject IsEnemyByTag(this GameObject self) {
        if (self.CompareTag("Enemy")) {
            return self;
        }

        // Debug.Log("IsPlayerByTag: " + self.name + " tag: " + self.tag);
        return null;
    }


}