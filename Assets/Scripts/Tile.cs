using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Tile : MonoBehaviour
{
    public int column;
    public int row;
    public int previousColumn;
    public int previousRow;
    public float targetX;
    public float targetY;
    public bool isMatched = false;
    public string pieceType;
    public GameObject prefab;

    private Board board;
    private GameObject otherTile;
    private Vector2 firstTouchPosition;
    private Vector2 finalTouchPosition;
    private float swipeAngle = 0;
    private float swipeResist = 1f;

    void Start()
    {
        board = FindFirstObjectByType<Board>();
        targetX = (int)transform.position.x;
        targetY = (int)transform.position.y;
    }

    void Update()
    {
        Vector2 tempPos = board.CalculatePosition(column, row);
        targetX = tempPos.x;
        targetY = tempPos.y;

        if (Mathf.Abs(targetX - transform.position.x) > .1)
        {
            // Move towards target
            Vector2 tempPosition = new Vector2(targetX, transform.position.y);
            transform.position = Vector2.Lerp(transform.position, tempPosition, .4f);
        }
        else
        {
            // Set position directly
            Vector2 tempPosition = new Vector2(targetX, transform.position.y);
            transform.position = tempPosition;
        }

        if (Mathf.Abs(targetY - transform.position.y) > .1)
        {
            // Move towards target
            Vector2 tempPosition = new Vector2(transform.position.x, targetY);
            transform.position = Vector2.Lerp(transform.position, tempPosition, .4f);
        }
        else
        {
            // Set position directly
            Vector2 tempPosition = new Vector2(transform.position.x, targetY);
            transform.position = tempPosition;
        }
    }

    private void OnMouseDown()
    {
        if (board.currentState == Board.GameState.MOVE)
        {
            firstTouchPosition = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        }
    }

    private void OnMouseUp()
    {
        if (board.currentState == Board.GameState.MOVE)
        {
            finalTouchPosition = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
            CalculateAngle();
        }
    }

    void CalculateAngle()
    {
        if (Mathf.Abs(finalTouchPosition.y - firstTouchPosition.y) > swipeResist || Mathf.Abs(finalTouchPosition.x - firstTouchPosition.x) > swipeResist)
        {
            swipeAngle = Mathf.Atan2(finalTouchPosition.y - firstTouchPosition.y, finalTouchPosition.x - firstTouchPosition.x) * 180 / Mathf.PI;
            MovePieces();
        }
    }

    void MovePieces()
    {
        if (swipeAngle > -45 && swipeAngle <= 45 && column < board.width - 1)
        {
            // Right Swipe
            SwapWith(column + 1, row);
        }
        else if (swipeAngle > 45 && swipeAngle <= 135 && row < board.height - 1)
        {
            // Up Swipe
            SwapWith(column, row + 1);
        }
        else if ((swipeAngle > 135 || swipeAngle <= -135) && column > 0)
        {
            // Left Swipe
            SwapWith(column - 1, row);
        }
        else if (swipeAngle < -45 && swipeAngle >= -135 && row > 0)
        {
            // Down Swipe
            SwapWith(column, row - 1);
        }
    }

    void SwapWith(int newColumn, int newRow)
    {
        if (board.currentState == Board.GameState.MOVE)
        {
            // 1. Store our previous position
            previousColumn = column;
            previousRow = row;

            // 2. Find the other tile we are swapping with
            otherTile = board.allTiles[newColumn, newRow];
            
            if (otherTile != null)
            {
                // Set state to WAIT to prevent more swipes
                board.currentState = Board.GameState.WAIT;

                // 3. Update the other tile's position data
                otherTile.GetComponent<Tile>().column = column;
                otherTile.GetComponent<Tile>().row = row;

                // 4. Update our internal position data
                column = newColumn;
                row = newRow;

                // 5. Update the board's master array
                board.allTiles[column, row] = this.gameObject;
                board.allTiles[previousColumn, previousRow] = otherTile;

                // 6. Check if this move was valid
                StartCoroutine(CheckMoveCo());
            }
        }
    }

    private IEnumerator CheckMoveCo()
    {
        yield return new WaitForSeconds(.5f);

        // Find matches on the board (Synchronous scan)
        MatchFinder finder = FindFirstObjectByType<MatchFinder>();
        if (finder != null)
        {
            finder.FindAllMatches();
        }

        // If neither the current tile nor the other tile found a match, swap back
        if (otherTile != null)
        {
            if (!board.AllMatchesFound())
            {
                yield return new WaitForSeconds(.5f);
                // Swap positions back
                otherTile.GetComponent<Tile>().column = column;
                otherTile.GetComponent<Tile>().row = row;
                column = previousColumn;
                row = previousRow;

                // Update board array
                board.allTiles[column, row] = this.gameObject;
                board.allTiles[otherTile.GetComponent<Tile>().column, otherTile.GetComponent<Tile>().row] = otherTile;
                
                yield return new WaitForSeconds(.5f);
                board.currentState = Board.GameState.MOVE;
            }
            else
            {
                // If there IS a match, tell the board to clear them
                board.DestroyMatches();
            }
        }
        
        otherTile = null;
    }
}

