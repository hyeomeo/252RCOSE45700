using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class LevelBuilder : MonoBehaviour
{
    public int score = 0;

    [Header("레퍼런스")]
    [SerializeField] private Tile[] tiles;
    [SerializeField] private Transform tr_level;
    [SerializeField] private Transform lastTilePosition;

    [Header("타일 생성 관련")]
    [SerializeField] private float scrollSpeed;
    [SerializeField] private int poolSize = 100; // 최대 타일 개수
    [SerializeField] private float generateInterval = 10;
    private float generateTimer = 0;

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI text_score;

    private int count = 0;
    private int lastHorizontalOffset;
    private int lastVerticalOffset;

    private Queue<Transform> tileQueue = new Queue<Transform>();

    private void Start()
    {
        InitializeLevel();
        GeneratePattern_FlatUpDown(50);
    }

    private void Update()
    {
        tr_level.Translate(Vector3.left * scrollSpeed * Time.deltaTime);

        score = (int)(tr_level.position.x * -1);
        text_score.text = $"Score : {score}";

        generateTimer += Time.deltaTime;
        if (generateTimer > generateInterval)
        {
            generateTimer = 0;
            GenerateRandomPattern();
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

    private void CreateHole(int size)
    {
        lastHorizontalOffset += size;
        count += size;
    }

    private void InitializeLevel()
    {
        for (int i = 0; i < 15; i++)
        {
            CreateTile(TileType.Flat_default);
        }
    }

    private void GenerateRandomPattern()
    {
        int seed = Random.Range(0, 2);

        switch (seed)
        {
            case 0:
                GeneratePattern_FlatUpDown(30);
                break;
            case 1:
                GeneratePattern_ShortAndHoleInRow(30);
                break;
                // case 2:
                //     GeneratePattern_UpAndDown();
                //     break;
        }
    }

    private void GeneratePattern_FlatUpDown(int targetLength)
    {
        int length = Mathf.RoundToInt(targetLength * Random.Range(0.8f, 1.2f));
        float initialHeight = lastTilePosition.position.y + lastVerticalOffset;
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
                    // 15% 확률로 구멍 생성
                    if (Random.value < 0.15f)
                    {
                        int holeSize = Random.Range(4, 8);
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
    }

    private void GeneratePattern_ShortAndHoleInRow(int targetLength)
    {
        int length = Mathf.RoundToInt(targetLength * Random.Range(0.8f, 1.2f));

        float initialHeight = lastTilePosition.position.y + lastVerticalOffset;
        float currentHeight = initialHeight;
        int currentLength = 0;

        bool usedFlatSingle = false;
        int heightDrift = 0; // 패턴 내 누적 높이 변화 추적

        while (currentLength < length)
        {
            // 1) Flat_default를 4~8개 연속 생성
            int flatRun = Random.Range(4, 9);
            for (int i = 0; i < flatRun && currentLength < length; i++)
            {
                Tile flat = CreateTile(TileType.Flat_default);
                currentLength += flat.width;
                // flat_default는 보통 height=0
                currentHeight += flat.height;
                heightDrift += flat.height;
            }

            if (currentLength >= length) break;

            // 2) 반드시 구멍 생성 (폭 3~7)
            int holeSize = Random.Range(3, 8);
            CreateHole(holeSize);
            currentLength += holeSize;

            if (currentLength >= length) break;

            // 3) 구멍 이후 높이를 -1~+1로 랜덤 조정 (Flat만 사용하므로 수직 커서를 직접 조정)
            int delta = Random.Range(-1, 2); // -1, 0, +1
            lastVerticalOffset += delta;
            currentHeight += delta;
            heightDrift += delta;

            // 4) Flat_single은 랜덤하게 단 한 번만 등장, 앞뒤 구멍 폭 3 고정, 높이 +2가 되도록
            if (!usedFlatSingle && Random.value < 0.3f)
            {
                // 앞쪽 구멍 폭 3
                CreateHole(3);
                currentLength += 3;
                Tile single = CreateTile(TileType.Flat_single);
                currentLength += single.width;
                currentHeight += single.height; // 데이터에서 height=2가 되도록 설정 필요
                heightDrift += single.height;


                // 뒤쪽 구멍 폭 3
                CreateHole(3);
                currentLength += 3;

                usedFlatSingle = true;
            }
        }

        // 5) 패턴 종료 시 시작 높이로 복귀 (누적 드리프트를 반대로 보정)
        int safety = 0;
        while (heightDrift != 0 && safety < 30)
        {
            int sign = heightDrift > 0 ? -1 : 1;
            lastVerticalOffset += sign;
            currentHeight += sign;
            heightDrift += sign;
            // 보정 중에는 한 칸의 평지로 길이도 한 칸 진행시키는 것이 자연스러움
            Tile flat = CreateTile(TileType.Flat_default);
            currentLength += flat.width;
            safety++;
            if (currentLength >= length) break;
        }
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
