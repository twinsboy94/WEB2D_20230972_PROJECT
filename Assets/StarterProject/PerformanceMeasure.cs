using UnityEngine;
using Unity.Profiling;
using System.Collections.Generic;
using System.Linq;

#if UNITY_EDITOR
using UnityEditor;
#endif

public class PerformanceMeasure : MonoBehaviour
{
    ProfilerRecorder drawCalls;
    ProfilerRecorder setPass;
    ProfilerRecorder triangles;
    ProfilerRecorder vertices;

    List<long> drawList = new List<long>();
    List<long> passList = new List<long>();
    List<long> trisList = new List<long>();
    List<long> vertsList = new List<long>();

    float elapsed = 0f;
    float nextSample = 0.5f;
    int frameCount = 0;
    bool finished = false;

    void OnEnable()
    {
        drawCalls = ProfilerRecorder.StartNew(
            ProfilerCategory.Render, "Draw Calls Count");

        setPass = ProfilerRecorder.StartNew(
            ProfilerCategory.Render, "SetPass Calls Count");

        triangles = ProfilerRecorder.StartNew(
            ProfilerCategory.Render, "Triangles Count");

        vertices = ProfilerRecorder.StartNew(
            ProfilerCategory.Render, "Vertices Count");

        elapsed = 0f;
        nextSample = 0.5f;
        frameCount = 0;
        finished = false;

        drawList.Clear();
        passList.Clear();
        trisList.Clear();
        vertsList.Clear();
    }

    void Update()
    {
        if (finished)
            return;

        elapsed += Time.unscaledDeltaTime;
        frameCount++;

        if (elapsed >= nextSample)
        {
            if (!setPass.Valid ||
                !triangles.Valid ||
                !vertices.Valid)
            {
                Debug.LogError("측정 카운터를 사용할 수 없습니다.");
                finished = true;
                return;
            }

            // DrawCalls 측정
#if UNITY_EDITOR
            drawList.Add(UnityStats.drawCalls);
#else
            drawList.Add(drawCalls.LastValue);
#endif

            // 나머지 렌더링 수치 측정
            passList.Add(setPass.LastValue);
            trisList.Add(triangles.LastValue);
            vertsList.Add(vertices.LastValue);

            nextSample += 0.5f;
        }

        // 11초 후 측정 종료
        if (elapsed >= 11f && drawList.Count > 0)
        {
            finished = true;

            float averageFPS = frameCount / elapsed;

            Debug.Log(
                "===== 성능 측정 완료 =====\n" +
                $"측정 시간: {elapsed:F2}초\n" +
                $"측정 횟수: {drawList.Count}\n" +
                $"DrawCalls: {drawList.Average():F2}\n" +
                $"SetPass: {passList.Average():F2}\n" +
                $"Tris: {trisList.Average():F2}\n" +
                $"Verts: {vertsList.Average():F2}\n" +
                $"FPS: {averageFPS:F2}"
            );

            if (drawList.All(value => value == 0))
            {
                Debug.LogWarning(
                    "DrawCalls가 모두 0으로 측정되었습니다. " +
                    "Game View의 Stats 수치를 확인하세요."
                );
            }
        }
    }

    void OnDisable()
    {
        drawCalls.Dispose();
        setPass.Dispose();
        triangles.Dispose();
        vertices.Dispose();
    }
}