using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniFramework.Machine;
using YooAsset;

/// <summary>
/// 更新资源版本号
/// </summary>
internal class FsmUpdatePackageVersion : IStateNode {
    private StateMachine _machine;

    void IStateNode.OnCreate(StateMachine machine) {
        _machine = machine;
    }

    void IStateNode.OnEnter() {
        PatchEventDefine.PatchStatesChange.SendEventMessage("获取最新的资源版本 !");
        GameManager.Instance.StartCoroutine(UpdatePackageVersion());
    }

    void IStateNode.OnUpdate() { }
    void IStateNode.OnExit() { }

    private IEnumerator UpdatePackageVersion() {
        yield return new WaitForSecondsRealtime(0.01f);

        string packageName = (string)_machine.GetBlackboardValue("PackageName");
        ResourcePackage package = YooAssets.GetPackage(packageName);
        UpdatePackageVersionOperation operation = package.UpdatePackageVersionAsync();
        yield return operation;

        if (operation.Status != EOperationStatus.Succeed) {
            Debug.LogWarning(operation.Error);
            PatchEventDefine.PackageVersionUpdateFailed.SendEventMessage();
        } else {
            _machine.SetBlackboardValue("PackageVersion", operation.PackageVersion);
            _machine.ChangeState<FsmUpdatePackageManifest>();
        }
    }
}