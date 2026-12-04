using UnityEngine;

public class Manager : MonoBehaviour
{
    public static bool freeze = false;

    public static int enemiesLeft;

    private void Start()
    {
        enemiesLeft = 65;
    }

    private void Update()
    {
        Debug.Log(enemiesLeft);
    }
}
