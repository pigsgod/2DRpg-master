using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using System.Threading;

namespace InteliMapPro
{
    public enum MultiLayeredMode
    {
        Additive, // may add new tiles on additional layers
        Static, // if initially that tile exactly fits a unique tile, it will only collapse to that
    }

    public enum UnrecognizedMode
    {
        Replace,
        Ignore
    }

    public class InteliMapGenerator : MonoBehaviour
    {
        [Header("一般")]
        [Tooltip("生成器的所有存储数据。这包含了它的设置、权重、连接等信息。")]
        public GeneratorData generatorData;
        [Tooltip("生成要填充的磁块图。每个进入列表的单独条目都应该是要填充的地图的不同图层。")]
        public List<Tilemap> mapToFill;
        [Tooltip("通过生成要填充的给定tilemap的边界。已经放置的瓦片将被合并到原地的新一代中。")]
        public BoundsInt boundsToFill = new BoundsInt(new Vector3Int(0, 0), new Vector3Int(25, 25, 1));

        [Header("设置")]
        [Tooltip("是否在现场开始时开始生成。")]
        public bool generateOnStart = true;
        [Tooltip("当设置为true时，如果生成器遇到无法生成的区域，它不会抛出异常，而是通过更改之前设置的一些平铺图来强制生成。")]
        public bool forceful = true;
        [Tooltip("这个生成器将如何处理多层tilemap中的现有tile。此设置不影响单层tilemaps。静态:如果最初那个贴片正好适合一个独特的贴片，它只会坍缩到那个。Additive:可能会在额外的图层上添加新的瓷砖。")]
        public MultiLayeredMode multiLayeredMode;
        [Tooltip("这个生成器将如何处理未识别的瓷砖。替换:尝试用生成器认为有效的瓦片替换该瓦片。忽略:完全忽略未识别的瓦片，并围绕它生成。")]
        public UnrecognizedMode unrecognizedMode;
        [Tooltip("正值可能导致更随机的生成，而负值可能导致更一致的生成。")]
        public float temperature = 0;
        [Tooltip("有多少比例的贴图应该按随机顺序折叠，而不是折叠AI最有信心的部分。如果出现了不受欢迎的重复图案，则增加这个数字。减少这个数字可能会导致更准确的生成。")]
        [Range(0f, 1f)]
        public float randomOrder = 0.1f;

        [Header("超时")]
        [Tooltip("如果这一代花费的时间太长，是否应该中止。")]
        public bool useTimeout = true;
        [Tooltip("要等待多长时间，以秒为单位，直到代被终止。")]
        public float timeoutSeconds = 20.0f;

        [Header("动画")]
        [Tooltip("如果这是真的，地图将一次填充一个贴图而不是一次全部填充。")]
        public bool animated = false;
        [Tooltip("如果这个生成器设置为动画，每秒会放置多少个贴图。")]
        public float tilesPerSecond = 30.0f;

        public int NumUniqueTiles() { return generatorData.uniqueTiles.Length; }
        public int GetNeighborhoodRadius() { return generatorData.weights.GetNeighborhoodRadius(); }
        public int GetParameterCount() { return generatorData.weights.GetParameterCount(); }

        public IEnumerator fillCoroutine;

        private Thread asyncThread;
        private BoundsInt asyncBounds;
        private GeneratorGenerationEngine asyncGge;
        private int[] asyncMapIndicies;

        private Dictionary<TileBase, SparseSet>[] tileAtLayerToDomain;

        void Start()
        {
            SetupTileAtLayerToDomain();

            if (generateOnStart)
            {
                StartGeneration();
            }
        }

