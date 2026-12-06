using UnityEngine;
using TMPro;

public class PerformanceDebugger : MonoBehaviour
{
    // Reference to the TextMeshProUGUI components for displaying FPS, memory, and physics step time
    public TMP_Text fpsText;              // TMP Text for displaying FPS
    public TMP_Text memoryText;           // TMP Text for displaying memory usage
    public TMP_Text physicsText;          // TMP Text for displaying physics step time
    public float updateInterval = 1.0f;   // Time interval to update the stats (in seconds)

    private float deltaTime = 0.0f;       // Time per frame (for FPS calculation)
    private float lastTime = 0.0f;        // Last time the stats were updated
    private int frameCount = 0;           // Counter to calculate FPS
    private float physicsStepTime = 0.0f; // Time taken for each physics step

    void Update()
    {
        // Update the FPS calculation based on the delta time between frames
        deltaTime += (Time.unscaledDeltaTime - deltaTime) * 0.1f;
        frameCount++;

        // Update the stats once per second (or based on the custom interval)
        if (Time.time - lastTime >= updateInterval)
        {
            // Calculate and display FPS
            float fps = frameCount / (Time.time - lastTime);
            fpsText.text = "FPS: " + Mathf.Ceil(fps).ToString();

            // Calculate and display memory usage (in MB)
            float memoryUsage = System.GC.GetTotalMemory(false) / 1024f / 1024f; // in MB
            memoryText.text = "Memory: " + memoryUsage.ToString("F2") + " MB";

            // Calculate and display physics step time (using Time.fixedDeltaTime)
            physicsStepTime = Time.fixedDeltaTime * Time.timeScale; // physics step time
            physicsText.text = "Physics Step Time: " + physicsStepTime.ToString("F6") + "s";

            // Reset counters for the next update cycle
            lastTime = Time.time;
            frameCount = 0;
        }
    }
}
