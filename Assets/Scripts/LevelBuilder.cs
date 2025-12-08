using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelBuilder : MonoBehaviour
{
    [Header("레퍼런스")]
    [SerializeField] private Tile[] tiles;
    [SerializeField] private Transform tr_level;
    [SerializeField] private Transform lastTilePosition;


    [Header("타일 생성 관련")]
    [SerializeField] private float scrollSpeed;
    [SerializeField] private int poolSize = 100; // 최대 타일 개수

    // 다음 타일을 배치할 커서 위치 (월드 좌표)
    private Vector2 nextPos;

    private Queue<Transform> tileQueue = new Queue<Transform>();

    private int count = 0;
    private int lastGeneratedCount = 0;

    private void Start()
    {
        InitializeLevel();
        GeneratePattern_FlatUpDown(40);
        SavePatternGenerated();
    }

    private void Update()
    {
        tr_level.Translate(Vector3.left * scrollSpeed * Time.deltaTime);

        // 공간 기준 스폰: 기준 트랜스폼 오른쪽으로 horizon을 채울 때까지 생성
        const int spawnAhead = 60; // 타일 단위로 미리 채울 거리
        while (nextPos.x - tr_level.position.x < spawnAhead)
        {
            GeneratePattern_FlatUpDown(30);
        }

        // 너무 뒤에 있는 타일 제거하여 메모리 유지
        const int despawnBehind = 30; // 기준 트랜스폼 왼쪽으로 남길 거리
        while (tileQueue.Count > 0 && tileQueue.Peek().position.x < tr_level.position.x - despawnBehind)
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

    private Tile CreateTile(TileType tileType)
    {
        Tile tile = GetTile(tileType);

        Transform newTile = Instantiate(tile.tilePrefab, tr_level.transform).transform;
        // 커서 위치에 타일 배치
        newTile.position = new Vector3(nextPos.x, nextPos.y, 0);

        count++;
        tileQueue.Enqueue(newTile);
        lastTilePosition = newTile;
        // 다음 커서로 이동 (타일의 폭/높이만큼)
        nextPos.x += tile.width;
        nextPos.y += tile.height;

        return tile;
    }

    private void CreateHole(int size)
    {
        // 타일 없이 커서를 앞으로 이동
        nextPos.x += size;
        count += size;
    }

    private void InitializeLevel()
    {
        // 초기 커서를 현재 마지막 타일 기준으로 설정
        nextPos = lastTilePosition.position;
        for (int i = 0; i < 15; i++)
        {
            CreateTile(TileType.Flat_default);
        }
        SavePatternGenerated();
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
        float initialHeight = nextPos.y; // 커서 기준 높이
        float currentHeight = initialHeight;
        int currentLength = 0;

        // 시작 평지 2개 생성
        for (int i = 0; i < 2; i++)
        {
            Tile flatTile = CreateTile(TileType.Flat_default);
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
                Tile slopeTile = CreateTile(selectedSlope);
                currentHeight += slopeTile.height;
                currentLength += slopeTile.width;

                // Slope 사이에 Flat_default 2~4개 생성
                int flatCount = Random.Range(2, 5);
                for (int i = 0; i < flatCount; i++)
                {
                    // 10% 확률로 구멍 생성
                    if (Random.value < 0.1f)
                    {
                        int holeSize = Random.Range(4, 9);
                        CreateHole(holeSize);
                        currentLength += holeSize;
                    }
                    else
                    {
                        Tile flatTile = CreateTile(TileType.Flat_default);
                        currentLength += flatTile.width;
                    }
                }
            }
            else
            {
                // 생성 가능한 slope가 없으면 평지만 생성
                Tile flatTile = CreateTile(TileType.Flat_default);
                currentLength += flatTile.width;
            }
        }

        // 최종 높이를 초기 높이와 맞춤
        while (Mathf.Abs(currentHeight - initialHeight) > 0.01f)
        {
            if (currentHeight > initialHeight)
            {
                // 높이를 낮춤
                Tile descendTile = CreateTile(TileType.Slope_single_descend);
                currentHeight += descendTile.height;
            }
            else if (currentHeight < initialHeight)
            {
                // 높이를 올림
                Tile ascendTile = CreateTile(TileType.Slope_single_ascend);
                currentHeight += ascendTile.height;
            }
        }
        // 패턴 생성 완료 후 기준 업데이트
        SavePatternGenerated();
    }

    private void GeneratePattern_ShortAndHoleInRow(int targetLength)
    {

    }

    private void GeneratePattern_UpAndDown(int targetLength)
    {

    }

    private void SavePatternGenerated()
    {
        lastGeneratedCount = count;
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