        private void SetupTileAtLayerToDomain()
        {
            if (tileAtLayerToDomain == null && generatorData != null)
            {
                tileAtLayerToDomain = new Dictionary<TileBase, SparseSet>[generatorData.layerCount];
                for (int layer = 0; layer < generatorData.layerCount; layer++)
                {
                    tileAtLayerToDomain[layer] = new Dictionary<TileBase, SparseSet>();

                    for (int i = 0; i < generatorData.uniqueTiles.Length; i++)
                    {
                        if (generatorData.uniqueTiles[i].tiles[layer] != null)
                        {
                            SparseSet outSet;

                            if (tileAtLayerToDomain[layer].TryGetValue(generatorData.uniqueTiles[i].tiles[layer], out outSet))
                            {
                                outSet.Add(i);
                            }
                            else
                            {
                                outSet = new SparseSet(generatorData.uniqueTiles.Length, false);
                                outSet.Add(i);
                                tileAtLayerToDomain[layer].Add(generatorData.uniqueTiles[i].tiles[layer], outSet);
                            }
                        }
                    }
                }
            }
        }

        /**
         * Clears the area of the mapToFill within the boundsToFill.
         */
        public void ClearBounds()
        {
            foreach (Tilemap map in mapToFill)
            {
                map.SetTilesBlock(boundsToFill, new TileBase[boundsToFill.size.x * boundsToFill.size.y]);
            }
        }

        /**
         * Starts the map generation with the given seed syncronously.
         */
        public void StartGenerationWithSeed(int seed)
        {
            Random.State before = Random.state;

            Random.InitState(seed);
            StartGeneration();

            Random.state = before;
        }

        /**
         * Starts the map generation with the given seed asynchronously.
         */
        public void StartGenerationAsyncWithSeed(int seed)
        {
            Random.State before = Random.state;

            Random.InitState(seed);
            StartGenerationAsync();

            Random.state = before;
        }

        /**
         * Starts the map generation syncronously.
         */
        public void StartGeneration()
        {
            if (!GenerationChecks())
            {
                return;
            }

            // maps each position in the grid to a dictionary containing a position of what else is in conflict, and that positions current index. If the index at that position isn't the corresponding value in the dictionary, it is not in conflict.
            SparseSet[,] domains = new SparseSet[boundsToFill.size.x, boundsToFill.size.y];

            Priority[,] priorities = new Priority[boundsToFill.size.x, boundsToFill.size.y];
            int[] mapIndicies = GetMapIndiciesAndSetDomains(domains, priorities);

            GeneratorGenerationEngine gge = new GeneratorGenerationEngine(mapIndicies, domains, priorities, boundsToFill, generatorData, new System.Random(Random.Range(int.MinValue, int.MaxValue)), temperature);

            Thread generateThread = new Thread(() => {
                mapIndicies = gge.Generate(forceful, randomOrder);
            });
            generateThread.Priority = System.Threading.ThreadPriority.Highest;
            generateThread.Start();

            System.DateTime start = System.DateTime.Now;

            while (generateThread.IsAlive)
            {
                if (useTimeout && System.DateTime.Now.Subtract(start).TotalSeconds > timeoutSeconds)
                {
                    generateThread.Abort();
                    Debug.LogError($"ABORTED. Generation time exceeded timeout maximum of {timeoutSeconds} seconds.");
                    return;
                }
            }

            if (mapIndicies != null)
            {
                if (!animated)
                {
                    FillEntireMap(mapIndicies, boundsToFill);
                }
                else
                {
                    fillCoroutine = FillMapTileByTile(mapIndicies, gge.GetCollapseOrder(), boundsToFill);
                    StartCoroutine(fillCoroutine);
                }
            }
        }

        /**
         * Starts the map generation asyncronously.
         */
        public void StartGenerationAsync()
        {
            if (!GenerationChecks())
            {
                return;
            }

            asyncBounds = boundsToFill;

            // maps each position in the grid to a dictionary containing a position of what else is in conflict, and that positions current index. If the index at that position isn't the corresponding value in the dictionary, it is not in conflict.
            SparseSet[,] domains = new SparseSet[asyncBounds.size.x, asyncBounds.size.y];

            Priority[,] priorities = new Priority[asyncBounds.size.x, asyncBounds.size.y];
            int[] mapIndicies = GetMapIndiciesAndSetDomains(domains, priorities);

            asyncGge = new GeneratorGenerationEngine(mapIndicies, domains, priorities, asyncBounds, generatorData, new System.Random(Random.Range(int.MinValue, int.MaxValue)), temperature);

            asyncThread = new Thread(() => {
                asyncMapIndicies = asyncGge.Generate(forceful, randomOrder);
            });
            asyncThread.Start();
        }

