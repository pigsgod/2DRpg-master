using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using XiaoBei;

public class MapCollisionTrigger : MonoBehaviour {
    private void OnTriggerEnter2D(Collider2D other) {

        if (!other.IsPlayerByTag()) {
            return;
        }

        LogTools.LogGreen("碰撞到地图");
        LogTools.LogGreen(name);
        PolygonCollider2D polygonCollider2D = GetComponent<PolygonCollider2D>();
        GameLayerController.Instance.PlayerController.SetConfiner2D(polygonCollider2D);
    }
}