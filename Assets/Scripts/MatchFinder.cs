using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MatchFinder : MonoBehaviour
{
    private Board board;

    void Start()
    {
        board = FindFirstObjectByType<Board>();
    }

    public void FindAllMatches()
    {
        if (board == null) return;

        // 1. Clear previous matched state
        for (int i = 0; i < board.width; i++)
        {
            for (int j = 0; j < board.height; j++)
            {
                if (board.allTiles[i, j] != null)
                {
                    board.allTiles[i, j].GetComponent<Tile>().isMatched = false;
                }
            }
        }

        // 2. Scan every tile as the origin of a match (check right and up)
        for (int i = 0; i < board.width; i++)
        {
            for (int j = 0; j < board.height; j++)
            {
                GameObject currentDot = board.allTiles[i, j];
                if (currentDot != null)
                {
                    Tile currentTile = currentDot.GetComponent<Tile>();

                    // --- Horizontal Scan (Right 2) ---
                    if (i < board.width - 2)
                    {
                        GameObject rightDot1 = board.allTiles[i + 1, j];
                        GameObject rightDot2 = board.allTiles[i + 2, j];

                        if (rightDot1 != null && rightDot2 != null)
                        {
                            Tile t1 = rightDot1.GetComponent<Tile>();
                            Tile t2 = rightDot2.GetComponent<Tile>();

                            if (t1 != null && t2 != null &&
                                t1.prefab == currentTile.prefab && 
                                t2.prefab == currentTile.prefab)
                            {
                                currentTile.isMatched = true;
                                t1.isMatched = true;
                                t2.isMatched = true;
                            }
                        }
                    }

                    // --- Vertical Scan (Up 2) ---
                    if (j < board.height - 2)
                    {
                        GameObject upDot1 = board.allTiles[i, j + 1];
                        GameObject upDot2 = board.allTiles[i, j + 2];

                        if (upDot1 != null && upDot2 != null)
                        {
                            Tile t1 = upDot1.GetComponent<Tile>();
                            Tile t2 = upDot2.GetComponent<Tile>();

                            if (t1 != null && t2 != null &&
                                t1.prefab == currentTile.prefab && 
                                t2.prefab == currentTile.prefab)
                            {
                                currentTile.isMatched = true;
                                t1.isMatched = true;
                                t2.isMatched = true;
                            }
                        }
                    }
                }
            }
        }
    }
}
