#region

using UnityEngine;
using UnityEngine.EventSystems;

#endregion

namespace XiaoBei.Tools {

    public static class UITools {

        /// <summary>
        ///     判断是否点击UI
        ///     true 点击了UI
        ///     false 没有点击UI
        /// </summary>
        /// <returns></returns>
        public static bool IsClickUI() {
            return EventSystem.current.IsPointerOverGameObject();
        }

        /// <summary>
        ///     清除父物体下面的所有子物体
        /// </summary>
        /// <param name="parent"></param>
        public static void ClearChild(GameObject parent) {
            for (int i = 0; i < parent.transform.childCount; i++) Object.Destroy(parent.transform.GetChild(i).gameObject);
        }
    }

}