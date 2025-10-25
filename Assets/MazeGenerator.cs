using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MazeGenerator : MonoBehaviour
{
    public int width = 31;
    public int height = 31;
    public GameObject wallPrefab;
    public GameObject floorPrefab;
    public GameObject exitPrefab;
    public GameObject player;

    private int[,] grid;
    private Stack<Vector2Int> stack;
    private System.Random rand = new System.Random();

    private Vector2Int[] directions = new Vector2Int[]
    {
        new Vector2Int(0, 1),
        new Vector2Int(1, 0),
        new Vector2Int(0, -1),
        new Vector2Int(-1, 0)
    };

    void Start()
    {
        int maxAttempts = 20; // 🔥 Limite d'essais pour éviter la boucle infinie
        int attempts = 0;
        bool solvable = false;

        while (!solvable && attempts < maxAttempts)
        {
            GenerateMaze();
            solvable = IsMazeSolvable();
            attempts++;
        }

        if (solvable)
        {
            Debug.Log("Labyrinthe résoluble !");
        }
        else
        {
            Debug.LogError("Impossible de générer un labyrinthe résoluble après " + maxAttempts + " essais !");
        }
    }

    void GenerateMaze()
    {
        grid = new int[width, height]; // Réinitialisation de la grille
        stack = new Stack<Vector2Int>(); // Réinitialisation de la pile

        // Placer des murs partout
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                grid[x, y] = 2;
            }
        }

        // Démarrer la génération
        Vector2Int startPos = new Vector2Int(1, 1);
        stack.Push(startPos);
        grid[startPos.x, startPos.y] = 1;

        while (stack.Count > 0)
        {
            Vector2Int current = stack.Peek();
            List<Vector2Int> neighbors = GetUnvisitedNeighbors(current);

            if (neighbors.Count > 0)
            {
                Vector2Int next = neighbors[rand.Next(neighbors.Count)];
                RemoveWall(current, next);
                stack.Push(next);
                grid[next.x, next.y] = 1;
            }
            else
            {
                stack.Pop();
            }
        }

        CreateEntranceAndExit();
        RenderMaze();
    }

    List<Vector2Int> GetUnvisitedNeighbors(Vector2Int cell)
    {
        List<Vector2Int> neighbors = new List<Vector2Int>();

        foreach (var dir in directions)
        {
            Vector2Int neighbor = cell + dir * 2;
            if (IsInBounds(neighbor) && grid[neighbor.x, neighbor.y] == 2)
            {
                neighbors.Add(neighbor);
            }
        }

        return neighbors;
    }

    void RemoveWall(Vector2Int a, Vector2Int b)
    {
        Vector2Int wall = (a + b) / 2;
        grid[wall.x, wall.y] = 1;
    }

    void CreateEntranceAndExit()
{
    int entranceX = 1;
    int entranceY = 0;
    grid[entranceX, entranceY] = 1;

    int exitX = width - 2;
    int exitY = height - 1;
    grid[exitX, exitY] = 1;

    Vector3 entrancePosition = new Vector3(entranceX, 0.5f, entranceY);
    Vector3 exitPosition = new Vector3(exitX, 0, exitY);

    // Instancier le sol et la sortie
    Instantiate(floorPrefab, exitPosition, Quaternion.identity);
    Instantiate(exitPrefab, exitPosition, Quaternion.identity);

    // 🔥 Placer le joueur à l'entrée
    if (player != null)
    {
        player.transform.position = entrancePosition;
    
    }
}

    void RenderMaze()
    {
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Vector3 position = new Vector3(x, 0, y);

                if (grid[x, y] == 1)
                {
                    Instantiate(floorPrefab, position, Quaternion.identity);
                }
                else
                {
                    // on surélève le mur pour qu'il parte du sol
                     Vector3 wallPos = new Vector3(x, 0.5f, y); // 0.5f si ton prefab a une hauteur de 1 unité
                    Instantiate(wallPrefab, wallPos, Quaternion.identity);
                }
            }
        }
    }

    bool IsInBounds(Vector2Int pos)
    {
        return pos.x >= 0 && pos.x < width && pos.y >= 0 && pos.y < height;
    }

    bool IsMazeSolvable()
    {
        bool[,] visited = new bool[width, height];
        return DFSCheck(new Vector2Int(1, 0), visited);
    }

    bool DFSCheck(Vector2Int pos, bool[,] visited)
    {
        if (pos.x == width - 2 && pos.y == height - 1) return true;

        visited[pos.x, pos.y] = true;

        foreach (var dir in directions)
        {
            Vector2Int next = pos + dir;
            if (IsInBounds(next) && !visited[next.x, next.y] && grid[next.x, next.y] == 1)
            {
                if (DFSCheck(next, visited))
                {
                    return true;
                }
            }
        }
        return false;
    }
}
