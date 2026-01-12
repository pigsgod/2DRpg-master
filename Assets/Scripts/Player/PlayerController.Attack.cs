using Assets.HeroEditor4D.Common.Scripts.Enums;
using Enemy;
using QFramework;
using UnityEngine;
using XiaoBei.Entity.Player;

namespace XiaoBei {

    public partial class PlayerController {


        //当前攻击次数
        private long currentAttackCount;

        /// <summary>
        ///     射击攻击  弓箭 / 手枪
        /// </summary>
        private void ShotAttack() {
            int projectilesNumber = PlayerAttributesData.GetPlayerAttribute(AttributeTermsEnum.ProjectilesNumber).value;
            Sprite projectilesSprite = null;
            //子弹初始发射位置
            Vector3 projectileStartPos = Vector3.zero;
            //如果当前携带的武器是弓箭 则使用弓箭攻击
            if (character.WeaponType == WeaponType.Bow) {
                projectilesSprite = character.Active.BowRenderers.FindLast(e => e.name.Equals("Arrow")).sprite;
                projectileStartPos = character.Active.AnchorBow.transform.position;
            }

            //如果是手枪 
            if (character.WeaponType == WeaponType.Firearm1H) {
                projectilesSprite = character.Active.Firearm1HSprites.FindLast(e => e.name.Equals("Bullet"));
                projectileStartPos = character.Active.AnchorFireMuzzle.transform.position;
            }


            if (character.WeaponType == WeaponType.Firearm2H) {
                projectilesSprite = character.Active.Firearm2HSprites.FindLast(e => e.name.Equals("Bullet"));
                projectileStartPos = character.Active.AnchorFireMuzzle.transform.position;
            }

            if (projectilesSprite.IsNull()) {
                LogTools.LogError("当前武器没有弹药");
                return;
            }


            // 从角色朝向 发射弓箭 
            Vector3 characterDirection = character.Direction;
            // LogTools.LogGreen("当前角色朝向" + characterDirection);
            ObjectPoolManager.Instance.GetGameObjectByType<Projectiles>().Self(e => {
                Projectiles projectiles = e.GetComponent<Projectiles>();
                projectiles.SetSprite(projectilesSprite);
                e.Position(projectileStartPos);
                // BaseEnemy targetEnemy = GameLayerController.Instance.TargetEnemy;
                Vector3 dir = characterDirection;
                projectiles.SetDirection(dir.normalized);
                e.Rotation(Quaternion.Euler(0, 0, Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg));
                int middleIndex = Mathf.CeilToInt(projectilesNumber / 2f);
                for (int i = 1; i <= projectilesNumber; i++)
                    if (i != middleIndex) {
                        GameObject arrowObject = ObjectPoolManager.Instance.GetGameObjectByType<Projectiles>().gameObject;
                        Projectiles additionalProjectiles = arrowObject.GetComponent<Projectiles>();
                        additionalProjectiles.SetSprite(projectilesSprite);
                        additionalProjectiles.SetDirection(dir.normalized);

                        float angle = projectilesSpreadAngle * (i - middleIndex);
                        Vector3 additionalDir = Quaternion.Euler(0, 0, angle) * dir;
                        additionalProjectiles.SetDirection(additionalDir.normalized);

                        arrowObject.Position(e.transform.position);
                        arrowObject.Rotation(Quaternion.Euler(0, 0, Mathf.Atan2(additionalDir.y, additionalDir.x) * Mathf.Rad2Deg));
                    }
            });


            //自动 瞄准敌人 释放弓箭
            // ObjectPoolManager.Instance.GetGameObjectByType<Projectiles>().Self(e => {
            //     Projectiles projectiles = e.GetComponent<Projectiles>();
            //     projectiles.SetSprite(projectilesSprite);
            //     e.Position(character.Active.AnchorBow.transform.position);
            //     BaseEnemy targetEnemy = GameLayerController.Instance.TargetEnemy;
            //     if (targetEnemy != null) {
            //         Vector3 dir = targetEnemy.centre.transform.position - e.transform.position;
            //         projectiles.SetDirection(dir.normalized);
            //         e.Rotation(Quaternion.Euler(0, 0, Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg));
            //         int middleIndex = Mathf.CeilToInt(projectilesNumber / 2f);
            //         for (int i = 1; i <= projectilesNumber; i++) {
            //             if (i != middleIndex) {
            //                 GameObject arrowObject = ObjectPoolManager.Instance.GetGameObjectByType<Projectiles>().gameObject;
            //                 arrowObject.Parent(Bullets);
            //                 Projectiles additionalProjectiles = arrowObject.GetComponent<Projectiles>();
            //                 additionalProjectiles.SetSprite(projectilesSprite);
            //                 additionalProjectiles.SetDirection(dir.normalized);
            //
            //                 float angle = projectilesSpreadAngle * (i - middleIndex);
            //                 Vector3 additionalDir = Quaternion.Euler(0, 0, angle) * dir;
            //                 additionalProjectiles.SetDirection(additionalDir.normalized);
            //
            //                 arrowObject.Position(e.transform.position);
            //                 arrowObject.Rotation(Quaternion.Euler(0, 0, Mathf.Atan2(additionalDir.y, additionalDir.x) * Mathf.Rad2Deg));
            //             }
            //         }
            //     }
            // });


            // ReleaseArrows();
        }

