using System.Collections.Generic;
using UnityEngine;
using Random = System.Random;

public class ProceduralGeneration : MonoBehaviour
{
    [SerializeField, Range(1,3)] int _firstFloor = 1;
    [SerializeField, Tooltip("0 generates a fresh layout on each visit.")] int _seed;
    [SerializeField] Shader _stoneShader;
    [SerializeField] Shader _glowShader;
    [SerializeField] Shader _shaftShader;
    [SerializeField] GameObject _chest;
    [SerializeField] GameObject _spikes;
    [SerializeField] GameObject[] _guardians;
    [SerializeField] GameObject[] _treasures;

    readonly List<Mesh> meshes = new();
    readonly Chest.RewardHistory chestHistory = new();
    Material stone, glow;
    CryptAir air;
    Transform level;
    public CryptPlan Plan { get; private set; }
    public int Seed { get; private set; }

    public void Init()
    {
        stone = new Material(_stoneShader);
        glow = new Material(_glowShader);
        air = new CryptAir(_shaftShader);
        Generate();
        G.Game.GameEnd.AddListener(Generate);
    }

    void Clear()
    {
        air?.Clear();
        if (level)
        {
            level.gameObject.SetActive(false);
            Destroy(level.gameObject);
        }
        foreach (var mesh in meshes) Destroy(mesh);
        meshes.Clear();
    }

    void OnDestroy()
    {
        if (G.Game) G.Game.GameEnd.RemoveListener(Generate);
        Clear();
        Destroy(stone);
        Destroy(glow);
        air?.Dispose();
    }

    public void Generate(bool win = false)
    {
        Clear();
        int floor = Plan == null ? _firstFloor : win ? Plan.Floor % 3 + 1 : Plan.Floor;
        Seed = _seed == 0 ? UnityEngine.Random.Range(1,int.MaxValue) : _seed;
        Plan = new CryptPlan(floor,Seed);
        var random = new Random(Seed);
        level = new GameObject($"Crypt {floor} (seed {Seed})").transform;
        level.SetParent(transform,false);
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogDensity = .065f;
        RenderSettings.fogColor = floor == 1 ? new Color32(17,20,39,255) :
            floor == 2 ? new Color32(35,14,29,255) : new Color32(24,14,42,255);
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = new Color32(86,78,100,255);

        var spawn = new GameObject("SpawnPoint").transform;
        spawn.SetParent(level,false);
        spawn.tag = "SpawnPoint";
        spawn.position = CryptArchitecture.NaveSpawn(Plan);
        var architecture = new CryptArchitecture(level, floor, random, air);
        for (int i=0; i<Plan.Count; i++) architecture.Build(Plan,i,stone,meshes);
        foreach (var wing in Plan.Wings)
        {
            architecture.BuildWing(Plan,wing,stone,meshes);
            PopulateWing(wing);
        }
        architecture.Finish(glow,meshes);
        air.BakeShadows(level);
        Populate(random);
    }

    // The latch faces local +Z on the chest prefab. Aim it down the approach.
    void PlaceChest(Vector3 position, Vector3 approach)
    {
        var chest = Instantiate(_chest,position,Quaternion.LookRotation(approach-position),level);
        chest.GetComponent<Chest>().History = chestHistory;
    }

    void PopulateWing(CryptWing wing)
    {
        var origin = CryptArchitecture.WingOrigin(Plan,wing);
        var facing = Quaternion.LookRotation(CryptArchitecture.Axes[wing.Side]);
        void Place(GameObject prefab,float x,float y,float z) =>
            Instantiate(prefab,origin+facing*new Vector3(x,y,z),facing,level);

        switch (wing.Room)
        {
            case CryptRoom.Library:
                Place(_treasures[Plan.Floor-1],.52f,.64f,4.05f);
                break;
            case CryptRoom.Cemetery:
                Place(_guardians[(Plan.Floor-1)%_guardians.Length],-.74f,0,5.1f);
                Place(_treasures[9+Plan.Floor],0,.61f,6.65f);
                break;
            case CryptRoom.Treasury:
                for (int side=-1; side<=1; side+=2)
                    PlaceChest(origin+facing*new Vector3(side*1.93f,0,4.45f),origin);
                Place(_treasures[7],0,.78f,5.65f);
                break;
        }
    }

    void Populate(Random rng)
    {
        int guard = 0;
        int chests = 0;
        var loot = new List<GameObject>();
        var freeBays = new List<Vector3>();
        int spikeCount = 0;
        for (int i=0; i<Plan.Count; i++)
        {
            if (Plan.Hearth[i] || i == Plan.Exit || Plan.WingBay(i)) continue;
            Vector3 center = CryptArchitecture.Center(Plan,i);
            int degree = Plan.Degree(i);
            int wall = rng.Next(4);
            bool hasLoot = false;
            if (degree < 4)
            {
                while (Plan.Open(i,wall)) wall = (wall+1)%4;
                var dir = CryptArchitecture.Axes[wall];
                var tangent = CryptArchitecture.Axes[(wall+1)%4];
                var shelf = center + dir * (CryptArchitecture.Radius(Plan,i)-.74f);
                bool cache = degree == 1 || (degree == 3 && rng.Next(3)==0)
                    || (chests < Plan.Floor && Plan.Distance[i] >= 2);
                if (cache)
                {
                    PlaceChest(shelf+tangent*.54f,center+tangent*.54f);
                    chests++;
                }
                hasLoot = cache || rng.NextDouble()<.55f;
                if (hasLoot)
                {
                    if (loot.Count == 0) loot.AddRange(_treasures);
                    int pick = rng.Next(loot.Count);
                    // The carved face is local -Z. Keep a little variation facing the aisle.
                    var pose=Quaternion.LookRotation(dir)*Quaternion.Euler(0,rng.Next(4)*6-9,0);
                    Instantiate(loot[pick],shelf-tangent*(cache ? .56f : 0)+Vector3.up*.04f,pose,level);
                    loot.RemoveAt(pick);
                }
            }
            if (Plan.Distance[i] < 2) continue;
            bool watched = degree == 1 || rng.Next(7) < Plan.Floor+1;
            if (watched)
            {
                // Use the opposite half of the corridor, including in narrow turns.
                int side = hasLoot ? wall : 0;
                while (!hasLoot && !Plan.Open(i,side)) side++;
                Vector3 perch = center + CryptArchitecture.Axes[(side+1)%4]*.73f;
                if (hasLoot) perch -= CryptArchitecture.Axes[wall]*.68f;
                Instantiate(_guardians[guard++ % _guardians.Length],perch,Quaternion.identity,level);
            }
            else if (degree > 1)
            {
                if (!hasLoot) freeBays.Add(center);
                if (rng.Next(6) < Plan.Floor) spikeCount++;
            }
        }
        // Reserve the entire bay for spikes, including the space needed to stand
        // in front of loot. Keep the rolled count only while empty bays remain.
        while (spikeCount-- > 0 && freeBays.Count > 0)
        {
            int index = rng.Next(freeBays.Count);
            var trap = Instantiate(_spikes,freeBays[index],Quaternion.identity,level);
            trap.GetComponent<SpikesTrap>().Activate();
            freeBays.RemoveAt(index);
        }
    }
}
