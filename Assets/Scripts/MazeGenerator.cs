using UnityEngine;

public class MazeGenerator : MonoBehaviour
{
    public int width = 10;
    public int height = 10;

    public GameObject floorPrefab;
    public GameObject wallPrefab;
    public GameObject coinPrefab;

    void Start()
    {
        GenerateMaze();
    }

    void GenerateMaze()
    {
        for (int x = 0; x < width; x++)
        {
            for (int z = 0; z < height; z++)
            {
                // Crear piso
                Vector3 floorPosition = new Vector3(x * 4, 0, z * 4);
                Instantiate(floorPrefab, floorPosition, Quaternion.identity);

                // Crear paredes aleatorias
                if (Random.value > 0.7f)
                {
                    Vector3 wallPosition = new Vector3(x * 4, 1, z * 4);
                    Instantiate(wallPrefab, wallPosition, Quaternion.identity);
                }

                // Crear monedas aleatorias
                if (Random.value > 0.85f)
                {
                    Vector3 coinPosition = new Vector3(x * 4, 1, z * 4);
                    Instantiate(coinPrefab, coinPosition, Quaternion.identity);
                }
            }
        }
    }
}