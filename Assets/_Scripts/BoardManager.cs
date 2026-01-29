using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class BoardManager : MonoBehaviour
{
    [SerializeField] private Tilemap tilemap;
    [SerializeField] private SymbolRenderer symbolRenderer;

    private Dictionary<Vector3Int, char> boardState = new Dictionary<Vector3Int, char>();
    private const int BOARD_SIZE = 19;
    private const int WIN_LENGTH = 5;

    private void Start()
    {
        ResetBoard();
    }

    public void ResetBoard()
    {
        boardState.Clear();
        
        if (symbolRenderer != null)
        {
            foreach (Transform child in symbolRenderer.transform)
            {
                Destroy(child.gameObject);
            }
        }
    }

    /// <summary>
    /// Chuyển world position thành cell position
    /// </summary>
    public Vector3Int GetCellPosition(Vector3 worldPos)
    {
        return tilemap.WorldToCell(worldPos);
    }

    /// <summary>
    /// Kiểm tra cell có trống và nằm trong bàn cờ không
    /// </summary>
    public bool IsCellEmpty(Vector3Int cellPos)
    {
        if (cellPos.x < 0 || cellPos.x >= BOARD_SIZE || cellPos.y < 0 || cellPos.y >= BOARD_SIZE)
            return false;

        return !boardState.ContainsKey(cellPos);
    }

    // Giữ lại để tương thích nếu cần
    public bool IsValidPosition(Vector3 worldPos)
    {
        Vector3Int cellPos = tilemap.WorldToCell(worldPos);
        return IsCellEmpty(cellPos);
    }

    /// <summary>
    /// Đặt symbol tại cell position (dùng cho RPC)
    /// </summary>
    public bool PlaceSymbolAtCell(Vector3Int cellPos, char symbol)
    {
        if (!IsCellEmpty(cellPos))
            return false;

        boardState[cellPos] = symbol;
        
        Vector3 cellCenterPos = tilemap.GetCellCenterWorld(cellPos);
        
        if (symbol == 'X')
            symbolRenderer.DrawX(cellCenterPos);
        else if (symbol == 'O')
            symbolRenderer.DrawO(cellCenterPos);

        return true;
    }

    // Giữ lại để tương thích nếu cần
    public bool PlaceSymbol(Vector3 worldPos, char symbol)
    {
        Vector3Int cellPos = tilemap.WorldToCell(worldPos);
        return PlaceSymbolAtCell(cellPos, symbol);
    }

    public bool CheckWin(char symbol)
    {
        foreach (var cell in boardState.Keys)
        {
            if (boardState[cell] != symbol)
                continue;

            if (CheckDirection(cell, Vector3Int.right, symbol))
                return true;

            if (CheckDirection(cell, Vector3Int.up, symbol))
                return true;

            if (CheckDirection(cell, new Vector3Int(1, 1, 0), symbol))
                return true;

            if (CheckDirection(cell, new Vector3Int(1, -1, 0), symbol))
                return true;
        }

        return false;
    }

    private bool CheckDirection(Vector3Int startPos, Vector3Int direction, char symbol)
    {
        int count = 1;

        for (int i = 1; i < WIN_LENGTH; i++)
        {
            Vector3Int checkPos = startPos + direction * i;
            if (boardState.ContainsKey(checkPos) && boardState[checkPos] == symbol)
                count++;
            else
                break;
        }

        for (int i = 1; i < WIN_LENGTH; i++)
        {
            Vector3Int checkPos = startPos - direction * i;
            if (boardState.ContainsKey(checkPos) && boardState[checkPos] == symbol)
                count++;
            else
                break;
        }

        return count >= WIN_LENGTH;
    }

    public bool CheckDraw()
    {
        return boardState.Count >= BOARD_SIZE * BOARD_SIZE;
    }
}