using System;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;
using XiaoBei;

public class BaseSkillSO : ScriptableObject {

    [Header("技能ID")]
    public int skillId;

    [Header("技能名字")]
    public string skillName;

    [Header("技能描述")]
    [TextArea(3, 10)]
    public string skillDescription;

    [Header("技能图标")]
    [PreviewField(100, ObjectFieldAlignment.Left)]
    public Sprite skillIcon;

    [Header("技能预制体")]
    public GameObject skillPrefab;

    [Header("技能等级")]
    public int skillLevel;

    [Header("技能冷却时间")]
    public float skillCoolDownTime;

    [Header("技能持续时间")]
    public float skillDurationTime;

    [Header("技能默认大小")]
    public float skillSize = 1f;

    [Header("技能伤害")]
    public int skillDamage;


}