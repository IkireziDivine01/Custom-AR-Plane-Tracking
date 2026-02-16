using UnityEngine;

public class ColorChanger : MonoBehaviour
{
    public GameObject spawnedObject;

    public void SetColorRed()
    {
        ChangeColor(Color.red);
    }

    public void SetColorBlue()
    {
        ChangeColor(Color.blue);
    }

    public void SetColorGreen()
    {
        ChangeColor(Color.green);
    }

    public void SetColorYellow()
    {
        ChangeColor(Color.yellow);
    }

    void ChangeColor(Color color)
    {
        if (spawnedObject != null)
        {
            Renderer renderer = spawnedObject.GetComponent<Renderer>();
            renderer.material.color = color;
        }
    }
}
