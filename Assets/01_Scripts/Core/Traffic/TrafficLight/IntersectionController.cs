using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class IntersectionController : MonoBehaviour
{
    [Header("Cấu hình Thời gian")]
    public float greenTime = 5f;
    public float yellowTime = 2f;

    [Header("Nhóm Đèn A (Ví dụ: Dọc)")]
    public List<TrafficLightController> groupA;

    [Header("Nhóm Đèn B (Ví dụ: Ngang)")]
    public List<TrafficLightController> groupB;

    void Start()
    {
        StartCoroutine(IntersectionCycle());
    }

    IEnumerator IntersectionCycle()
    {
        while (true)
        {
            // --- GIAI ĐOẠN 1: A XANH - B ĐỎ ---
            SetLights(groupA, TrafficLightController.LightState.Green);
            SetLights(groupB, TrafficLightController.LightState.Red);
            yield return new WaitForSeconds(greenTime);

            // --- GIAI ĐOẠN 2: A VÀNG - B ĐỎ ---
            SetLights(groupA, TrafficLightController.LightState.Yellow);
            SetLights(groupB, TrafficLightController.LightState.Red); // B vẫn đỏ chờ A đi nốt
            yield return new WaitForSeconds(yellowTime);

            // --- GIAI ĐOẠN 3: A ĐỎ - B XANH ---
            SetLights(groupA, TrafficLightController.LightState.Red);
            SetLights(groupB, TrafficLightController.LightState.Green);
            yield return new WaitForSeconds(greenTime);

            // --- GIAI ĐOẠN 4: A ĐỎ - B VÀNG ---
            SetLights(groupA, TrafficLightController.LightState.Red);
            SetLights(groupB, TrafficLightController.LightState.Yellow);
            yield return new WaitForSeconds(yellowTime);
        }
    }

    // Hàm tiện ích để set màu cho cả một danh sách đèn cùng lúc
    void SetLights(List<TrafficLightController> lights, TrafficLightController.LightState state)
    {
        foreach (var light in lights)
        {
            if(light != null) light.SetState(state);
        }
    }
}