using System;
using System.Collections;
using System.Collections.Generic;
using Spine;
using Spine.Unity;
using UnityEngine;

public class SpineTools {

    public static void SetScale(SkeletonGraphic sg, float scale) {
        SetScale(sg, scale, scale);
    }


    /// <summary>
    /// 显示卡槽
    /// </summary>
    /// <param name="sg"></param>
    /// <param name="slotName"></param>
    public static void ShowSlotByName(SkeletonGraphic sg, string slotName) {
        Slot slot = sg.Skeleton.FindSlot(slotName);
        if (slot != null) {
            slot.SetColor(Color.white);
        }
    }

    /// <summary>
    /// 隐藏卡槽
    /// </summary>
    /// <param name="sg"></param>
    /// <param name="slotName"></param>
    public static void HideSlotByName(SkeletonGraphic sg, string slotName) {
        Slot slot = sg.Skeleton.FindSlot(slotName);
        if (slot != null) {
            slot.SetColor(Color.clear);
        }
    }

    /// <summary>
    /// 设置骨骼动画的缩放大小
    /// </summary>
    /// <param name="sg">骨架对象</param>
    /// <param name="scaleX">缩放X</param>
    /// <param name="scaleY">缩放Y</param>
    public static void SetScale(SkeletonGraphic sg, float scaleX, float scaleY) {
        if (sg != null) {
            sg.Skeleton.ScaleX = scaleX;
            sg.Skeleton.ScaleY = scaleY;
        }
    }

    /// <summary>
    /// 播放动画
    /// </summary>
    /// <param name="sg">骨架对象</param>
    /// <param name="skinName">皮肤名称</param>
    /// <param name="isLoop">是否循环 true循环 false不循环</param>
    public static void PlayAnimation(SkeletonGraphic sg, string skinName, bool isLoop) {
        if (sg != null) {
            sg.AnimationState.SetAnimation(0, skinName, isLoop);
        }
    }

    /// <summary>
    /// 停止播放动画
    /// </summary>
    /// <param name="sg">骨架对象</param>
    public static void StopAnimation(SkeletonGraphic sg) {
        if (sg != null) {
            sg.AnimationState.ClearTrack(0);
        }
    }

    /// <summary>
    /// 设置皮肤
    /// </summary>
    /// <param name="sg">骨架</param>
    /// <param name="skinName">皮肤名称</param>
    public static void SetSkin(SkeletonGraphic sg, string skinName) {
        if (sg != null) {
            //从新设置 Spine_Box 的shader 防止丢失
            Shader shader = Shader.Find("Spine/SkeletonGraphic");
            sg.material.shader = shader;
            sg.Skeleton.SetSkin(skinName);
        }
    }

    /// <summary>
    /// 注册spine事件
    /// </summary>
    /// <param name="sg"></param>
    /// <param name="eventName"></param>
    /// <param name="action"></param>
    public static void RegisterSpineEvent(IAnimationStateComponent sg, Action<Spine.Event> action) {
        if (sg != null) {
            sg.AnimationState.Event += delegate(TrackEntry trackEntry, Spine.Event e) {
                action(e);
                // if (e.Data.Name == eventName) {
                //     action(e);
                // }
            };
        }
    }


    /// <summary>
    /// 注册spine动画结束事件
    /// </summary>
    /// <param name="skeletonAnimation"></param>
    /// <param name="action"></param>
    public static void RegisterSpineAnimationEndEvent(SkeletonAnimation skeletonAnimation, Action<object> action) {
        if (skeletonAnimation != null) {
            skeletonAnimation.AnimationState.Complete += delegate(TrackEntry trackEntry) { action(trackEntry); };
        }
    }

    /// <summary>
    /// 注册Spine动画开始事件
    /// </summary>
    /// <param name="skeletonAnimation"></param>
    /// <param name="action"></param>
    public static void RegisterSpineAnimationStartEvent(SkeletonAnimation skeletonAnimation, Action<object> action) {
        if (skeletonAnimation != null) {
            skeletonAnimation.AnimationState.Start += delegate(TrackEntry trackEntry) { action(trackEntry); };
        }
    }
}