        /// <summary>
        ///     枪攻击
        /// </summary>
        private void PairedAttack() {
            // Character.Active.SecondaryWeapon
            // Character.Active.SecondaryWeaponRenderer.
        }


        /// <summary>
        /// 近战武器攻击
        /// </summary>
        private void SlashAttack() {
            // 定义碰撞盒的尺寸
            Vector2 slashBoxSize = new(2, 2);
            // 定义碰撞盒的旋转角度
            float slashBoxRotation = 0f;
            // 计算碰撞盒的中心点位置
            Vector3 slashBoxCenter = transform.position + (Vector3)character.Direction + new Vector3(0, 1f, 0);
            // 在玩家面前创造一个碰撞盒
            Collider2D[] boxColliders = Physics2D.OverlapBoxAll(slashBoxCenter, slashBoxSize, slashBoxRotation);
            if (boxColliders.IsNotNullAndEmpty()) {
                boxColliders.ForEach(e => {
                    // if (e.IsEnemyByTag() &&  e.name.Equals("HitBox")) {
                    if (e.IsEnemyByTag() == true) {
                        if (e.transform.TryGetComponent(out IEnemy enemy)) {
                            (int damage, bool isCrit) = PlayerAttributesData.GetPhysicalDamage();
                            enemy.TakeDamage(damage, isCrit);
                        }
                    }
                });
            }

            // 画出 overlapBox 方便调试
            DebugDrawOverlapBox(slashBoxCenter, slashBoxSize, slashBoxRotation, Color.red, 0.1f);
        }


        /// <summary>
        /// 用于绘制碰撞盒的辅助方法
        /// </summary>
        /// <param name="center"></param>
        /// <param name="size"></param>
        /// <param name="angle"></param>
        /// <param name="color"></param>
        /// <param name="duration"></param>
        private void DebugDrawOverlapBox(Vector3 center, Vector2 size, float angle, Color color, float duration) {
            // 计算碰撞盒的四个顶点
            Vector2 topLeft = center + Quaternion.Euler(0, 0, angle) * new Vector3(-size.x / 2, size.y / 2);
            Vector2 topRight = center + Quaternion.Euler(0, 0, angle) * new Vector3(size.x / 2, size.y / 2);
            Vector2 bottomRight = center + Quaternion.Euler(0, 0, angle) * new Vector3(size.x / 2, -size.y / 2);
            Vector2 bottomLeft = center + Quaternion.Euler(0, 0, angle) * new Vector3(-size.x / 2, -size.y / 2);

            // 绘制碰撞盒的四条边
            Debug.DrawLine(topLeft, topRight, color, duration);
            Debug.DrawLine(topRight, bottomRight, color, duration);
            Debug.DrawLine(bottomRight, bottomLeft, color, duration);
            Debug.DrawLine(bottomLeft, topLeft, color, duration);
        }

    }


}