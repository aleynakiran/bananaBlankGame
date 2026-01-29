using UnityEngine;
using System.Collections;
using System.Collections.Generic;

[System.Serializable]
public struct ColorSet
{
    public string colorName;
    public Sprite IconDefault;
    public Sprite IconA; 
    public Sprite IconB; 
    public Sprite IconC; 
}

public class BoardManager : MonoBehaviour
{
    public bool isGameActive = true; 

    [Header("Board Dimensions")]
    public int width = 8;   
    public int height = 10; 
    public float cellSpacing = 1f; 
    
    [Header("References")]
    public GameObject tilePrefab;
    public List<ColorSet> colorSets = new List<ColorSet>();

    [Header("VFX Prefabs")]
    public GameObject explosionPrefab; 
    
    [Header("Icon Rules")]
    public int countForA = 5;
    public int countForB = 8;
    public int countForC = 10;

    private Tile[,] allTiles;
    private bool isProcessRunning = false;

    private Queue<GameObject> tilePool = new Queue<GameObject>();

    void Start()
    {
        allTiles = new Tile[width, height];
        CreateBoard();
        UpdateIconsBasedOnGroups();
        SetupCamera();
    }

    void SetupCamera()
    {
        Camera cam = Camera.main;
        float xCenter = ((width - 1) * cellSpacing) / 2.0f;
        float yCenter = ((height - 1) * cellSpacing) / 2.0f;
        cam.transform.position = new Vector3(xCenter, yCenter + 1f, -10);
        float targetSize = (Mathf.Max(width, height) * cellSpacing) + 3f; 
        cam.orthographicSize = targetSize / 2f;
    }

    private void Update()
    {
        if (!isGameActive) return;

        if (Input.GetMouseButtonDown(0) && !isProcessRunning)
        {
            Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            RaycastHit2D hit = Physics2D.Raycast(mousePos, Vector2.zero);

            if (hit.collider != null)
            {
                Tile clickedTile = hit.collider.GetComponent<Tile>();
                if (clickedTile != null)
                {
                    StartCoroutine(HandleClick(clickedTile.x, clickedTile.y));
                }
            }
        }
    }

    IEnumerator HandleClick(int x, int y)
    {
        if (x < 0 || x >= width || y < 0 || y >= height || allTiles[x, y] == null) 
            yield break;

        List<Tile> group = new List<Tile>();
        bool[,] visited = new bool[width, height];
        
        FindConnectedTiles(x, y, allTiles[x, y].colorIndex, group, visited);

        if (group.Count >= 2)
        {
            isProcessRunning = true;

            if (ScoreManager.instance != null)
            {
                int puanKazanci = group.Count * 10;
                ScoreManager.instance.IncreaseScore(puanKazanci);

                // --- DÜZELTME BURADA: SES ARTIK ÇALACAK ---
                if (AudioManager.instance != null)
                {
                    AudioManager.instance.PlayPop();
                }
                // ------------------------------------------
                
                if (group.Count >= 6 && CameraShake.instance != null)
                {
                    CameraShake.instance.Shake(0.2f, 0.1f);
                }
            }

            foreach (Tile tile in group)
            {
                if (tile != null && tile.gameObject != null)
                {
                    if (explosionPrefab != null)
                    {
                        Instantiate(explosionPrefab, tile.transform.position, Quaternion.identity);
                    }

                    allTiles[tile.x, tile.y] = null; 
                    ReturnTileToPool(tile.gameObject);
                }
            }
            
            yield return new WaitForSeconds(0.1f);

            ApplyGravityAndRefill();
            
            yield return new WaitForSeconds(0.4f); 

            UpdateIconsBasedOnGroups();
            
            if (IsDeadlocked())
            {
                Debug.Log("Deadlock! Karıştırılıyor...");
                yield return new WaitForSeconds(0.5f);
                ShuffleBoard();
            }

            isProcessRunning = false;
        }
    }

