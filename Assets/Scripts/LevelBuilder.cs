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


    private int count = 0;
    private int lastGeneratedCount = 0;

    private void Start()
    {
        InitializeLevel();
        GeneratePattern_FlatUpDown(30);
    }

    private void Update()
    {
        tr_level.Translate(Vector3.left * scrollSpeed * Time.deltaTime);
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

    private Tile GenerateTile(TileType tileType)
    {
        Tile tile = GetTile(tileType);

        Transform newTile = Instantiate(tile.tilePrefab, tr_level.transform).transform;
        newTile.position = new Vector3(lastTilePosition.position.x + lastHorizontalOffset, lastTilePosition.position.y + lastVerticalOffset, 0);

        count++;
        tileQueue.Enqueue(newTile);
        lastTilePosition = newTile;
        lastHorizontalOffset = tile.width;
        lastVerticalOffset = tile.height;

        // 오래된 타일 제거
        if (tileQueue.Count > poolSize)
        {
            Destroy(tileQueue.Dequeue().gameObject);
        }

        return tile;
    }

    private void InitializeLevel()
    {
        for (int i = 0; i < 15; i++)
        {
            GenerateTile(TileType.Flat_default);
        }
    }

    // private void GenerateRandomPattern()
    // {
    //     int seed = Random.Range(0, 3);

    //     switch (seed)
    //     {
    //         case 0:
    //             GeneratePattern_FlatUpDown();
    //             break;
    //         case 1:
    //             GeneratePattern_ShortAndHoleInRow();
    //             break;
    //         case 2:
    //             GeneratePattern_UpAndDown();
    //             break;
    //     }
    // }

    private void GeneratePattern_FlatUpDown(int targetLength)
    {
        int length = Mathf.RoundToInt(targetLength * Random.Range(0.8f, 1.2f));
        float initialHeight = lastTilePosition.position.y + lastVerticalOffset;
        float currentHeight = initialHeight;
        int currentLength = 0;

        // 시작 평지 2개 생성
        for (int i = 0; i < 2; i++)
        {
            Tile flatTile = GenerateTile(TileType.Flat_default);
            currentLength += flatTile.width;
        }

        // 오르락내리락 구간 생성
        while (currentLength < length)
        {
            // Slope 타일 생성 가능한 경우
            List<TileType> availableSlopes = new List<TileType>();

            // 높이 제약 확인하여 생성 가능한 slope 타일 선택
            if (currentHeight - initialHeight < 5)
            {
                availableSlopes.Add(TileType.Slope_low_ascend);
                availableSlopes.Add(TileType.Slope_single_ascend);
            }
            if (currentHeight - initialHeight > -3)
            {
                availableSlopes.Add(TileType.Slope_low_descend);
                availableSlopes.Add(TileType.Slope_single_descend);
            }

            // 랜덤으로 slope 타일 선택하여 생성
            if (availableSlopes.Count > 0)
            {
                TileType selectedSlope = availableSlopes[Random.Range(0, availableSlopes.Count)];
                Tile slopeTile = GenerateTile(selectedSlope);
                currentHeight += slopeTile.height;
                currentLength += slopeTile.width;

                // Slope 사이에 Flat_default 2~4개 생성
                int flatCount = Random.Range(2, 5);
                for (int i = 0; i < flatCount; i++)
                {
                    Tile flatTile = GenerateTile(TileType.Flat_default);
                    currentLength += flatTile.width;
                }
            }
            else
            {
                // 생성 가능한 slope가 없으면 평지만 생성
                Tile flatTile = GenerateTile(TileType.Flat_default);
                currentLength += flatTile.width;
            }
        }

        // 최종 높이를 초기 높이와 맞춤
        while (Mathf.Abs(currentHeight - initialHeight) > 0.01f)
        {
            if (currentHeight > initialHeight)
            {
                // 높이를 낮춤
                Tile descendTile = GenerateTile(TileType.Slope_single_descend);
                currentHeight += descendTile.height;
            }
            else if (currentHeight < initialHeight)
            {
                // 높이를 올림
                Tile ascendTile = GenerateTile(TileType.Slope_single_ascend);
                currentHeight += ascendTile.height;
            }
        }
    }

    private void GeneratePattern_ShortAndHoleInRow(int targetLength)
    {

    }

    private void GeneratePattern_UpAndDown(int targetLength)
    {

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
    Flat_default = 0,
    Flat_single = 1,
    Slope_high_ascend = 2,
    Slope_high_descend = 3,
    Slope_low_ascend = 4,
    Slope_low_descend = 5,
    Slope_single_ascend = 6,
    Slope_single_descend = 7,
}

public enum LevelPattern
{
    FlatUpDown,
    ShortAndHoleInRow,
    UpAndDown,
}
