#region

using System;
using System.Collections.Generic;
using Cinemachine;
using QFramework;
using UnityEngine;
using UnityEngine.Serialization;
using XiaoBei.Entity.Player;
using Random = UnityEngine.Random;

#endregion

namespace XiaoBei {

    public partial class PlayerController {

        // [Header("角色摄像机部分")]
        public CinemachineVirtualCamera cinemachineVirtualCamera => GetComponentInChildren<CinemachineVirtualCamera>();

        private CinemachineConfiner2D cinemachineConfiner2D => cinemachineVirtualCamera.GetComponent<CinemachineConfiner2D>();


        private void InitCamera() { }

        public void SetConfiner2D(Collider2D collider2D) {
            cinemachineConfiner2D.m_BoundingShape2D = collider2D;
        }

    }

}