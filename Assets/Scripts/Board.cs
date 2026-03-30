using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Board : MonoBehaviour
{
    public int width;
    public int height;
    public float tileSpacing = 1f;
    public float cameraPadding = 1f;
    public GameObject tilePrefab;
    public GameObject[] fruits;
    public GameObject[,] allTiles;
    public GameState currentState = GameState.MOVE;
    public enum GameState
    {
        WAIT,
        MOVE
    }
    public Tile firstSelectedTile;
    public Tile secondSelectedTile;

    void Start()
    {
        allTiles = new GameObject[width, height];
        Setup();
        RepositionCamera();
    }

    private void Setup()
    {
        for (int i = 0; i < width; i++)
        {
            for (int j = 0; j < height; j++)
            {
                int fruitToUse = Random.Range(0, fruits.Length);
                
                // Prevent starting with a match
                int maxIterations = 0;
                while (MatchesAt(i, j, fruits[fruitToUse]) && maxIterations < 100)
                {
                    fruitToUse = Random.Range(0, fruits.Length);
                    maxIterations++;
                }

                Vector2 tempPosition = CalculatePosition(i, j);
                GameObject tile = Instantiate(fruits[fruitToUse], new Vector3(tempPosition.x, tempPosition.y, 0), Quaternion.identity);
                tile.transform.parent = this.transform;
                tile.name = "( " + i + ", " + j + " )";
                allTiles[i, j] = tile;

                Tile tileScript = tile.GetComponent<Tile>();
                // Set initial data
                if (tileScript != null)
                {
                    tileScript.column = i;
                    tileScript.row = j;
                    tileScript.pieceType = fruits[fruitToUse].name;
                    tileScript.prefab = fruits[fruitToUse];
                }
            }
        }
    }

    public Vector2 CalculatePosition(int col, int row)
    {
        float xOffset = (width - 1) * tileSpacing / 2.0f;
        float yOffset = (height - 1) * tileSpacing / 2.0f;
        float xPos = transform.position.x + col * tileSpacing - xOffset;
        float yPos = transform.position.y + row * tileSpacing - yOffset;
        return new Vector2(xPos, yPos);
    }

    private void RepositionCamera()
    {
        float boardWidth = (width - 1) * tileSpacing;
        float boardHeight = (height - 1) * tileSpacing;

        float aspectRatio = (float)Screen.width / Screen.height;
        
        float orthoSizeForHeight = (boardHeight / 2.0f) + cameraPadding;
        float orthoSizeForWidth = ((boardWidth / 2.0f) / aspectRatio) + cameraPadding;

        Camera.main.orthographicSize = Mathf.Max(orthoSizeForHeight, orthoSizeForWidth);
        Camera.main.transform.position = new Vector3(transform.position.x, transform.position.y, -10);
    }

    private bool MatchesAt(int column, int row, GameObject piece)
    {
        if (column > 1)
        {
            if (allTiles[column - 1, row] != null && allTiles[column - 2, row] != null)
            {
                // Compare the actual prefab reference for absolute reliability
                if (allTiles[column - 1, row].GetComponent<Tile>().prefab == piece && 
                    allTiles[column - 2, row].GetComponent<Tile>().prefab == piece)
                {
                    return true;
                }
            }
        }
        if (row > 1)
        {
            if (allTiles[column, row - 1] != null && allTiles[column, row - 2] != null)
            {
                if (allTiles[column, row - 1].GetComponent<Tile>().prefab == piece && 
                    allTiles[column, row - 2].GetComponent<Tile>().prefab == piece)
                {
                    return true;
                }
            }
        }
        return false;
    }

    public void DestroyMatches()
    {
        currentState = GameState.WAIT;
        for (int i = 0; i < width; i++)
        {
            for (int j = 0; j < height; j++)
            {
                if (allTiles[i, j] != null)
                {
                    if (allTiles[i, j].GetComponent<Tile>().isMatched)
                    {
                        Destroy(allTiles[i, j]);
                        allTiles[i, j] = null;
                    }
                }
            }
        }
        StartCoroutine(DecreaseRowCo());
    }

    private IEnumerator DecreaseRowCo()
    {
        int nullCount = 0;
        for (int i = 0; i < width; i++)
        {
            for (int j = 0; j < height; j++)
            {
                if (allTiles[i, j] == null)
                {
                    nullCount++;
                }
                else if (nullCount > 0)
                {
                    allTiles[i, j].GetComponent<Tile>().row -= nullCount;
                    allTiles[i, j - nullCount] = allTiles[i, j];
                    allTiles[i, j] = null;
                }
            }
            nullCount = 0;
        }
        yield return new WaitForSeconds(.4f);
        StartCoroutine(FillBoardCo());
    }

    private void RefillBoard()
    {
        for (int i = 0; i < width; i++)
        {
            for (int j = 0; j < height; j++)
            {
                if (allTiles[i, j] == null)
                {
                    Vector2 tempPosition = CalculatePosition(i, j + height); // Spawn above viewport
                    int fruitToUse = Random.Range(0, fruits.Length);
                    GameObject piece = Instantiate(fruits[fruitToUse], tempPosition, Quaternion.identity);
                    piece.transform.parent = this.transform; // Ensure parent is set
                    allTiles[i, j] = piece;
                    piece.GetComponent<Tile>().column = i;
                    piece.GetComponent<Tile>().row = j;
                    piece.GetComponent<Tile>().pieceType = fruits[fruitToUse].name;
                    piece.GetComponent<Tile>().prefab = fruits[fruitToUse];
                }
            }
        }
    }

    private IEnumerator FillBoardCo()
    {
        RefillBoard();
        yield return new WaitForSeconds(.5f);

        while (AllMatchesFound())
        {
            yield return new WaitForSeconds(.5f);
            DestroyMatches();
        }
        yield return new WaitForSeconds(.5f);
        currentState = GameState.MOVE;
    }

    public bool AllMatchesFound()
    {
        MatchFinder findMatches = FindFirstObjectByType<MatchFinder>();
        if (findMatches != null)
        {
            findMatches.FindAllMatches();
            // Check if any tile is marked as matched
            for (int i = 0; i < width; i++)
            {
                for (int j = 0; j < height; j++)
                {
                    if (allTiles[i, j] != null && allTiles[i, j].GetComponent<Tile>().isMatched)
                    {
                        return true;
                    }
                }
            }
        }
        return false;
    }
}
