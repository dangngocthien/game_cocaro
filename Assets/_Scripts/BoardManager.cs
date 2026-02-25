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
            // Reset highlight history khi board reset
            symbolRenderer.ResetHighlightHistory();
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

    /// <summary>
    /// Check if a player has 4 in a row and return the positions
    /// </summary>
    public bool Check4InARow(char symbol, out List<Vector3Int> positionsOf4) {
        positionsOf4 = new List<Vector3Int>();
        
        foreach (var cell in boardState.Keys)
        {
            if (boardState[cell] != symbol)
                continue;

            if (Check4InDirectionWithPositions(cell, Vector3Int.right, symbol, out var positions))
            {
                positionsOf4 = positions;
                return true;
            }

            if (Check4InDirectionWithPositions(cell, Vector3Int.up, symbol, out positions))
            {
                positionsOf4 = positions;
                return true;
            }

            if (Check4InDirectionWithPositions(cell, new Vector3Int(1, 1, 0), symbol, out positions))
            {
                positionsOf4 = positions;
                return true;
            }

            if (Check4InDirectionWithPositions(cell, new Vector3Int(1, -1, 0), symbol, out positions))
            {
                positionsOf4 = positions;
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Check if a player has 4 in a row and return the world positions
    /// </summary>
    public bool Check4InARow(char symbol, out Vector3[] worldPositions)
    {
        worldPositions = new Vector3[0];
        List<Vector3Int> cellPositions = new List<Vector3Int>();
        
        foreach (var cell in boardState.Keys)
        {
            if (boardState[cell] != symbol)
                continue;

            if (Check4InDirectionWithPositions(cell, Vector3Int.right, symbol, out var positions))
            {
                cellPositions = positions;
                break;
            }

            if (Check4InDirectionWithPositions(cell, Vector3Int.up, symbol, out positions))
            {
                cellPositions = positions;
                break;
            }

            if (Check4InDirectionWithPositions(cell, new Vector3Int(1, 1, 0), symbol, out positions))
            {
                cellPositions = positions;
                break;
            }

            if (Check4InDirectionWithPositions(cell, new Vector3Int(1, -1, 0), symbol, out positions))
            {
                cellPositions = positions;
                break;
            }
        }

        if (cellPositions.Count >= 4)
        {
            // Chuyển cell position thành world position
            worldPositions = new Vector3[cellPositions.Count];
            for (int i = 0; i < cellPositions.Count; i++)
            {
                worldPositions[i] = tilemap.GetCellCenterWorld(cellPositions[i]);
            }
            return true;
        }

        return false;
    }

    private bool Check4InDirectionWithPositions(Vector3Int startPos, Vector3Int direction, char symbol, out List<Vector3Int> foundPositions)
    {
        foundPositions = new List<Vector3Int>();
        List<Vector3Int> forwardPositions = new List<Vector3Int>();
        List<Vector3Int> backwardPositions = new List<Vector3Int>();

        // Check forward
        for (int i = 0; i < 4; i++)
        {
            Vector3Int checkPos = startPos + direction * i;
            if (boardState.ContainsKey(checkPos) && boardState[checkPos] == symbol)
            {
                forwardPositions.Add(checkPos);
            }
            else
            {
                break;
            }
        }

        // Check backward
        for (int i = 1; i < 4; i++)
        {
            Vector3Int checkPos = startPos - direction * i;
            if (boardState.ContainsKey(checkPos) && boardState[checkPos] == symbol)
            {
                backwardPositions.Add(checkPos);
            }
            else
            {
                break;
            }
        }

        // Combine all positions
        backwardPositions.Reverse();
        foundPositions.AddRange(backwardPositions);
        foundPositions.AddRange(forwardPositions);

        return foundPositions.Count >= 4;
    }

    /// <summary>
    /// Check if a player has 4 in a row (warning before win)
    /// </summary>
    public bool Check4InARow(char symbol)
    {
        foreach (var cell in boardState.Keys)
        {
            if (boardState[cell] != symbol)
                continue;

            if (Check4InDirection(cell, Vector3Int.right, symbol))
                return true;

            if (Check4InDirection(cell, Vector3Int.up, symbol))
                return true;

            if (Check4InDirection(cell, new Vector3Int(1, 1, 0), symbol))
                return true;

            if (Check4InDirection(cell, new Vector3Int(1, -1, 0), symbol))
                return true;
        }

        return false;
    }

    private bool Check4InDirection(Vector3Int startPos, Vector3Int direction, char symbol)
    {
        int count = 1;

        for (int i = 1; i < 4; i++)
        {
            Vector3Int checkPos = startPos + direction * i;
            if (boardState.ContainsKey(checkPos) && boardState[checkPos] == symbol)
                count++;
            else
                break;
        }

        for (int i = 1; i < 4; i++)
        {
            Vector3Int checkPos = startPos - direction * i;
            if (boardState.ContainsKey(checkPos) && boardState[checkPos] == symbol)
                count++;
            else
                break;
        }

        return count >= 4;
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

    /// <summary>
    /// Check ALL 4-in-a-row positions on the board for a symbol (can return multiple rows)
    /// </summary>
    public bool CheckAll4InARow(char symbol, out List<Vector3[]> all4InARowPositions)
    {
        all4InARowPositions = new List<Vector3[]>();
        // Dùng tuple (điểm đầu, điểm cuối) để nhận diện duy nhất một hàng
        HashSet<(Vector3Int, Vector3Int)> alreadyFoundLines = new HashSet<(Vector3Int, Vector3Int)>();

        foreach (var cell in boardState.Keys)
        {
            if (boardState[cell] != symbol)
                continue;

            // Kiểm tra 4 hướng
            Vector3Int[] directionVectors = new Vector3Int[]
            {
                Vector3Int.right,
                Vector3Int.up,
                new Vector3Int(1, 1, 0),
                new Vector3Int(1, -1, 0)
            };

            for (int dirIndex = 0; dirIndex < 4; dirIndex++)
            {
                if (Check4InDirectionWithPositions(cell, directionVectors[dirIndex], symbol, out var positions))
                {
                    if (positions.Count >= 4)
                    {
                        // Tạo key duy nhất cho hàng này dựa vào điểm đầu và điểm cuối
                        var lineKey = (positions[0], positions[positions.Count - 1]);

                        // Kiểm tra xem hàng này đã được thêm chưa
                        if (!alreadyFoundLines.Contains(lineKey))
                        {
                            alreadyFoundLines.Add(lineKey);

                            // Chuyển thành world positions
                            Vector3[] worldPositions = new Vector3[positions.Count];
                            for (int j = 0; j < positions.Count; j++)
                            {
                                worldPositions[j] = tilemap.GetCellCenterWorld(positions[j]);
                            }

                            all4InARowPositions.Add(worldPositions);
                        }
                    }
                }
            }
        }

        return all4InARowPositions.Count > 0;
    }
}