        private void Update()
        {
            if (asyncThread != null && asyncThread.Join(System.TimeSpan.Zero))
            {
                if (!animated)
                {
                    FillEntireMap(asyncMapIndicies, asyncBounds);
                }
                else
                {
                    fillCoroutine = FillMapTileByTile(asyncMapIndicies, asyncGge.GetCollapseOrder(), asyncBounds);
                    StartCoroutine(fillCoroutine);
                }

                asyncThread = null;
                asyncGge = null;
            }
        }

        public void Build(List<Tilemap> mapToFill, GeneratorData data)
        {
            this.mapToFill = new List<Tilemap>(mapToFill);
            this.generatorData = data;

            tileAtLayerToDomain = null;
        }

        /**
         * Preforms a series of checks to see if the generator is in a valid state to begin generation.
         * Returns true if the generator is good to generate, returns false if the generator is unable to generate.
         */
        private bool GenerationChecks()
        {
            if (generatorData == null)
            {
                Debug.LogError("ERROR. This generator has no generator data assigned to it.");
                return false;
            }

            if (generatorData.uniqueTiles == null || generatorData.uniqueTiles.Length == 0)
            {
                Debug.LogError("ERROR. The internal list of unique tiles is empty.");
                return false;
            }

            if (mapToFill.Count != generatorData.layerCount)
            {
                Debug.LogError($"ERROR. This generator was built with {generatorData.layerCount} layers. But this generator's mapToFill has {mapToFill.Count} layers. These layer counts must match.");
                return false;
            }

            return true;
        }

        private int[] GetMapIndiciesAndSetDomains(SparseSet[,] domains, Priority[,] priorities)
        {
            SetupTileAtLayerToDomain();

            int[] mapIndicies = new int[boundsToFill.size.x * boundsToFill.size.y];

            Dictionary<LayeredTile, int> map = new Dictionary<LayeredTile, int>(new LayeredTileComparer());
            for (int i = 0; i < generatorData.uniqueTiles.Length; i++)
            {
                map[generatorData.uniqueTiles[i]] = i;
            }

            TileBase[][] mapTiles = new TileBase[generatorData.layerCount][];
            for (int layer = 0; layer < generatorData.layerCount; layer++)
            {
                mapTiles[layer] = mapToFill[layer].GetTilesBlock(boundsToFill);
            }

            for (int x = 0; x < boundsToFill.size.x; x++)
            {
                for (int y = 0; y < boundsToFill.size.y; y++)
                {
                    SparseSet domain = null;
                    priorities[x, y] = new Priority();

                    bool foundStatic = false;
                    if (multiLayeredMode == MultiLayeredMode.Static)
                    {
                        // if this tile exists exactly as a layered tile, match it to that
                        LayeredTile thisTile = new LayeredTile(generatorData.layerCount);

                        for (int layer = 0; layer < generatorData.layerCount; layer++)
                        {
                            thisTile.tiles[layer] = mapTiles[layer][x + y * boundsToFill.size.x];
                        }

                        int tileIdx;
                        if (map.TryGetValue(thisTile, out tileIdx))
                        {
                            domain = new SparseSet(generatorData.uniqueTiles.Length, false);
                            domain.Add(tileIdx);
                            foundStatic = true;
                        }
                    }

                    int uncollapsed = -1;
                    if (!foundStatic)
                    {
                        for (int layer = 0; layer < generatorData.layerCount; layer++)
                        {
                            TileBase tile = mapTiles[layer][x + y * boundsToFill.size.x];

                            SparseSet outDomain;
                            if (tile != null && tileAtLayerToDomain[layer].TryGetValue(tile, out outDomain))
                            {
                                if (domain == null)
                                {
                                    domain = outDomain.Clone();
                                }
                                else
                                {
                                    domain.Intersect(outDomain);
                                }
                            }
                            else if (tile != null && unrecognizedMode == UnrecognizedMode.Ignore)
                            {
                                uncollapsed = -2; // -2 indicates the tile is uncollapsed, but not to be collapsed
                                if (domain == null)
                                {
                                    domain = new SparseSet(generatorData.uniqueTiles.Length, false);
                                }
                                else
                                {
                                    domain.Clear();
                                }
                            }
                        }
                    }

                    if (domain == null || domain.Count == 0)
                    {
                        if (unrecognizedMode == UnrecognizedMode.Ignore && domain != null)
                        {
                            uncollapsed = -2; // -2 indicates the tile is uncollapsed, but not to be collapsed
                        }
                        else
                        {
                            domain = new SparseSet(generatorData.uniqueTiles.Length, true);
                        }
                    }
                    else
                    {
                        priorities[x, y].SetPriority((x == 0 || y == 0 || x == boundsToFill.size.x - 1 || y == boundsToFill.size.y - 1) ? 2 : 1, domain.Clone());
                    }

                    domains[x, y] = domain;

                    if (domain.Count == 1)
                    {
                        mapIndicies[x + y * boundsToFill.size.x] = domain.GetDense(0);

                        for (int layer = 0; layer < generatorData.layerCount; layer++)
                        {
                            mapToFill[layer].SetTile(new Vector3Int(x + boundsToFill.position.x, y + boundsToFill.position.y), generatorData.uniqueTiles[domain.GetDense(0)].tiles[layer]);
                        }
                    }
                    else
                    {
                        mapIndicies[x + y * boundsToFill.size.x] = uncollapsed;
                    }
                }
            }

            return mapIndicies;
        }

