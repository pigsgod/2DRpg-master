using UnityEngine;

namespace XiaoBei {

    public class SlidingObjectScaling : MonoBehaviour {
        // 缩放比例限制
        public float MinScale = 0.5f;
        public float MaxScale = 3.0f;

        // 缩放速率
        public float ScaleRate = 1f;

        private void Update() {
            CheckForScaling();
        }

        private void CheckForScaling() {
            // 检查是否有两个手指触摸
            if (Input.touchCount == 2) {
                // 获取两个触摸点的位置
                Touch touch1 = Input.GetTouch(0);
                Touch touch2 = Input.GetTouch(1);

                // 计算两个触摸点之间的距离变化
                float prevTouchDistance = Vector2.Distance(touch1.position - touch1.deltaPosition, touch2.position - touch2.deltaPosition);
                float currentTouchDistance = Vector2.Distance(touch1.position, touch2.position);
                float distanceDelta = (currentTouchDistance - prevTouchDistance) * ScaleRate;

                // 根据手指移动方向确定缩放方向
                float newScale = transform.localScale.x + distanceDelta;
                newScale = Mathf.Clamp(newScale, MinScale, MaxScale);
                transform.localScale = new Vector3(newScale, newScale, newScale);
            }
            // 如果只有一个手指触摸或没有手指触摸, 则使用之前的鼠标滚轮缩放功能
            else if (Input.mouseScrollDelta.y != 0) {
                float scrollDelta = Input.mouseScrollDelta.y * ScaleRate;
                float newScale = transform.localScale.x + scrollDelta;
                newScale = Mathf.Clamp(newScale, MinScale, MaxScale);
                transform.localScale = new Vector3(newScale, newScale, newScale);
            }
        }
    }

}