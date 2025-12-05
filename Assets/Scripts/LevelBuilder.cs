using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelBuilder : MonoBehaviour
{
    [SerializeField] private Tile[] tiles;
    [SerializeField] private float scrollSpeed;


    public Transform lastTilePosition;
    private int lastHorizontalOffset;
    private int lastVerticalOffset;


    public int maxHoleCount;

    private void Start()
    {
        InitializeLevel();
    }

    private Tile GetTile(TileType type)
    {
        switch (type)
        {
            case TileType.Flat_default:
                return tiles[0];
            case TileType.Flat_single:
                return tiles[1];
            case TileType.Slope_high_ascend:
                return tiles[2];
            case TileType.Slope_high_descend:
                return tiles[3];
            case TileType.Slope_low_ascend:
                return tiles[4];
            case TileType.Slope_low_descend:
                return tiles[5];
            case TileType.Slope_single_ascend:
                return tiles[6];
            case TileType.Slope_single_descend:
                return tiles[7];
            default:
                return tiles[0];
        }
    }

    private void InitializeLevel()
    {
        for (int i = 0; i < 15; i++)
        {
            GenerateLevel(TileType.Flat_default);
        }
    }

    private void GenerateLevel(TileType tileType)
    {
        Tile tile = GetTile(tileType);

        Transform newTile = Instantiate(tile.tilePrefab).transform;
        newTile.position = new Vector3(lastTilePosition.position.x + lastHorizontalOffset, lastTilePosition.position.y + lastVerticalOffset, 0);

        lastTilePosition = newTile;
        lastHorizontalOffset = tile.width;
        lastVerticalOffset = tile.height;
    }

}

[System.Serializable]
public class Tile
{
    public GameObject tilePrefab;
    public int height;
    public int width;
}

public enum TileType
{
    Flat_default,
    Flat_single,
    Slope_high_ascend,
    Slope_high_descend,
    Slope_low_ascend,
    Slope_low_descend,
    Slope_single_ascend,
    Slope_single_descend,
}
