using System;
using System.Collections;
using UnityEngine;

public class FloorGroop : MonoBehaviour
{
    [Header("床が見えている時間")]
    public float visibleTime = 2f;

    [Header("床が消えてる時間")]
    public float invibleTime = 2f;

    private Renderer[] rends;
    private Collider[] cols;

    void Start()
    {
        // 子オブジェクトのRender、Colliderを全部取得
        rends = GetComponentsInChildren<Renderer>();
        cols = GetComponentsInChildren<Collider>();

        StartCoroutine(Cycle());
    }

    IEnumerator Cycle()
    {
        while (true)
        {
            // 表示
            SetActive(true);
            yield return new WaitForSeconds(visibleTime);

            // 非表示
            SetActive(false);
            yield return new WaitForSeconds(invibleTime);
        }
    }

    private void SetActive(bool isActive)
    {
        foreach (var r in rends)
            r.enabled = isActive; // 見た目ON/OFF

        foreach (var c in cols)
            c.enabled = isActive; // 乗れる・乗れない切り替え
    }
}
