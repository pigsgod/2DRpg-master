#region

using System;
using Enemy;
using QFramework;
using UnityEngine;
using XiaoBei;
using XiaoBei.Entity.Player;

#endregion

namespace XiaoBei {

    public class Projectiles : MonoBehaviour {

        public float speed = 5f;

        public TrailRenderer Trail;

        public SpriteRenderer arrowSprite;

        private BoxCollider2D boxCollider;

        private Vector3 direction;

        /// <summary>
        ///     当前投射物穿透次数 大于该值时回收
        /// </summary>
        private int penetrationCount = 0;

        private void FixedUpdate() {
            if (direction == Vector3.zero) {
                RecoveryArrow();
            }

            transform.position += direction * (speed * Time.fixedDeltaTime);

            //如果超出屏幕范围 则直接回收到对象池
            // 获取物体的视口坐标
            Vector3 viewportPosition = Camera.main.WorldToViewportPoint(transform.position);

            // 检查视口坐标是否超出范围
            if (viewportPosition.x < -0.3f || viewportPosition.x > 1.3f || viewportPosition.y < -0.3f || viewportPosition.y > 1.3f) {
                // 超出屏幕范围，回收到对象池
                RecoveryArrow();
            }
        }


        PlayerAttributesData playerAttributesData => GameDataManager.Instance.PlayerAttributesData;
        private void Start() { }

        private void OnEnable() {
            penetrationCount = 0;

        }


        // private void OnCollisionEnter2D(Collision2D other) {
        //     try {
        //         // if (other.IsEnemyByTag()) {
        //         if (other.gameObject.IsEnemyByTag()) {
        //             (int damage, bool isCrit) = characterProperty.GetPhysicalDamage();
        //             other.transform.GetComponent<IEnemy>().TakeDamage(damage, isCrit);
        //             penetrationCount++;
        //             Recycling();
        //         }
        //     } catch  (Exception e) {
        //         LogTools.LogGreen("error:" + other.transform.name);
        //         Console.WriteLine(e);
        //         throw;
        //     }
        // }
        private void OnTriggerEnter2D(Collider2D other) {
            try {
                if (other.IsEnemyByTag()) {
                    (int damage, bool isCrit) = playerAttributesData.GetPhysicalDamage();
                    other.transform.GetComponent<IEnemy>()?.TakeDamage(damage, isCrit);
                    penetrationCount++;
                    Recycling();
                }
            }
            catch (Exception e) {
                LogTools.LogGreen("error:" + other.transform.name);
                Console.WriteLine(e);
                throw;
            }
        }

        private bool Recycling() {
            if (penetrationCount >= playerAttributesData.GetPlayerAttribute(AttributeTermsEnum.ProjectilesPenetrationCount).value) {
                RecoveryArrow();
                return true;
            }

            return false;
        }

        public void SetSprite(Sprite sprite) {

            arrowSprite.sprite = sprite;
            if (boxCollider.IsNull()) {
                boxCollider = GetComponent<BoxCollider2D>();
            }

            boxCollider.offset = Vector2.zero;
            boxCollider.size = sprite.bounds.size;
        }

        public void SetDirection(Vector3 dir) {
            direction = dir;

            // // todo 根据 dir 设置人物的朝向
            // if (dir.x > 0) {
            //     dir = Vector3.right;
            // }
            // else if (dir.x < 0) {
            //     dir = Vector3.left;
            // }
            // GameLayerController.Instance.PlayerController. character.SetDirection(dir);

            speed = 15f;
            penetrationCount = 0;
        }


        private void RecoveryArrow() {
            // Instantiate(destroyEffect, transform.position, Quaternion.identity);
            // Destroy(gameObject);
            gameObject.RecycleToPool();
        }
    }

}