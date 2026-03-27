using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Board : MonoBehaviour
{
    public int width;
    public int height;
    public GameObject tilePrefab;
    public GameObject[] fruits;
    private GameObject[,] allTiles;
    public Tile firstSelectedTile;
    public Tile secondSelectedTile;

    void Start()
    {
        allTiles = new GameObject[width, height];
        Setup();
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

                GameObject tile = Instantiate(fruits[fruitToUse], new Vector3(i, j, 0), Quaternion.identity);
                tile.transform.parent = this.transform;
                tile.name = "( " + i + ", " + j + " )";
                allTiles[i, j] = tile;

                Tile tileScript = tile.GetComponent<Tile>();
                if (tileScript != null)
                {
                    tileScript.column = i;
                    tileScript.row = j;
                }
            }
        }
    }

    private bool MatchesAt(int column, int row, GameObject piece)
    {
        if (column > 1)
        {
            if (allTiles[column - 1, row].tag == piece.tag && allTiles[column - 2, row].tag == piece.tag)
            {
                return true;
            }
        }
        if (row > 1)
        {
            if (allTiles[column, row - 1].tag == piece.tag && allTiles[column, row - 2].tag == piece.tag)
            {
                return true;
            }
        }
        return false;
    }

    public void DestroyMatches()
    {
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
                    Vector2 tempPosition = new Vector2(i, j + 5); // Spawn above
                    int fruitToUse = Random.Range(0, fruits.Length);
                    GameObject piece = Instantiate(fruits[fruitToUse], tempPosition, Quaternion.identity);
                    allTiles[i, j] = piece;
                    piece.GetComponent<Tile>().column = i;
                    piece.GetComponent<Tile>().row = j;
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
    }

    private bool AllMatchesFound()
    {
        bool foundMatch = false;
        MatchFinder findMatches = FindObjectOfType<MatchFinder>();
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
                        foundMatch = true;
                    }
                }
            }
        }
        return foundMatch;
    }
}
