using System.Linq;
using Assets.HeroEditor4D.Common.Scripts.CharacterScripts;
using Assets.HeroEditor4D.Common.Scripts.Data;
using Assets.HeroEditor4D.Common.Scripts.Enums;
using DG.Tweening;
using QFramework;
using UnityEngine;

namespace XiaoBei {

    public partial class PlayerController {

        public Character4D character;

        private bool _moving;

        private Rigidbody2D rigidbodyCharacter;


        /// <summary>
        /// 当前正在按压的方向
        /// 如果没有按下任何方向则为Vector2.zero
        /// </summary>
        private Vector2 currentPressDirection;


        /// <summary>
        /// 玩家控制流程
        /// </summary>
        private void UpdatePlayerControls() {
            SetDirection();
            Move();
            UpdateCharacterMove();
        }

        /// <summary>
        /// 更新角色移动
        /// </summary>
        public void UpdateCharacterMove() {
            if (!rigidbodyCharacter) {
                rigidbodyCharacter = GetComponent<Rigidbody2D>();
            }
            rigidbodyCharacter.velocity = currentPressDirection * PlayerAttributesData.GetPlayerAttribute(AttributeTermsEnum.MoveSpeed).value / 20f;
        }

        /// <summary>
        ///     初始化玩家方向
        /// </summary>
        private void InitPlayerDirection() {
            character.SetDirection(Vector2.right);
        }

        /// <summary>
        ///     设置玩家方向
        /// </summary>
        private void SetDirection() {
            Vector2 direction;

            if (Input.GetKeyDown(KeyCode.A)) {
                direction = Vector2.left;
            } else if (Input.GetKeyDown(KeyCode.D)) {
                direction = Vector2.right;
            } else if (Input.GetKeyDown(KeyCode.W)) {
                direction = Vector2.up;
            } else if (Input.GetKeyDown(KeyCode.S)) {
                direction = Vector2.down;
            } else {
                return;
            }


            if (direction.x == -1 && direction.y == -1) {
                direction = Vector2.left;
            }

            if (direction.x == 1 && direction.y == -1) {
                direction = Vector2.right;
            }

            if (direction.x == -1 && direction.y == 1) {
                direction = Vector2.left;
            }

            if (direction.x == 1 && direction.y == 1) {
                direction = Vector2.right;
            }

            character.SetDirection(direction);
        }


        /// <summary>
        ///     移动
        /// </summary>
        private void Move() {

            Vector2 direction = Vector2.zero;

            if (Input.GetKey(KeyCode.A)) {
                direction += Vector2.left;
            }

            if (Input.GetKey(KeyCode.D)) {
                direction += Vector2.right;
            }

            if (Input.GetKey(KeyCode.W)) {
                direction += Vector2.up;
            }

            if (Input.GetKey(KeyCode.S)) {
                direction += Vector2.down;
            }

            currentPressDirection = direction;

            if (direction == Vector2.zero) {
                if (_moving) {
                    character.AnimationManager.SetState(CharacterState.Idle);
                    _moving = false;
                }
            } else {
                _moving = true;
                if (direction.x == -1 && direction.y == -1) {
                    direction = Vector2.left;
                }

                if (direction.x == 1 && direction.y == -1) {
                    direction = Vector2.right;
                }

                if (direction.x == -1 && direction.y == 1) {
                    direction = Vector2.left;
                }

                if (direction.x == 1 && direction.y == 1) {
                    direction = Vector2.right;
                }

                if (!isJump) {
                    character.AnimationManager.SetState(CharacterState.Run);
                }

                character.SetDirection(direction);
            }
        }


