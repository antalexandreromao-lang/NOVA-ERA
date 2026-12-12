using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// NOVA ERA — protótipo original de battle royale.
// Usa apenas primitives e UI runtime para continuar compatível com Unity 2019.3.
public class BattleRoyalePrototype : MonoBehaviour
{
    public float dropHeight = 45f;
    public float dropDuration = 10f;
    public float safeZoneRadius = 38f;
    public float safeZoneDamagePerSecond = 4f;

    private GameObject player;
    private BRWeaponController weapons;
    private BRHUD hud;
    private readonly List<BRLootPickup> loot = new List<BRLootPickup>();
    private float elapsed;
    private float damageTimer;
    private Vector3 landingPoint;
    private GameObject transport;
    private GameObject zoneVisual;
    private enum Phase { Transport, Drop, Combat }
    private Phase phase = Phase.Transport;

    private void Start()
    {
        player = GameObject.Find("Player");
        if (player == null)
        {
            Debug.LogWarning("BattleRoyalePrototype: GameObject 'Player' não encontrado.");
            enabled = false;
            return;
        }

        landingPoint = player.transform.position;
        weapons = player.GetComponent<BRWeaponController>();
        if (weapons == null) weapons = player.AddComponent<BRWeaponController>();
        hud = gameObject.AddComponent<BRHUD>();
        hud.Bind(this, weapons);

        CreateTransport();
        CreateSafeZone();
        CreateLoot();
        SetPlayerMovement(false);
    }

    private void Update()
    {
        if (player == null) return;
        elapsed += Time.deltaTime;

        if (phase == Phase.Transport)
        {
            if (transport != null) transport.transform.position += Vector3.right * 8f * Time.deltaTime;
            if (elapsed > 3.5f) BeginDrop();
        }
        else if (phase == Phase.Drop)
        {
            float t = Mathf.Clamp01((elapsed - 3.5f) / dropDuration);
            player.transform.position = Vector3.Lerp(landingPoint + Vector3.up * dropHeight, landingPoint + Vector3.up * 1.2f, t);
            if (t >= 1f) FinishDrop();
        }
        else
        {
            CheckSafeZone();
        }
    }

    private void BeginDrop()
    {
        phase = Phase.Drop;
        landingPoint = player.transform.position;
        player.transform.position = landingPoint + Vector3.up * dropHeight;
        if (transport != null) transport.SetActive(false);
        if (hud != null) hud.SetMessage("SALTE! Descendo para a zona urbana...");
    }

    private void FinishDrop()
    {
        phase = Phase.Combat;
        SetPlayerMovement(true);
        if (hud != null) hud.SetMessage("LOOT E SOBREVIVA");
    }

    private void SetPlayerMovement(bool active)
    {
        PlayerMovement movement = player.GetComponent<PlayerMovement>();
        BRMobileControls mobile = player.GetComponent<BRMobileControls>();
        if (Application.isMobilePlatform)
        {
            if (mobile == null) mobile = player.AddComponent<BRMobileControls>();
            if (movement != null) movement.enabled = false;
            mobile.SetCombatEnabled(active);
        }
        else if (movement != null)
        {
            movement.enabled = active;
        }
    }

    private void CheckSafeZone()
    {
        float distance = Vector3.Distance(new Vector3(player.transform.position.x, 0, player.transform.position.z), new Vector3(transform.position.x, 0, transform.position.z));
        if (distance > safeZoneRadius)
        {
            damageTimer += Time.deltaTime;
            if (damageTimer >= 1f)
            {
                damageTimer = 0f;
                Health health = player.GetComponent<Health>();
                if (health != null) health.TakeDamage(Mathf.CeilToInt(safeZoneDamagePerSecond));
            }
        }
        if (hud != null) hud.SetZone(distance <= safeZoneRadius, distance);
    }

    private void CreateTransport()
    {
        transport = GameObject.CreatePrimitive(PrimitiveType.Cube);
        transport.name = "Transport Aircraft (Prototype)";
        transport.transform.position = landingPoint + Vector3.up * (dropHeight + 8f) - Vector3.right * 35f;
        transport.transform.localScale = new Vector3(5f, 1f, 2f);
        transport.GetComponent<Renderer>().material.color = new Color(0.12f, 0.16f, 0.2f);
        GameObject wing = GameObject.CreatePrimitive(PrimitiveType.Cube);
        wing.transform.SetParent(transport.transform);
        wing.transform.localPosition = new Vector3(0, 0, 0);
        wing.transform.localScale = new Vector3(0.45f, 0.2f, 5f);
        wing.GetComponent<Renderer>().material.color = new Color(0.2f, 0.25f, 0.3f);
    }

    private void CreateSafeZone()
    {
        zoneVisual = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        zoneVisual.name = "Safe Zone Visual";
        zoneVisual.transform.position = new Vector3(transform.position.x, 0.06f, transform.position.z);
        zoneVisual.transform.localScale = new Vector3(safeZoneRadius * 2f, 0.04f, safeZoneRadius * 2f);
        zoneVisual.GetComponent<Collider>().enabled = false;
        zoneVisual.GetComponent<Renderer>().material.color = new Color(0.1f, 0.7f, 1f, 0.16f);
    }

