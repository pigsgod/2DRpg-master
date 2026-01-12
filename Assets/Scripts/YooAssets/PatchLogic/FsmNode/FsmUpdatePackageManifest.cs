using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniFramework.Machine;
using YooAsset;

/// <summary>
/// 更新资源清单
/// </summary>
public class FsmUpdatePackageManifest : IStateNode {
    private StateMachine _machine;

    void IStateNode.OnCreate(StateMachine machine) {
        _machine = machine;
    }

    void IStateNode.OnEnter() {
        PatchEventDefine.PatchStatesChange.SendEventMessage("更新资源清单！");
        GameManager.Instance.StartCoroutine(UpdateManifest());
    }

    void IStateNode.OnUpdate() { }
    void IStateNode.OnExit() { }

    private IEnumerator UpdateManifest() {
        yield return new WaitForSecondsRealtime(0.01f);

        string packageName = (string)_machine.GetBlackboardValue("PackageName");
        string packageVersion = (string)_machine.GetBlackboardValue("PackageVersion");
        ResourcePackage package = YooAssets.GetPackage(packageName);
        bool savePackageVersion = true;
        UpdatePackageManifestOperation operation = package.UpdatePackageManifestAsync(packageVersion, savePackageVersion);
        yield return operation;

        if (operation.Status != EOperationStatus.Succeed) {
            Debug.LogWarning(operation.Error);
            PatchEventDefine.PatchManifestUpdateFailed.SendEventMessage();
            yield break;
        } else {
            _machine.ChangeState<FsmCreatePackageDownloader>();
        }
    }
}