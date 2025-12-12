using Unity.VisualScripting;
using UnityEngine;

public class CheckPoint : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            // チェックポイント変更
            PlayerFallReset.Instance.SetCheckPoint(transform);
            Debug.Log("チェックポイント変更");
        }
    }
}
