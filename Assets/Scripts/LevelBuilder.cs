using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelBuilder : MonoBehaviour
{
    [SerializeField] private Tile[] tiles;
    [SerializeField] private Transform tr_level;
    [SerializeField] private float scrollSpeed;
    [SerializeField] private int maxHoleCount = 6;
    [SerializeField] private int spawnDistance = 20; // 타일이 몇 칸 앞에 생성될지
    [SerializeField] private int poolSize = 50; // 최대 타일 개수

    [SerializeField] private Transform lastTilePosition;
    private int lastHorizontalOffset;
    private int lastVerticalOffset;
    private Queue<Transform> tileQueue = new Queue<Transform>();

    private void Start()
    {
        InitializeLevel();
    }

    private void Update()
    {
        tr_level.Translate(Vector3.left * scrollSpeed * Time.deltaTime);

        // 화면 오른쪽에 타일 생성 필요 시
        if (lastTilePosition.position.x - tr_level.position.x < spawnDistance)
        {
            GenerateRandomLevel();
        }

        // 오래된 타일 제거
        if (tileQueue.Count > poolSize && tileQueue.Peek().position.x < tr_level.position.x - 10)
        {
            Destroy(tileQueue.Dequeue().gameObject);
        }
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

    private void GenerateLevel(TileType tileType)
    {
        Tile tile = GetTile(tileType);

        Transform newTile = Instantiate(tile.tilePrefab, tr_level.transform).transform;
        newTile.position = new Vector3(lastTilePosition.position.x + lastHorizontalOffset, lastTilePosition.position.y + lastVerticalOffset, 0);

        tileQueue.Enqueue(newTile);
        lastTilePosition = newTile;
        lastHorizontalOffset = tile.width;
        lastVerticalOffset = tile.height;
    }

    private void GenerateRandomLevel()
    {
        // 구멍 생성 확률 (30%)
        if (Random.value < 0.2f)
        {
            // 구멍 생성 (타일 없이 간격만 띄움)

            int holeSize = Random.Range(3, maxHoleCount + 1);

            lastHorizontalOffset += holeSize;
            lastVerticalOffset = 0;
        }
        else
        {
            // 랜덤 타일 생성
            TileType randomType = (TileType)Random.Range(0, System.Enum.GetValues(typeof(TileType)).Length);
            GenerateLevel(randomType);
        }
    }

    private void InitializeLevel()
    {
        for (int i = 0; i < 15; i++)
        {
            GenerateLevel(TileType.Flat_default);
        }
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
