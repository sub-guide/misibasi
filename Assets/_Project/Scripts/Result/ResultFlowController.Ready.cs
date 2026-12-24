using System.Collections;
using UnityEngine;

namespace MiniParty.Result
{
    public sealed partial class ResultFlowController
    {
        IEnumerator CoReadyPhase()
        {
            _phase = ResultPhase.Ready;

            Debug.Log("[ResultFlowController] Ready: 운영자 Enter 로 메인 복귀.");

            while (_running && _phase == ResultPhase.Ready)
            {
                if (_operatorInput.Confirm)
                {
                    yield return CoExitToMainMenu();
                    yield break;
                }

                yield return null;
            }
        }
    }
}