    private void CreateLoot()
    {
        Vector3[] positions = { new Vector3(8, 1, 4), new Vector3(-10, 1, -6), new Vector3(16, 1, -12), new Vector3(-18, 1, 11), new Vector3(4, 1, 18) };
        string[] names = { "SMG", "RIFLE", "MUNIÇÃO", "COLETE", "SHOTGUN" };
        for (int i = 0; i < positions.Length; i++)
        {
            GameObject item = GameObject.CreatePrimitive(PrimitiveType.Cube);
            item.name = "Loot - " + names[i];
            item.transform.position = positions[i];
            item.transform.localScale = Vector3.one * 0.6f;
            item.GetComponent<Renderer>().material.color = i == 3 ? new Color(0.1f, 0.8f, 0.9f) : new Color(1f, 0.65f, 0.08f);
            BRLootPickup pickup = item.AddComponent<BRLootPickup>();
            pickup.itemType = i == 2 ? BRLootPickup.Type.Ammo : (i == 3 ? BRLootPickup.Type.Armor : BRLootPickup.Type.Weapon);
            pickup.weaponName = names[i];
            pickup.weaponIndex = i == 0 ? 1 : (i == 1 ? 0 : 2);
            loot.Add(pickup);
        }
    }

    public string PhaseName { get { return phase == Phase.Transport ? "AVIÃO" : phase == Phase.Drop ? "QUEDA" : "COMBATE"; } }
    public float ZoneRadius { get { return safeZoneRadius; } }
}

public class BRWeaponController : MonoBehaviour
{
    [System.Serializable]
    public class Weapon { public string name; public int ammo; public int reserve; public float fireRate; public int damage; }
    public Weapon[] weapons = {
        new Weapon { name = "RIFLE MK-I", ammo = 30, reserve = 90, fireRate = 0.11f, damage = 2 },
        new Weapon { name = "SMG VORTEX", ammo = 25, reserve = 100, fireRate = 0.07f, damage = 1 },
        new Weapon { name = "SHOTGUN 12", ammo = 8, reserve = 32, fireRate = 0.65f, damage = 5 }
    };
    public int selected;
    private float timer;
    public void FirePressed() { if (timer >= Current.fireRate) Fire(); }
    public Weapon Current { get { return weapons[selected]; } }

    private void Update()
    {
        timer += Time.deltaTime;
        if (Input.GetKeyDown(KeyCode.Alpha1)) Select(0);
        if (Input.GetKeyDown(KeyCode.Alpha2)) Select(1);
        if (Input.GetKeyDown(KeyCode.Alpha3)) Select(2);
        if (Input.GetKeyDown(KeyCode.R)) Reload();
        if (Input.GetButton("Fire1") && timer >= Current.fireRate) Fire();
    }

    public void Select(int index) { if (index >= 0 && index < weapons.Length) selected = index; }
    public void Reload() { int need = 30 - Current.ammo; int loaded = Mathf.Min(need, Current.reserve); Current.ammo += loaded; Current.reserve -= loaded; }
    private void Fire()
    {
        if (Current.ammo <= 0) { Reload(); return; }
        timer = 0; Current.ammo--;
        Ray ray = Camera.main != null ? Camera.main.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0)) : new Ray(transform.position, transform.forward);
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit, 120f))
        {
            EnemyMovement enemy = hit.collider.GetComponentInParent<EnemyMovement>();
            if (enemy != null) enemy.TakeDamage(Current.damage);
        }
    }
    public void AddAmmo(int amount) { Current.reserve += amount; }
}

public class BRLootPickup : MonoBehaviour
{
    public enum Type { Weapon, Ammo, Armor }
    public Type itemType;
    public string weaponName;
    public int weaponIndex;
    private void Update()
    {
        transform.Rotate(Vector3.up, 90f * Time.deltaTime, Space.World);
        GameObject actor = GameObject.Find("Player");
        if (actor != null && Vector3.Distance(actor.transform.position, transform.position) < 2.2f) Collect(actor);
    }
    private void OnTriggerEnter(Collider other) { Collect(other.gameObject); }
    private void OnCollisionEnter(Collision collision) { Collect(collision.gameObject); }
    private void Collect(GameObject actor)
    {
        BRWeaponController controller = actor.GetComponent<BRWeaponController>();
        if (controller == null) return;
        if (itemType == Type.Weapon) controller.Select(weaponIndex);
        else if (itemType == Type.Ammo) controller.AddAmmo(60);
        Destroy(gameObject);
    }
}

public class BRHUD : MonoBehaviour
{
    private BattleRoyalePrototype game;
    private BRWeaponController weapons;
    private string message = "PREPARE-SE";
    private bool inZone = true;
    private float distance;
    public void Bind(BattleRoyalePrototype owner, BRWeaponController controller) { game = owner; weapons = controller; }
    public void SetMessage(string value) { message = value; }
    public void SetZone(bool safe, float currentDistance) { inZone = safe; distance = currentDistance; }
    private void OnGUI()
    {
        GUI.color = Color.white;
        GUI.Box(new Rect(18, 18, 260, 115), "NOVA ERA");
        GUI.Label(new Rect(32, 48, 235, 22), message);
        GUI.Label(new Rect(32, 73, 235, 22), "Fase: " + (game == null ? "-" : game.PhaseName));
        GUI.Label(new Rect(32, 96, 235, 22), inZone ? "ZONA SEGURA" : "FORA DA ZONA! " + Mathf.RoundToInt(distance) + "m");
        if (weapons != null)
        {
            GUI.Box(new Rect(Screen.width - 260, Screen.height - 100, 240, 80), weapons.Current.name);
            GUI.Label(new Rect(Screen.width - 242, Screen.height - 70, 200, 22), weapons.Current.ammo + " / " + weapons.Current.reserve + "   [R] recarregar");
            GUI.Label(new Rect(Screen.width - 242, Screen.height - 45, 200, 22), "[1][2][3] trocar arma");
        }
        GUI.Label(new Rect(18, Screen.height - 32, 420, 22), "WASD mover | mouse mirar | clique atirar | aproxime-se do loot");
    }
}
