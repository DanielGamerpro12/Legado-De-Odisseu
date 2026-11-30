using UnityEngine;

public class VelocidadeJogo: MonoBehaviour
{
    private float[] speeds = { 1f, 2f};
    private int currentSpeed = 0;

    public void ChangeSpeed()
    {
        currentSpeed++;

        if (currentSpeed >= speeds.Length)
            currentSpeed = 0;

        Time.timeScale = speeds[currentSpeed];
    }
}