    // (Geri kalan fonksiyonlar aynı, dokunmana gerek yok ama tam olsun diye aşağı ekledim)
    void ApplyGravityAndRefill()
    {
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                if (allTiles[x, y] == null)
                {
                    for (int k = y + 1; k < height; k++)
                    {
                        if (allTiles[x, k] != null)
                        {
                            allTiles[x, k].y = y;
                            allTiles[x, y] = allTiles[x, k];
                            allTiles[x, k] = null;
                            Tile tileScript = allTiles[x, y].GetComponent<Tile>();
                            if(tileScript != null) tileScript.MoveTo(new Vector2(x * cellSpacing, y * cellSpacing));
                            break;
                        }
                    }
                }
            }
        }
        RefillBoard();
    }

    void RefillBoard()
    {
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++) if (allTiles[x, y] == null) SpawnTile(x, y, true);
        }
    }

    void CreateBoard()
    {
        for (int i = 0; i < width; i++) for (int j = 0; j < height; j++) SpawnTile(i, j, false);
    }

    GameObject GetTileFromPool(Vector2 position)
    {
        if (tilePool.Count > 0)
        {
            GameObject obj = tilePool.Dequeue(); 
            obj.SetActive(true); 
            obj.transform.position = position; 
            obj.transform.rotation = Quaternion.identity;
            return obj;
        }
        else return Instantiate(tilePrefab, position, Quaternion.identity);
    }

    void ReturnTileToPool(GameObject obj)
    {
        if (obj != null) { obj.SetActive(false); tilePool.Enqueue(obj); }
    }

    void SpawnTile(int x, int y, bool animate)
    {
        Vector2 finalPosition = new Vector2(x * cellSpacing, y * cellSpacing);
        Vector2 spawnPosition = animate ? new Vector2(x * cellSpacing, height * cellSpacing + 2f) : finalPosition;
        GameObject newTileObj = GetTileFromPool(spawnPosition);
        newTileObj.transform.parent = this.transform;
        newTileObj.name = $"Tile {x},{y}";
        int randomColorIndex = Random.Range(0, colorSets.Count);
        Sprite startSprite = null;
        if(colorSets.Count > 0) startSprite = colorSets[randomColorIndex].IconDefault;
        Tile tileScript = newTileObj.GetComponent<Tile>();
        if (tileScript != null)
        {
            tileScript.Init(x, y, randomColorIndex, startSprite);
            if (animate) tileScript.MoveTo(finalPosition);
        }
        allTiles[x, y] = tileScript;
    }

    public void UpdateIconsBasedOnGroups()
    {
        bool[,] visited = new bool[width, height];
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                if (!visited[x, y] && allTiles[x, y] != null)
                {
                    List<Tile> group = new List<Tile>();
                    FindConnectedTiles(x, y, allTiles[x, y].colorIndex, group, visited);
                    AssignIconsToGroup(group);
                }
            }
        }
    }

    void FindConnectedTiles(int x, int y, int targetColor, List<Tile> group, bool[,] visited)
    {
        if (x < 0 || x >= width || y < 0 || y >= height) return;
        if (visited[x, y] || allTiles[x, y] == null) return;
        if (allTiles[x, y].colorIndex != targetColor) return;
        visited[x, y] = true;
        group.Add(allTiles[x, y]);
        FindConnectedTiles(x + 1, y, targetColor, group, visited);
        FindConnectedTiles(x - 1, y, targetColor, group, visited);
        FindConnectedTiles(x, y + 1, targetColor, group, visited);
        FindConnectedTiles(x, y - 1, targetColor, group, visited);
    }

    void AssignIconsToGroup(List<Tile> group)
    {
        if (group.Count == 0 || colorSets.Count == 0) return;
        int count = group.Count;
        if(group[0].colorIndex < colorSets.Count)
        {
            ColorSet set = colorSets[group[0].colorIndex];
            Sprite newSprite = set.IconDefault;
            if (count >= countForC) newSprite = set.IconC;
            else if (count >= countForB) newSprite = set.IconB;
            else if (count >= countForA) newSprite = set.IconA;
            foreach (Tile t in group) if(t != null) t.UpdateSprite(newSprite);
        }
    }

    bool IsDeadlocked()
    {
        bool[,] visited = new bool[width, height];
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                if (!visited[x, y] && allTiles[x, y] != null)
                {
                    List<Tile> group = new List<Tile>();
                    FindConnectedTiles(x, y, allTiles[x, y].colorIndex, group, visited);
                    if (group.Count >= 2) return false; 
                }
            }
        }
        return true; 
    }

    void ShuffleBoard()
    {
        List<int> colors = new List<int>();
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++) if(allTiles[x,y] != null) colors.Add(allTiles[x, y].colorIndex);
        }
        for (int i = 0; i < colors.Count; i++)
        {
            int temp = colors[i];
            int rand = Random.Range(i, colors.Count);
            colors[i] = colors[rand];
            colors[rand] = temp;
        }
        int index = 0;
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                if (allTiles[x, y] != null)
                {
                    int newColor = colors[index++];
                    allTiles[x, y].colorIndex = newColor;
                    if(newColor < colorSets.Count) allTiles[x, y].UpdateSprite(colorSets[newColor].IconDefault);
                }
            }
        }
        if (IsDeadlocked()) ForceCreateMatch();
        UpdateIconsBasedOnGroups();
    }

    void ForceCreateMatch()
    {
        int x = width / 2;
        int y = height / 2;
        if (x + 1 < width && allTiles[x, y] != null && allTiles[x + 1, y] != null)
        {
            int targetColor = allTiles[x, y].colorIndex;
            allTiles[x + 1, y].colorIndex = targetColor;
            if(targetColor < colorSets.Count) allTiles[x + 1, y].UpdateSprite(colorSets[targetColor].IconDefault);
        }
    }
}