        private void FillEntireMap(int[] mapIndicies, BoundsInt bounds)
        {
            for (int layer = 0; layer < generatorData.layerCount; layer++)
            {
                TileBase[] block = new TileBase[bounds.size.x * bounds.size.y];
                for (int x = 0; x < bounds.size.x; x++)
                {
                    for (int y = 0; y < bounds.size.y; y++)
                    {
                        int idx = mapIndicies[x + y * bounds.size.x];

                        if (idx >= 0)
                        {
                            block[x + y * bounds.size.x] = generatorData.uniqueTiles[idx].tiles[layer];
                        }
                        else if (idx == -2)
                        {
                            block[x + y * bounds.size.x] = mapToFill[layer].GetTile(bounds.min + new Vector3Int(x, y, 0));
                        }
                    }
                }
                mapToFill[layer].SetTilesBlock(bounds, block);
            }
        }

        private IEnumerator FillMapTileByTile(int[] mapIndicies, Vector2Int[] ordering, BoundsInt bounds)
        {
            WaitForSeconds wait = new WaitForSeconds(1.0f / tilesPerSecond);

            for (int i = 0; i < ordering.Length; i++)
            {
                Vector2Int pos = ordering[i];
                Vector3Int coordinate = new Vector3Int(pos.x + bounds.position.x, pos.y + bounds.position.y, bounds.position.z);

                for (int layer = 0; layer < generatorData.layerCount; layer++)
                {
                    int idx = mapIndicies[pos.x + pos.y * bounds.size.x];

                    if (idx >= 0)
                    {
                        mapToFill[layer].SetTile(
                            coordinate,
                            generatorData.uniqueTiles[idx].tiles[layer]);
                        mapToFill[layer].RefreshTile(coordinate);
                    }
                    else if (idx == -2)
                    {
                        mapToFill[layer].SetTile(
                            coordinate,
                            mapToFill[layer].GetTile(new Vector3Int(pos.x, pos.y, 0)));
                        mapToFill[layer].RefreshTile(coordinate);
                    }
                }
                yield return wait;
            }
        }

        void OnDrawGizmosSelected()
        {
            if (mapToFill != null)
            {
                Gizmos.color = Color.blue;

                if (boundsToFill.size.z == 0)
                {
                    boundsToFill = new BoundsInt(boundsToFill.position, new Vector3Int(boundsToFill.size.x, boundsToFill.size.y, 1));
                }

                foreach (Tilemap map in mapToFill)
                {
                    if (map != null)
                    {
                        TileSelectionGizmos.DrawBounds(map, boundsToFill);
                    }
                }
            }
        }
    }
}