        private void Actions() {
            if (Input.GetKey(KeyCode.Alpha1)) {
                if (character.AnimationManager.IsAction) return;
                currentAttackCount++;
                // LogTools.LogGreen("currentAttackCount: " + currentAttackCount);
                switch (character.WeaponType) {
                    case WeaponType.Melee1H:
                        //如果是近战攻击 则每三次攻击 播放另外一个攻击动画
                        if (currentAttackCount % 3 == 0) {
                            character.AnimationManager.Jab();
                        } else {
                            character.AnimationManager.Slash(false);
                        }

                        break;
                    case WeaponType.Melee2H:
                        // case WeaponType.Paired:
                        character.AnimationManager.Slash(true);
                        break;
                    case WeaponType.Bow:
                        character.AnimationManager.ShotBow();
                        break;
                    case WeaponType.Crossbow:
                        character.AnimationManager.CrossbowShot();
                        break;


                    // case WeaponType.Crossbow:
                    //     character.AnimationManager.CrossbowShot();
                    //     break;
                    case WeaponType.Firearm1H:
                    case WeaponType.Firearm2H: {
                        character.AnimationManager.Fire();

                        if (character.Parts[0].PrimaryWeapon != null) {
                            ItemSprite firearm = character.SpriteCollection.Firearm1H.SingleOrDefault(i => i.Sprites.Contains(character.Parts[0].PrimaryWeapon))
                                                 ?? character.SpriteCollection.Firearm2H.SingleOrDefault(i => i.Sprites.Contains(character.Parts[0].PrimaryWeapon));

                            if (firearm != null) {
                                // LogTools.LogGreen("FirearmFx.CreateFireMuzzle");
                                // FirearmFx.CreateFireMuzzle(firearm.Name, firearm.Collection);
                            }
                        }

                        break;
                    }
                    case WeaponType.Paired:
                        character.AnimationManager.SecondaryShot();
                        break;

                }
            } else if (Input.GetKeyDown(KeyCode.J)) {
                character.AnimationManager.Jab();
            } else if (Input.GetKey(KeyCode.F)) {
                if (character.AnimationManager.IsAction) return;

                switch (character.WeaponType) {
                    case WeaponType.Crossbow:
                        character.AnimationManager.CrossbowShot();
                        break;
                    case WeaponType.Firearm1H:
                    case WeaponType.Firearm2H: {
                        character.AnimationManager.Fire();

                        if (character.Parts[0].PrimaryWeapon != null) {
                            ItemSprite firearm = character.SpriteCollection.Firearm1H.SingleOrDefault(i => i.Sprites.Contains(character.Parts[0].PrimaryWeapon))
                                                 ?? character.SpriteCollection.Firearm2H.SingleOrDefault(i => i.Sprites.Contains(character.Parts[0].PrimaryWeapon));

                            if (firearm != null) {
                                LogTools.LogGreen("FirearmFx.CreateFireMuzzle");
                                // FirearmFx.CreateFireMuzzle(firearm.Name, firearm.Collection);
                            }
                        }

                        break;
                    }
                    case WeaponType.Paired:
                        character.AnimationManager.SecondaryShot();
                        break;
                }
            }
        }


        private void ChangeState() {
            if (Input.GetKeyDown(KeyCode.Z)) {
                character.Randomize();
            }

            if (Input.GetKeyDown(KeyCode.I)) {
                character.AnimationManager.SetState(CharacterState.Idle);
            }

            if (Input.GetKeyDown(KeyCode.E)) {
                character.AnimationManager.SetState(CharacterState.Ready);
            }

            if (Input.GetKeyDown(KeyCode.W)) {
                character.AnimationManager.SetState(CharacterState.Walk);
            }

            if (Input.GetKeyDown(KeyCode.R)) {
                character.AnimationManager.SetState(CharacterState.Run);
            }

            if (Input.GetKeyDown(KeyCode.U)) {
                character.AnimationManager.SetState(CharacterState.Jump);
                Jump();
            }

            if (Input.GetKeyDown(KeyCode.C)) {
                character.AnimationManager.SetState(CharacterState.Climb);
            }

            if (Input.GetKeyDown(KeyCode.Alpha0)) {
                character.AnimationManager.Die();
            }

            if (Input.GetKeyDown(KeyCode.H)) {
                character.AnimationManager.Hit();
            }

            if (Input.GetKeyDown(KeyCode.B)) {
                character.AnimationManager.SetState(CharacterState.ShieldBlock);
            } else if (Input.GetKeyUp(KeyCode.B)) {
                character.AnimationManager.SetState(CharacterState.Idle);
            }

            //skill

            // if (Input.GetKeyDown(KeyCode.Alpha1)) {
            //     UseSkill(1, transform.position);
            // }
            //
            // if (Input.GetKeyDown(KeyCode.Alpha2)) {
            //     UseSkill(2, transform.position);
            // }
            // if (Input.GetKeyDown(KeyCode.Alpha3)) {
            //     UseSkill(3, transform.position);
            // }
            // if (Input.GetKeyDown(KeyCode.Alpha4)) {
            //     UseSkill(4, transform.position);
            // }
        }

        /// <summary>
        /// 跳跃
        /// </summary>
        private void Jump() {
            //如果在跳跃中直接返回
            if (isJump) {
                return;
            }

            character.AnimationManager.SetState(CharacterState.Idle);
            isJump = true;
            transform.DOJump(transform.position, 3, 1, 1).OnComplete(() => { isJump = false; });
        }

        /// <summary>
        ///    是否在跳跃中 true 在跳跃中 false 不在跳跃中
        /// </summary>
        private bool isJump = false;
    }


}