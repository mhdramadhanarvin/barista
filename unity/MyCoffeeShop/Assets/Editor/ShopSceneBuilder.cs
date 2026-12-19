using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.TextCore.LowLevel;
using UnityEngine.UI;
using Object = UnityEngine.Object;

// Builds Assets/Scenes/ShopScene.unity (room shell + bar station, dollhouse cutaway) from the Sculta GLBs
// in Assets/Models, per the First Scene Layout Spec plus the measured corrections in the plan. Rows are
// Unity metres: room interior x 0..8, z 0..6, floor top y=0; back wall z=0 (behind the bar), storefront
// z=6 on layer DioramaFront (culled by the game camera). Yaw = Unity Euler Y: 0 keeps authored fronts on
// +Z, 180 turns them to the back wall, 90 to +X, -90 to -X.
// Rerun after a layout edit or a GLB rebuild: Tools > Build Shop Scene, or
//   Unity -batchmode -nographics -quit -projectPath . -executeMethod ShopSceneBuilder.Build
// Materials named in SurfaceTile get Shop/SurfaceTriplanar when ./fetch_textures.sh has been run (ApplySurfaces).
// Gameplay wiring: walking barista (Walker rig, Serve/Brew/Milk anchors), TapHint, PatienceTemplate, day/night light refs.
public static class ShopSceneBuilder
{
    const string ScenePath = "Assets/Scenes/ShopScene.unity";
    const string ProbePath = "Assets/Scenes/ShopScene/ReflectionProbe.exr";
    const string CameraPrefab = "Assets/Prefabs/MainCamera.prefab";
    const int FrontLayer = 6;                                    // TagManager slot 6 = DioramaFront
    const float Work = 0.90f, Ledge = 1.10f, Ceil = 2.40f;       // worktop / customer ledge / fixture hang
    const float LedgeZ = 2.775f, BaristaFace = 2.075f;           // long-leg ledge centre / barista face
    const float WallZ = 0.05f, LeftX = 0.05f, RightX = 7.95f;    // inside wall faces
    const float DoorX = 1.90f, FrontZ = 6f;
    const float BarX = 1.20f, TillZ = 1.60f;
    const float QueueX = LeftX + 0.25f, ExitX = BarX - 0.25f;
    const string GenDir = "Assets/Scenes/ShopScene";              // generated meshes, materials and textures
    const string SurfaceTexDir = "Assets/Textures/Surfaces";                // fetch_textures.sh output (CC0 ambientCG)
    const string FontDir = "Assets/Fonts/Caveat";

    // Triplanar look per palette material; only these get Shop/SurfaceTriplanar. tile: texture size (m);
    // detail: albedo luminance strength; rough: roughness-detail strength (smoothness varies around the palette value).
    static readonly Dictionary<string, (float tile, float detail, float rough)> SurfaceTile = new()
    {
        ["oak"] = (1.0f, 1f, 0.5f), ["walnut"] = (1.0f, 1f, 0.5f), ["concrete"] = (2.0f, 1f, 0.5f), ["marble"] = (0.8f, 1f, 0.5f),
        ["brick"] = (0.5f, 1f, 0.5f), ["tile_terracotta"] = (0.5f, 1f, 0.5f), ["leather_brown"] = (0.4f, 1f, 0.5f),
        ["paper_kraft"] = (0.4f, 1f, 0.5f), ["velvet_green"] = (0.3f, 1f, 0.5f), ["rattan"] = (0.25f, 1f, 0.5f),
        ["cloth_linen"] = (0.25f, 1f, 0.5f),
        ["cloth_burgundy"] = (0.25f, 1f, 0.5f), ["cloth_navy"] = (0.25f, 1f, 0.5f), ["cloth_mustard"] = (0.25f, 1f, 0.5f),
        ["paper_page"] = (0.2f, 0.6f, 0.5f), ["card_white"] = (0.3f, 0.3f, 0.5f),
        // Phase 0b: metal, paint, plastic, ceramic, rubber, soil, leaves; low detail so the palette colour still reads.
        ["steel_brushed"] = (0.3f, 0.3f, 0.5f), ["steel_polished"] = (0.5f, 0.2f, 0.3f), ["chrome"] = (0.5f, 0.2f, 0.3f),
        ["brass"] = (0.5f, 0.2f, 0.3f), ["aluminium_cast"] = (0.5f, 0.2f, 0.3f),
        ["paint_cream"] = (1.0f, 0.35f, 0.5f), ["paint_sage"] = (1.0f, 0.35f, 0.5f), ["paint_charcoal"] = (1.0f, 0.35f, 0.5f),
        ["plastic_black"] = (0.3f, 0.3f, 0.5f), ["bakelite"] = (0.3f, 0.3f, 0.5f),
        ["ceramic_white"] = (0.3f, 0.3f, 0.3f), ["ceramic_glaze_ink"] = (0.3f, 0.3f, 0.3f), ["stoneware_matte"] = (0.3f, 0.3f, 0.3f),
        ["grounds"] = (0.3f, 1f, 0.5f), ["rubber"] = (0.3f, 0.5f, 0.5f), ["silicone_grey"] = (0.3f, 0.5f, 0.5f),
        ["leaf_green"] = (0.15f, 0.5f, 0.5f), ["leaf_dark"] = (0.15f, 0.5f, 0.5f),   // look-dev: drop if leaves read as plaster
    };
    // Every glyph the HUD, order labels and summary can print, pre-added to dynamic SDF atlases.
    static readonly string Ascii = new string(Enumerable.Range(32, 95).Select(i => (char)i).ToArray()) + "è";

    public enum Align { Bottom, Top, Min, Back, Front, Left, Right }

    static readonly List<string> missing = new List<string>();
    static readonly List<string> fails = new List<string>();
    static readonly List<Transform> placed = new List<Transform>();
    static readonly Dictionary<string, int> counts = new Dictionary<string, int>();

    [MenuItem("Tools/Build Shop Scene")]
    public static void Build()
    {
        missing.Clear();
        fails.Clear();
        placed.Clear();
        counts.Clear();
        EnsureFrontLayer();
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        // §9 hierarchy
        var shop = new GameObject("Shop").transform;
        var shell = Node(shop, "Shell");
        var floor = Node(shell, "Floor");
        var walls = Node(shell, "Walls");
        var front = Node(shell, "DioramaFront");
        var fixtures = Node(shell, "CeilingFixtures");
        var window = Node(shell, "Window");
        var entryWindow = Node(shell, "EntryWindow");
        var bar = Node(shop, "Bar");
        var counterL = Node(bar, "CounterL");
        var prep = Node(bar, "PrepCounter");
        var props = Node(bar, "BarTopProps");
        var backWall = Node(bar, "BackWall");
        var till = Node(bar, "Till");
        var seating = Node(shop, "Seating");
        var entry = Node(shop, "Entry");
        var decor = Node(shop, "Decor");
        var characters = Node(shop, "Characters");
        var barista = Node(characters, "Barista");
        var customers = Node(characters, "Customers");
        var lighting = Node(shop, "Lighting");
        var camRoot = Node(shop, "Camera");

        // §1 shell: 48 floor tiles (tops at y=0), walls centred on their line, sage wainscot except the
        // subway tile behind the prep counter (x 2..5; 6.6k tris each, so not behind the back shelf too, §10.8).
        // Wainscot carries its own skirting; baseboards only run in front of the tile.
        for (int i = 0; i < 8; i++)
        {
            for (int j = 0; j < 6; j++)
            {
                Place(floor, "room", new Vector3(i + 0.5f, 0, j + 0.5f), 0, Align.Top, "floor_wood");
            }
            Place(walls, "room", new Vector3(i + 0.5f, 0, 0), 0, Align.Bottom, i >= 2 && i < 5 ? "wall_tile" : "wall_wainscot");
        }
        for (int j = 0; j < 6; j++)
        {
            if (j != 3 && j != 4)   // z 3..5 is the entry window below
            {
                Place(walls, "room", new Vector3(0, 0, j + 0.5f), 90, Align.Bottom, "wall_wainscot");
            }
            if (j != 1 && j != 2)   // z 1..3 is the doubled window wall below
            {
                Place(walls, "room", new Vector3(8, 0, j + 0.5f), -90, Align.Bottom, "wall_wainscot");
            }
        }
        // Right wall z 1..3: the doubled wainscot module with a 1206x1506 opening, plus shop.glb's frame
        // and glass (1200x1500, 3 mm of air all round; 10 mm recessed so the sill stays proud).
        Place(walls, "room", new Vector3(8, 0, 2.0f), -90, Align.Bottom, "wall_wainscot_window");
        var win = Place(window, "shop", new Vector3(8.04f, 0.795f, 2.0f), -90, Align.Right, "window_frame", "window_glass");
        // Left wall z 3..5 (screen-right, over the entry/queue lane): mirrored doubled-wainscot window.
        Place(walls, "room", new Vector3(0, 0, 4.0f), 90, Align.Bottom, "wall_wainscot_window");
        var entryWin = Place(entryWindow, "shop", new Vector3(-0.04f, 0.795f, 4.0f), 90, Align.Left, "window_frame", "window_glass");
        Place(walls, "room", new Vector3(0, 0, 0), 0, Align.Bottom, "wall_corner");
        Place(walls, "room", new Vector3(8, 0, 0), 0, Align.Bottom, "wall_corner");
        for (int i = 2; i < 5; i++)
        {
            Place(walls, "room", new Vector3(i + 0.5f, 0, WallZ), 0, Align.Back, "baseboard");
        }

        // Storefront (z=6), culled by the game camera. ponytail: 1 m panels only on slots clear of the door
        // (x 1.4..2.4) and window (x 5.0..6.2); the gaps need filler panels the kit lacks (open item B6).
        foreach (var i in new[] { 0, 3, 4, 7 })
        {
            Place(front, "shop", new Vector3(i + 0.5f, 0, 6), 180, Align.Bottom, "wall_panel");
        }
        var door = Node(shell, "Door");
        door.position = new Vector3(DoorX, 0, FrontZ);
        var doorGroup = Place(door, "shop", door.position, 180, Align.Bottom, "cafe_door_frame", "cafe_door");
        var lb = Bnd(doorGroup, "cafe_door");
        var hinge = Node(doorGroup, "DoorHinge");
        hinge.position = new Vector3(lb.min.x, 0, lb.center.z);
        doorGroup.Find("cafe_door").SetParent(hinge, true);
        foreach (var t in hinge.GetComponentsInChildren<Transform>(true))
        {
            GameObjectUtility.SetStaticEditorFlags(t.gameObject, 0);
        }
        Place(front, "shop", new Vector3(5.6f, 0.9f, 6), 180, Align.Bottom, "window_frame", "window_glass");

        // §3.1 L counter (customer side +Z) + 4 stools on its authored seat anchors.
        var counter = Place(counterL, "counter", new Vector3(BarX, 0, 0.30f), 0, Align.Min, "bar_counter_l");
        for (int s = 0; s < 4; s++)
        {
            Place(counterL, "counter", new Vector3(2.80f + s * 0.6f, 0, 3.10f), 0, Align.Bottom, "bar_stool_high");
        }

        // §3.2 prep counter, turned 180 so drawers and sink face the barista; fluted front to the wall.
        var prepCounter = Place(prep, "bar", new Vector3(3.35f, 0, 0.06f), 180, Align.Back,
            "bar_counter", "bar_sink", "bar_faucet", "bar_faucet_lever", "bar_drip_rinser", "bar_drawer_1", "bar_drawer_2");
        // §3.3 load-out: machine (group heads to the barista), grinder, knock box, tamp station, pitcher.
        var machine = Place(prep, "espresso", new Vector3(2.62f, Work, 0.10f), 0, Align.Back,
            "esp_feet", "esp_body", "esp_drip_tray", "esp_gauge", "esp_gauge_needle_boiler", "esp_gauge_needle_pump",
            "esp_lever_1", "esp_lever_2", "esp_steam_knob", "esp_steam_wand", "esp_water_spout");
        Place(prep, "espresso", TopOf(machine, "esp_drip_tray"), 0, Align.Bottom, "shot_glass", "shot_glass_coffee", "shot_glass_crema");
        Place(prep, "espresso", new Vector3(3.22f, Work, 0.10f), 0, Align.Back,
            "grinder_body", "grinder_hopper", "grinder_dial", "grinder_display", "grinder_beans");
        Place(prep, "bar", new Vector3(3.50f, Work, 0.33f), 0, Align.Bottom, "bar_knockbox");
        var mat = Place(prep, "bar", new Vector3(3.80f, Work, 0.25f), 0, Align.Bottom, "bar_tamp_mat");
        Place(prep, "espresso", TopOf(mat), 0, Align.Bottom, "tamper");
        Place(prep, "espresso", new Vector3(3.80f, Work, 0.50f), 0, Align.Bottom, "portafilter", "pf_basket");
        var pitcher = Place(prep, "espresso", new Vector3(3.50f, Work, 0.58f), 0, Align.Bottom, "milk_pitcher", "milk_pitcher_milk", "milk_pitcher_foam");

        // §3.4 customer ledge (z 2.575..2.975, top 1.10); ticket rail on the upstand's barista face.
        Place(props, "furn", new Vector3(2.10f, Ledge, LedgeZ), 0, Align.Bottom, "napkin_holder");
        Place(props, "pos", new Vector3(2.55f, Ledge, LedgeZ), 0, Align.Bottom, "condiment_caddy");
        Place(props, "pos", new Vector3(3.10f, Ledge, LedgeZ), 0, Align.Bottom, "straw_caddy");
        Place(props, "pos", new Vector3(4.35f, Ledge, LedgeZ), 0, Align.Bottom, "menu_stand");
        Place(props, "pos", new Vector3(4.90f, Ledge, LedgeZ), 0, Align.Bottom, "service_bell");
        Place(props, "pos", new Vector3(3.30f, 0.92f, 2.575f), 180, Align.Front, "ticket_rail");
        // Short-leg worktop (x 1.60..2.10): pour-over kit moved off the full prep counter.
        var scale = Place(props, "tools", new Vector3(1.85f, Work, 0.45f), 0, Align.Bottom, "scale", "scale_platform", "scale_display");
        Place(props, "tools", TopOf(scale, "scale_platform"), 90, Align.Bottom, "kettle_body", "kettle_lid", "kettle_handle", "kettle_water");
        Place(props, "tools", new Vector3(1.85f, Work, 0.98f), 0, Align.Bottom, "timer");
        Place(props, "tools", new Vector3(1.85f, Work, 1.18f), 90, Align.Bottom, "hand_grinder", "hand_grinder_crank");

        // §3.5 till: drawer + tablet on the short-leg worktop facing the barista (+X); EDC (card inserted) on the ledge.
        // Card reader removed; its 3.8k tris plus the new 10.9k till props put the scene 6.9k over budget.
        var drawer = Place(till, "till", new Vector3(1.86f, Work, TillZ), 90, Align.Bottom, "cash_drawer", "cash_drawer_tray");
        Place(till, "till", TopOf(drawer, "cash_drawer"), 90, Align.Bottom, "tablet_stand", "tablet");   // drawer and tablet face the barista (editor edit, Run 6)
        Place(till, "till", new Vector3(1.421f, Ledge, TillZ), 90, Align.Bottom, "edc_terminal", "edc_card");
        Place(till, "till", new Vector3(1.401f, Ledge, 1.084f), 308, Align.Bottom, "qris_stand");
        Place(till, "pos", new Vector3(1.85f, Work, 0.75f), -90, Align.Bottom, "receipt_printer", "receipt_paper");
        Place(till, "promo", new Vector3(1.40f, Ledge, 1.36f), 0, Align.Bottom, "flyer_stack");
        Place(till, "plants", new Vector3(1.40f, Ledge, 0.70f), 0, Align.Bottom, "plant_succulent", "plant_succulent_foliage");

        // §4 back wall: racks over machine and sink, the chalk menu between them behind the barista, and the
        // wall-mounted back shelf (tops 1.24 / 1.81 / 2.38).
        Place(backWall, "rack", new Vector3(2.10f, 1.55f, WallZ), 0, Align.Back, "wall_rack_cup");
        Place(backWall, "rack", new Vector3(4.45f, 1.50f, WallZ), 0, Align.Back, "wall_rack_pipe");
        var board = Place(backWall, "decor", new Vector3(3.25f, 1.45f, WallZ), 0, Align.Back, "menu_chalkboard");
        AddChalkMenu(board);
        Place(backWall, "bar", new Vector3(6.15f, 1.20f, WallZ), 0, Align.Back, "bar_backshelf");
        foreach (var x in new[] { 5.5f, 5.9f, 6.3f, 6.744f })
        {
            Place(backWall, "beans", new Vector3(x, 1.81f, 0.20f), 0, Align.Bottom, "bean_jar", "bean_jar_lid", "bean_jar_beans");
        }
        Place(backWall, "beans", new Vector3(5.45f, 1.24f, 0.20f), 0, Align.Bottom, "bean_bag");
        Place(backWall, "beans", new Vector3(5.80f, 1.24f, 0.20f), 0, Align.Bottom, "bean_bag");
        Place(backWall, "beans", new Vector3(6.20f, 1.24f, 0.20f), 0, Align.Bottom, "filter_stack");
        Place(backWall, "stock", new Vector3(6.55f, 1.24f, 0.20f), 0, Align.Bottom, "cup_sleeve_stack");
        Place(backWall, "stock", new Vector3(6.90f, 1.24f, 0.20f), 0, Align.Bottom, "napkin_stack");
        // plant_pothos dropped: on the top shelf it pokes above the 2.40 wall top (B8) and costs 6k tris (§10.8).

        // §6.1 right seating zone, kept >= 1.0 m clear of the pocket exit at x 5.05.
        var rug = Place(seating, "furn", new Vector3(7.00f, 0, 1.75f), 0, Align.Bottom, "cafe_rug");
        var table4 = Place(seating, "table", new Vector3(7.00f, 0, 1.75f), 90, Align.Bottom, "table_rect_4");
        Place(seating, "games", TopOf(table4) + new Vector3(0, 0, 0.10f), 0, Align.Bottom, "chess_board");
        Place(seating, "games", TopOf(table4) + new Vector3(0, 0, 0.45f), 0, Align.Bottom, "playing_cards_fan");
        foreach (var z in new[] { 1.40f, 2.10f })
        {
            Place(seating, "seat", new Vector3(6.40f, 0, z), 90, Align.Bottom, "chair_bistro");
            Place(seating, "seat", new Vector3(7.60f, 0, z), -90, Align.Bottom, "chair_bistro");
        }
        Place(seating, "plants", TopOf(table4) + new Vector3(0, 0, -0.30f), 0, Align.Bottom, "plant_snake", "plant_snake_foliage");
        // tissue_popup dropped: its tuft alone is 3.4k tris and pushes the scene over 180k (§10.8).
        Place(seating, "seat", new Vector3(RightX, 0, 3.90f), -90, Align.Right, "sofa_banquette");
        var table2 = Place(seating, "table", new Vector3(6.85f, 0, 3.90f), 0, Align.Bottom, "table_square_2");
        Place(seating, "lights", TopOf(table2) + new Vector3(0.12f, 0, -0.10f), 0, Align.Bottom, "table_lamp", "table_lamp_bulb");
        Place(seating, "decor", TopOf(table2) + new Vector3(-0.12f, 0, 0.12f), 0, Align.Bottom, "book_stack");
        Place(seating, "games", TopOf(table2) + new Vector3(0.15f, 0, 0.18f), 0, Align.Bottom, "onu_cards");
        Place(seating, "seat", new Vector3(6.15f, 0, 3.90f), 90, Align.Bottom, "chair_rattan");

        // §6.2 entry and queue (left aisle x 0.05..1.20); door-swing zone kept clear (B5). Posts/rope line the
        // queue lane at x 0.62; the exit lane at x 0.95 runs inside them.
        Place(entry, "pos", new Vector3(0.62f, 0, 2.70f), 0, Align.Bottom, "queue_post");
        Place(entry, "pos", new Vector3(0.62f, 0, 4.18f), 0, Align.Bottom, "queue_post");
        Place(entry, "pos", new Vector3(0.62f, 0.875f, 3.44f), 90, Align.Bottom, "queue_rope");
        Place(entry, "promo", new Vector3(2.90f, 0, 5.45f), 10, Align.Bottom, "a_frame_sign");
        Place(entry, "clean", new Vector3(4.80f, 0, 0.06f), 0, Align.Back, "wet_floor_sign");
        Place(entry, "clean", new Vector3(4.60f, 0, 5.60f), 0, Align.Bottom, "trash_bin", "trash_bin_lid");

        // §6.3 plants and wall decor.
        Place(decor, "plants", new Vector3(3.70f, 0, 5.60f), 0, Align.Bottom, "plant_fiddle", "plant_fiddle_foliage");
        Place(decor, "plants", new Vector3(5.60f, 0, 5.55f), 0, Align.Bottom, "planter_trough", "planter_trough_foliage");
        // Smaller succulent foliage keeps a plant at the entry while preserving the 180k triangle budget.
        Place(decor, "plants", new Vector3(7.35f, 0, 5.40f), 0, Align.Bottom, "plant_succulent", "plant_succulent_foliage");
        Place(decor, "decor", new Vector3(RightX, 0, 0.55f), -90, Align.Right, "book_rack");
        var shelf = Place(decor, "rack", new Vector3(RightX, 1.55f, 3.90f), -90, Align.Right, "wall_shelf_floating");
        Place(decor, "games", new Vector3(7.62f, 0.376f, 0.25f), -90, Align.Bottom, "stack_tower_box");
        Place(decor, "games", new Vector3(7.62f, 0.376f, 0.48f), -90, Align.Bottom, "onu_box");
        Place(decor, "games", new Vector3(7.62f, 0.732f, 0.24f), -90, Align.Bottom, "stack_tower");
        Place(decor, "games", new Vector3(7.62f, 0.732f, 0.40f), -90, Align.Bottom, "card_box_red");
        Place(decor, "games", new Vector3(7.62f, 0.732f, 0.56f), -90, Align.Bottom, "card_box_black");
        Place(decor, "plants", TopOf(shelf) + new Vector3(0, 0, -0.20f), 0, Align.Bottom, "plant_herb", "plant_herb_foliage");
        Place(decor, "decor", TopOf(shelf) + new Vector3(0, 0, 0.22f), 0, Align.Bottom, "vase");
        Place(decor, "decor", new Vector3(LeftX, 1.60f, 0.78f), 90, Align.Left, "wall_clock", "wall_clock_hand_h", "wall_clock_hand_m");
        foreach (var z in new[] { 1.00f, 5.20f })
        {
            Place(decor, "lights", new Vector3(RightX, 1.90f, z), -90, Align.Right, "wall_sconce", "wall_sconce_bulb");
        }
        // Left wall (queue lane, screen-right): sconces between the clock and the entry window and by the door,
        // lit, plus a porch light just outside the door; they ramp up after 16:00 like every lamp, so the way in stays lit.
        foreach (var z in new[] { 2.30f, 5.50f })
        {
            var sconce = Place(decor, "lights", new Vector3(LeftX, 1.90f, z), 90, Align.Left, "wall_sconce", "wall_sconce_bulb");
            AddLight(lighting, sconce.name + " Light", LightType.Point, Bnd(sconce, "wall_sconce_bulb").center + new Vector3(0.10f, 0, 0), 1.6f, 3.5f);
        }
        AddLight(lighting, "Porch Light", LightType.Point, new Vector3(DoorX, 2.30f, FrontZ + 0.40f), 2.2f, 4f);

        // §3.6 characters: barista idles at the serve anchor; at runtime BaristaStation walks it to the till, machine and pitcher.
        var baristaWalker = Walker(barista, "barista");
        baristaWalker.name = "Barista";
        baristaWalker.transform.position = new Vector3(3.30f, 0, 1.30f);
        Anchor(barista, "BaristaAnchorServe", new Vector3(3.30f, 0, 1.30f), 0);
        Anchor(barista, "BaristaAnchorBrew", new Vector3(2.62f, 0, 1.05f), 180);
        Anchor(barista, "BaristaAnchorTill", new Vector3(BarX + 1.25f, 0, TillZ), 270);   // behind the short leg, facing OrderPoint
        Anchor(barista, "BaristaAnchorMilk", new Vector3(3.50f, 0, 1.05f), 180);           // in front of the pitcher
        // First customer loop: in from the door, queue along the left wall, order at the till, back out.
        // Spawns and despawns happen off-screen (checked in Validate), 4-10 s apart.
        var spawner = customers.gameObject.AddComponent<CustomerSpawner>();
        Ui.Font = UiFont(Ascii);
        Ui.Accent = ChalkFont(Ascii);
        Ui.Round = Ui.RoundSprite();
        Ui.Ring = Ui.SdfSprite("UiRing", Ui.RingDist, 2, Vector4.zero);
        Ui.IconDay = Ui.SdfSprite("UiIconDay", Ui.DayDist, 2, Vector4.zero);
        Ui.IconClock = Ui.SdfSprite("UiIconClock", Ui.ClockDist, 2, Vector4.zero);
        Ui.IconCoin = Ui.SdfSprite("UiIconCoin", Ui.CoinDist, 2, Vector4.zero);
        spawner.template = Walker(customers, "customer");
        spawner.template.name = "CustomerTemplate";
        spawner.template.gameObject.SetActive(false);
        spawner.patienceTemplate = PatienceTemplate(customers, Ui.Font);
        var doorComp = door.gameObject.AddComponent<ShopDoor>();
        doorComp.leaf = hinge;
        doorComp.watch = customers;
        doorComp.openClips = AssetDatabase.FindAssets("doorOpen t:AudioClip", new[] { "Assets/Audio/Door" })
            .Select(g => AssetDatabase.LoadAssetAtPath<AudioClip>(AssetDatabase.GUIDToAssetPath(g))).ToArray();
        doorComp.closeClips = AssetDatabase.FindAssets("doorClose t:AudioClip", new[] { "Assets/Audio/Door" })
            .Select(g => AssetDatabase.LoadAssetAtPath<AudioClip>(AssetDatabase.GUIDToAssetPath(g))).ToArray();
        if (doorComp.openClips.Length == 0 || doorComp.closeClips.Length == 0)
        {
            fails.Add("no door clips in Assets/Audio/Door");
        }
        CameraAudio(door.GetComponent<AudioSource>());
        // Route points are scene objects derived from the door/bar constants: door-side points are parented
        // under Shell/Door, bar-side points under Bar/Till, so dragging either moves its waypoints; the
        // spawner reads .position at runtime and orderPoint's Y rotation is the facing yaw.
        spawner.entryPath = new[]
        {
            Point(door, "Entry_0_Spawn", new Vector3(DoorX, 0, FrontZ + 2.0f)),
            Point(door, "Entry_1_Inside", new Vector3(DoorX, 0, FrontZ - 1.0f)),
            Point(door, "Entry_2_LaneHead", new Vector3(QueueX, 0, FrontZ - 1.0f)),
        };
        spawner.queueSlots = new[]
        {
            Point(till, "Slot_0", new Vector3(QueueX, 0, TillZ + 0.70f)),
            Point(till, "Slot_1", new Vector3(QueueX, 0, TillZ + 1.40f)),
            Point(till, "Slot_2", new Vector3(QueueX, 0, TillZ + 2.10f)),
            Point(till, "Slot_3", new Vector3(QueueX, 0, TillZ + 2.80f)),
        };
        spawner.orderPoint = Point(till, "OrderPoint", new Vector3(BarX - 0.35f, 0, TillZ), 90);
        spawner.exitPath = new[]
        {
            Point(till, "Exit_0", new Vector3(ExitX, 0, TillZ + 0.35f)),
            Point(door, "Exit_1", new Vector3(ExitX, 0, FrontZ - 1.2f)),
            Point(door, "Exit_2_Inside", new Vector3(DoorX, 0, FrontZ - 1.0f)),
            Point(door, "Exit_3_Spawn", new Vector3(DoorX, 0, FrontZ + 2.0f)),
        };
        for (int s = 0; s < 4; s++)
        {
            Anchor(customers, $"SeatAnchor_Stool_{s}", new Vector3(2.80f + s * 0.6f, 0, 3.10f), 180);
        }
        Anchor(customers, "SeatAnchor_Table4_0", new Vector3(6.40f, 0, 1.40f), 90);
        Anchor(customers, "SeatAnchor_Table4_1", new Vector3(6.40f, 0, 2.10f), 90);
        Anchor(customers, "SeatAnchor_Table4_2", new Vector3(7.60f, 0, 1.40f), -90);
        Anchor(customers, "SeatAnchor_Table4_3", new Vector3(7.60f, 0, 2.10f), -90);
        Anchor(customers, "SeatAnchor_Rattan_0", new Vector3(6.15f, 0, 3.90f), 90);

        // §7 ceiling fixtures: two butted 1.5 m tracks over the ledge (5 heads, inner 40 / outer 45) and one over the prep
        // counter (3 heads at 60 plus an end head aimed at the short-leg pour-over kit); a globe pendant over each
        // table and a cage pendant over the till.
        foreach (var (tx, z, aimY, aimZ, xs) in new[] {
            (3.10f, 2.20f, Ledge, LedgeZ, new[] { 2.60f, 3.10f, 3.55f }),
            (4.60f, 2.20f, Ledge, LedgeZ, new[] { 4.15f, 4.75f }),
            (3.10f, 0.90f, Work, 0.40f, new[] { 2.40f, 2.60f, 3.10f, 3.55f }) })
        {
            var track = Place(fixtures, "lights", new Vector3(tx, Ceil, z), 0, Align.Top, "spot_track");
            var trackBottom = Bnd(track).min.y - 0.003f;   // SPEC: adaptor 3 mm below the rail
            foreach (var x in xs)
            {
                var head = Place(fixtures, "lights", new Vector3(x, trackBottom, z), 0, Align.Top, "spot_head");
                var spot = AddLight(lighting, head.name + " Light", LightType.Spot, Bnd(head).center, 2.5f, 4f);
                bool tools = x < 2.5f;   // prep-track end head: lights the short-leg tools (x 1.85, z 0.45..1.18)
                spot.spotAngle = z < 1 ? 60 : 45;
                if (z > 1)
                {
                    spot.innerSpotAngle = 40;
                }
                spot.transform.LookAt(tools ? new Vector3(1.85f, Work, 0.80f) : new Vector3(x, aimY, aimZ));
            }
        }
        foreach (var p in new[] { new Vector3(7.00f, Ceil, 1.75f), new Vector3(6.85f, Ceil, 3.90f) })
        {
            var pendant = Place(fixtures, "lights", p, 0, Align.Top, "pendant_globe", "pendant_globe_bulb");
            AddLight(lighting, pendant.name + " Light", LightType.Point, Bnd(pendant, "pendant_globe_bulb").center, 2f, 3f);
        }
        // Till task light; like every lamp it brightens after 16:00, so the bar stays lit at night.
        var cage = Place(fixtures, "lights", new Vector3(1.85f, Ceil, TillZ), 0, Align.Top, "pendant_cage", "pendant_cage_bulb");
        AddLight(lighting, cage.name + " Light", LightType.Point, Bnd(cage, "pendant_cage_bulb").center, 2f, 3f);

        // Sun from the camera side (front, slightly -X) so bar fronts and the back wall are lit.
        RenderSettings.skybox = AssetDatabase.GetBuiltinExtraResource<Material>("Default-Skybox.mat");
        RenderSettings.ambientMode = AmbientMode.Skybox;
        RenderSettings.ambientIntensity = 0.8f;   // guideline max: the x=0 wall faces away from the sun
        var sun = AddLight(lighting, "Directional Light", LightType.Directional, new Vector3(4, 5, 3), 1.1f, 0);
        sun.color = new Color(1f, 0.957f, 0.839f);
        sun.shadows = LightShadows.Soft;
        sun.transform.rotation = Quaternion.Euler(50, 160, 0);
        var probe = new GameObject("Reflection Probe").AddComponent<ReflectionProbe>();
        probe.transform.SetParent(lighting, false);
        probe.transform.position = new Vector3(4, 1.2f, 3);
        probe.size = new Vector3(8, 2.4f, 6);
        probe.mode = ReflectionProbeMode.Custom;   // baked once by Capture(); null until then
        probe.customBakedTexture = AssetDatabase.LoadAssetAtPath<Texture>(ProbePath);
        var volume = new GameObject("Global Volume").AddComponent<Volume>();
        volume.transform.SetParent(lighting, false);
        volume.isGlobal = true;
        volume.sharedProfile = AssetDatabase.LoadAssetAtPath<VolumeProfile>("Assets/Settings/ShowroomVolume.asset");

        // Sun through the right-wall window: backdrop, light shaft, floor patch, warm spot, dust (all faked,
        // because URP Mobile has no volumetrics and additional lights cast no shadows). Same for the entry window.
        AddSunshine(window, lighting, Bnd(win, "window_glass"), Bnd(rug).max.y + 0.003f);
        window.Find("Sun Shaft").localPosition = new Vector3(0, -0.004f, 0);   // editor nudge (Run 6)
        AddSunshine(entryWindow, lighting, Bnd(entryWin, "window_glass"), 0.003f, -1, "Entry");

        // Tap-to-serve: the machine and pitcher take taps; each recipe's cup waits inactive on the ledge serve spot
        // (under Characters: it moves, so no static batching and outside the tris budget) until BaristaStation clones it.
        var serve = Point(till, "ServeSpot", new Vector3(1.40f, Ledge, 1.85f));
        var station = bar.gameObject.AddComponent<BaristaStation>();
        station.brewClip = BarClip("espressoBrew");
        station.steamClip = BarClip("milkSteam");
        station.bellClip = BarClip("serviceBell");
        CameraAudio(station.GetComponent<AudioSource>());
        station.machine = TapBox(machine);
        station.pitcher = TapBox(pitcher);
        var drinks = Node(characters, "Drinks");
        station.cups = Menu.Recipes.Select(r =>
        {
            var cup = Place(drinks, "cups", serve.position, 0, Align.Bottom, r.cup);
            TapBox(cup);
            foreach (var t in cup.GetComponentsInChildren<Transform>(true))
            {
                GameObjectUtility.SetStaticEditorFlags(t.gameObject, 0);   // it moves: no static batching
            }
            cup.gameObject.SetActive(false);
            return cup.gameObject;
        }).ToArray();
        spawner.station = station;
        station.barista = baristaWalker;
        station.idleAnchor = barista.Find("BaristaAnchorServe");
        station.tillAnchor = barista.Find("BaristaAnchorTill");
        station.brewAnchor = barista.Find("BaristaAnchorBrew");
        station.milkAnchor = barista.Find("BaristaAnchorMilk");
        var hint = new GameObject("TapHint", typeof(RectTransform)).AddComponent<TextMeshPro>();
        hint.transform.SetParent(characters, false);
        hint.font = Ui.Font;
        hint.text = "?";
        hint.fontSize = 2.5f;
        hint.fontStyle = FontStyles.Bold;
        hint.color = UiTheme.Brass;
        hint.outlineWidth = 0.2f;
        hint.outlineColor = UiTheme.Ink;
        hint.alignment = TextAlignmentOptions.Center;
        hint.rectTransform.sizeDelta = new Vector2(0.4f, 0.4f);
        hint.gameObject.AddComponent<FaceCamera>();
        hint.gameObject.SetActive(false);
        station.hint = hint;
        var tapMat = Additive("TapGlow", Ui.Ring.texture, new Color(UiTheme.Brass.r, UiTheme.Brass.g, UiTheme.Brass.b, 0.6f));
        Transform TapQuad(string name)
        {
            var q = GameObject.CreatePrimitive(PrimitiveType.Quad);
            var qc = q.GetComponent<Collider>();
            if (qc != null)
            {
                Object.DestroyImmediate(qc);
            }
            q.name = name;
            q.transform.SetParent(characters, false);
            q.transform.localRotation = Quaternion.Euler(90, 0, 0);
            var qr = q.GetComponent<MeshRenderer>();
            qr.sharedMaterial = tapMat;
            qr.shadowCastingMode = ShadowCastingMode.Off;
            qr.receiveShadows = false;
            q.gameObject.SetActive(false);
            return q.transform;
        }
        station.glow = TapQuad("TapGlow");
        station.ripple = TapQuad("TapRipple");
        spawner.day = BuildUI(spawner, station);
        ValidateUI(spawner.day, spawner.day.GetComponent<DebugPanel>(), station);

        // §8 camera: fixed diorama view looking -Z, pulled in close (Run 7: wall tops may clip); storefront layer culled.
        var camGo = new GameObject("MainCamera");
        camGo.transform.SetParent(camRoot, false);
        camGo.tag = "MainCamera";
        camGo.transform.SetPositionAndRotation(new Vector3(4.00f, 7.714f, 7.92f), Quaternion.Euler(56, 180, 0));
        var cam = camGo.AddComponent<Camera>();
        cam.nearClipPlane = 0.3f;
        cam.farClipPlane = 60;
        cam.cullingMask = ~(1 << FrontLayer);
        cam.GetUniversalAdditionalCameraData().renderPostProcessing = true;
        camGo.AddComponent<AudioListener>();
        var rig = camGo.AddComponent<ShopCameraRig>();
        cam.fieldOfView = rig.verticalFov;

        // Storefront: own layer, no shadows (it would darken the entry floor while invisible).
        foreach (var t in front.GetComponentsInChildren<Transform>(true))
        {
            t.gameObject.layer = FrontLayer;
        }
        foreach (var r in front.GetComponentsInChildren<Renderer>(true))
        {
            r.shadowCastingMode = ShadowCastingMode.Off;
        }

        // Day/night: DayManager dims the sun and window lights, turns the window skies to sunset then night and fades the sun beams; brightens the other lights after 16:00.
        var lights = lighting.GetComponentsInChildren<Light>();
        spawner.day.sun = lights.First(l => l.type == LightType.Directional);
        spawner.day.windowSuns = lights.Where(l => l.name.EndsWith("Window Sun Light")).ToArray();
        spawner.day.lamps = lights.Where(l => l.type != LightType.Directional && !spawner.day.windowSuns.Contains(l)).ToArray();
        var shellR = shell.GetComponentsInChildren<Renderer>(true);
        spawner.day.skies = shellR.Where(r => r.name == "Outdoor Backdrop").ToArray();
        spawner.day.sunFx = shellR.Where(r => r.name is "Sun Shaft" or "Sun Patch" or "Sun Dust").ToArray();
        if (spawner.day.skies.Length != 2 || spawner.day.sunFx.Length != 6)
        {
            fails.Add($"expected 2 sky backdrops and 6 sun fx renderers, got {spawner.day.skies.Length}/{spawner.day.sunFx.Length}");
        }
        if (spawner.day.windowSuns.Length != 2)
        {
            fails.Add("expected 2 window sun lights");
        }

        ApplySurfaces();

        // §10.5: report every missing part name at once, before anything is saved.
        if (missing.Count > 0)
        {
            throw new Exception("ShopSceneBuilder: missing GLB parts (stop, don't substitute):\n  " + string.Join("\n  ", missing));
        }

        Directory.CreateDirectory(Path.GetDirectoryName(CameraPrefab));
        PrefabUtility.SaveAsPrefabAssetAndConnect(camGo, CameraPrefab, InteractionMode.AutomatedAction);
        EditorSceneManager.SaveScene(scene, ScenePath);
        var scenes = EditorBuildSettings.scenes.Where(s => s.path != ScenePath).ToList();
        scenes.Insert(0, new EditorBuildSettingsScene(ScenePath, true));
        EditorBuildSettings.scenes = scenes.ToArray();

        Validate(shop, shell, front, counter, prepCounter, door, hinge, cam, rig);
        if (fails.Count > 0)
        {
            throw new Exception($"ShopSceneBuilder: {fails.Count} check(s) failed (scene saved for inspection):\n  " + string.Join("\n  ", fails));
        }
    }

    // §10 assertions. Appends to `fails`; Build throws after saving so the failing scene can be inspected.
    static void Validate(Transform shop, Transform shell, Transform front, Transform counter, Transform prepCounter, Transform door, Transform hinge, Camera cam, ShopCameraRig rig)
    {
        var characters = shop.Find("Characters");

        // L counter where the measured layout needs it (everything else is derived from this).
        var l = Bnd(counter);
        if ((l.min - new Vector3(1.20f, 0, 0.30f)).magnitude > 0.002f || (l.max - new Vector3(5.05f, 1.10f, 2.975f)).magnitude > 0.002f)
        {
            fails.Add($"bar_counter_l bbox {l.min:F3}..{l.max:F3}, expected (1.200, 0.000, 0.300)..(5.050, 1.100, 2.975)");
        }

        // 1. Floor footprints: no two floor-standing XZ AABBs intersect. The L counter uses its two leg
        // bodies (stools tuck under the ledge overhang); the door-swing disc is reserved (B5).
        var items = placed
            .Where(t => !t.IsChildOf(shell) && !t.IsChildOf(characters) && !t.name.StartsWith("cafe_rug")
                        && t != counter && Bnd(t).min.y < 0.01f)
            .Select(t => (name: t.name, r: XZ(Bnd(t))))
            .ToList();
        items.Add(("bar_counter_l long leg", Rect.MinMaxRect(1.45f, 2.075f, 5.05f, 2.725f)));
        items.Add(("bar_counter_l short leg", Rect.MinMaxRect(1.45f, 0.30f, 2.10f, BaristaFace - 0.01f)));
        var doorZone = Rect.MinMaxRect(DoorX - 0.5f, FrontZ - 0.9f, DoorX + 0.5f, FrontZ);
        items.Add(("door swing zone", doorZone));
        for (int i = 0; i < items.Count; i++)
        {
            for (int j = i + 1; j < items.Count; j++)
            {
                if (items[i].r.Overlaps(items[j].r))
                {
                    fails.Add($"overlap: {items[i].name} {items[i].r} x {items[j].name} {items[j].r}");
                }
            }
        }

        // 2. Aisles.
        var pocket = BaristaFace - Bnd(prepCounter).max.z;
        var queue = l.min.x - LeftX;
        var exit = items.Where(i => i.r.xMin >= 5.05f && i.r.yMax > 0.73f && i.r.yMin < BaristaFace)
            .Select(i => i.r.xMin).DefaultIfEmpty(RightX).Min() - 5.05f;
        if (pocket < 1.30f) fails.Add($"barista pocket depth {pocket:F3} < 1.30");
        if (queue < 1.10f) fails.Add($"queue aisle {queue:F3} < 1.10");
        if (exit < 1.0f) fails.Add($"pocket exit width {exit:F3} < 1.0");

        // 3. Camera fit (close diorama view, Run 7): floor corners on screen (no margin; wall tops may crop),
        // L counter top and door frame corners inside NDC with a 2 % margin.
        var floorPts = new[] { new Vector3(0, 0, 0), new Vector3(8, 0, 0), new Vector3(0, 0, 6), new Vector3(8, 0, 6) };
        var pts = new List<Vector3>();
        pts.AddRange(new[] { new Vector3(l.min.x, l.max.y, l.min.z), new Vector3(l.max.x, l.max.y, l.min.z),
            new Vector3(l.min.x, l.max.y, l.max.z), new Vector3(l.max.x, l.max.y, l.max.z) });
        pts.AddRange(new[] { new Vector3(DoorX - 0.5f, 0, FrontZ), new Vector3(DoorX + 0.5f, 0, FrontZ),
            new Vector3(DoorX - 0.5f, 2.2f, FrontZ), new Vector3(DoorX + 0.5f, 2.2f, FrontZ) });
        foreach (var aspect in new[] { 16f / 9, 19.5f / 9, 4f / 3 })
        {
            cam.aspect = aspect;
            cam.fieldOfView = rig.FovFor(aspect);
            foreach (var p in floorPts)
            {
                var v = cam.WorldToViewportPoint(p);   // floor corners: just on screen
                if (v.z <= 0 || v.x < 0 || v.x > 1 || v.y < 0 || v.y > 1)
                {
                    fails.Add($"camera fit {aspect:F2}: {p} at viewport {v:F3}");
                }
            }
            foreach (var p in pts)
            {
                var v = cam.WorldToViewportPoint(p);   // NDC +-0.98 == viewport 0.01..0.99
                if (v.z <= 0 || v.x < 0.01f || v.x > 0.99f || v.y < 0.01f || v.y > 0.99f)
                {
                    fails.Add($"camera fit {aspect:F2}: {p} at viewport {v:F3}");
                }
            }
        }
        cam.ResetAspect();
        cam.fieldOfView = rig.verticalFov;

        // 3b. Spawn and despawn points must be off-screen, or a customer visibly pops in and out.
        var spawner = shop.GetComponentInChildren<CustomerSpawner>(true);
        foreach (var end in new[] { spawner.entryPath[0].position, spawner.exitPath[spawner.exitPath.Length - 1].position })
        {
            foreach (var y in new[] { 0f, 1.8f })
            {
                foreach (var aspect in new[] { 16f / 9, 19.5f / 9, 4f / 3 })
                {
                    cam.aspect = aspect;
                    cam.fieldOfView = rig.FovFor(aspect);
                    var v = cam.WorldToViewportPoint(new Vector3(end.x, y, end.z));
                    if (v.z > 0 && v.x > 0 && v.x < 1 && v.y > 0 && v.y < 1)
                    {
                        fails.Add($"spawn point {end} at y {y} visible at {aspect:F2} (viewport {v:F3})");
                    }
                }
            }
        }
        cam.ResetAspect();
        cam.fieldOfView = rig.verticalFov;

        // 3c. Customer root is the feet centre: waypoint, mesh and footstep audio coincide.
        var tpl = spawner.template.transform;
        var tb = Bnd(tpl);
        var feet = new Vector3(tb.center.x, tb.min.y, tb.center.z);
        if ((feet - tpl.position).magnitude > 0.01f || spawner.template.body.localPosition != Vector3.zero
            || tpl.GetComponent<AudioSource>() == null)
        {
            fails.Add($"customer template feet {feet:F3} vs root {tpl.position:F3} (body local {spawner.template.body.localPosition:F3})");
        }

        // 9. Wall mounts: nothing on the back wall (XY rects) or the right wall (ZY rects) hangs through
        // anything else. Items stacked on another mount are exempt: their wall rects overlap by design.
        // Lights, particle systems and the outdoor backdrop are not wall mounts (no renderer / outside the room).
        var floorT = shop.Find("Shell/Floor");
        var wallsT = shop.Find("Shell/Walls");
        var mounts = placed
            .Where(t => !t.IsChildOf(floorT) && !t.IsChildOf(wallsT) && !t.IsChildOf(front)
                        && Bnd(t).min.y > 0.3f && t.GetComponentsInChildren<Renderer>(true).Length > 0)
            .Select(t => (name: t.name, b: Bnd(t))).ToList();
        CheckMounts(mounts.Where(m => m.b.min.z < 0.08f).ToList(), b => Rect.MinMaxRect(b.min.x, b.min.y, b.max.x, b.max.y), "back wall");
        CheckMounts(mounts.Where(m => m.b.max.x > 7.90f && m.b.min.x < 8.02f).ToList(),
            b => Rect.MinMaxRect(b.min.z, b.min.y, b.max.z, b.max.y), "right wall");

        // Door swings inward and stays inside the reserved swing zone.
        var doorComp = door.GetComponent<ShopDoor>();
        hinge.localRotation = Quaternion.Euler(0, doorComp.openAngle, 0);
        var open = Bnd(hinge);
        hinge.localRotation = Quaternion.identity;
        var openXZ = XZ(open);
        if (open.max.z > FrontZ + 0.01f)
        {
            fails.Add("door swings outward — flip openAngle sign");
        }
        if (openXZ.xMin < doorZone.xMin - 0.001f || openXZ.xMax > doorZone.xMax + 0.001f
            || openXZ.yMin < doorZone.yMin - 0.001f || openXZ.yMax > doorZone.yMax + 0.001f)
        {
            fails.Add($"door open bbox {openXZ} outside door swing zone {doorZone}");
        }

        // 10. Customer routes: a 0.30 m foot square stays clear of every floor item and the open door leaf.
        var walkItems = items.Where(i => i.name != "door swing zone").ToList();
        walkItems.Add(("cafe_door open", openXZ));
        var entry = spawner.entryPath.Select(t => t.position).ToArray();
        var exitRoute = spawner.exitPath.Select(t => t.position).ToArray();
        var routes = new[]
        {
            entry,
            new[] { entry[entry.Length - 1] }
                .Concat(spawner.queueSlots.Reverse().Select(t => t.position)).Append(spawner.orderPoint.position).ToArray(),
            new[] { spawner.orderPoint.position }.Concat(exitRoute).ToArray(),
        };
        foreach (var route in routes)
        {
            for (int s = 0; s + 1 < route.Length; s++)
            {
                var a = route[s];
                var c = route[s + 1];
                int n = Mathf.Max(1, Mathf.CeilToInt(Vector3.Distance(a, c) / 0.05f));
                var hit = new HashSet<string>();
                for (int k = 0; k <= n; k++)
                {
                    var p = Vector3.Lerp(a, c, k / (float)n);
                    var foot = Rect.MinMaxRect(p.x - 0.15f, p.z - 0.15f, p.x + 0.15f, p.z + 0.15f);
                    foreach (var it in walkItems)
                    {
                        if (it.r.Overlaps(foot) && hit.Add(it.name))
                        {
                            fails.Add($"customer route p hits {it.name} at {p}");
                        }
                    }
                }
            }
        }

        // 5./6. Materials (no magenta), 7. one camera + storefront layer isolation, unique sibling names.
        foreach (var r in shop.GetComponentsInChildren<Renderer>(true))
        {
            if (r.sharedMaterials.Any(m => m == null || m.shader == null || m.shader.name == "Hidden/InternalErrorShader"))
            {
                fails.Add($"missing material: {r.name}");
            }
        }
        if (shop.GetComponentsInChildren<Camera>(true).Length != 1) fails.Add("expected exactly one camera");
        if ((cam.cullingMask & (1 << FrontLayer)) != 0) fails.Add("camera renders DioramaFront");
        foreach (var t in shop.GetComponentsInChildren<Transform>(true))
        {
            if (t.gameObject.layer == FrontLayer && !t.IsChildOf(front)) fails.Add($"{t.name} on DioramaFront outside the storefront");
            foreach (var dup in t.Cast<Transform>().GroupBy(c => c.name).Where(g => g.Count() > 1))
            {
                fails.Add($"duplicate child name {dup.Key} under {t.name}");
            }
        }

        // 11. Tap-to-serve: station wired with a cup per recipe, and the serve spot is clear ledge (no ledge prop on it).
        var serveSpot = shop.Find("Bar/Till/ServeSpot");
        var station = shop.GetComponentInChildren<BaristaStation>(true);
        if (serveSpot == null || station == null || station.machine == null || station.pitcher == null
            || station.cups == null || station.cups.Length != Menu.Recipes.Length || station.cups.Any(c => c == null))
        {
            fails.Add("tap-to-serve wiring incomplete (Bar/Till/ServeSpot, BaristaStation machine/pitcher/cups)");
        }
        else
        {
            var sp = serveSpot.position;
            var spot = Rect.MinMaxRect(sp.x - 0.08f, sp.z - 0.08f, sp.x + 0.08f, sp.z + 0.08f);
            foreach (var g in placed.Where(g => !g.IsChildOf(characters) && Mathf.Abs(Bnd(g).min.y - Ledge) < 0.02f))
            {
                if (XZ(Bnd(g)).Overlaps(spot)) fails.Add($"serve spot overlaps {g.name} {XZ(Bnd(g))}");
            }
        }

        // 8. Budget: visible static tris (characters sit in the headroom, §10.8). 180k → 190k for the till port (QRIS + EDC, +7k).
        long tris = shop.GetComponentsInChildren<MeshFilter>(true)
            .Where(f => f.sharedMesh != null && f.gameObject.layer != FrontLayer && !f.transform.IsChildOf(characters))
            .Sum(f => Enumerable.Range(0, f.sharedMesh.subMeshCount).Sum(i => (long)f.sharedMesh.GetIndexCount(i)) / 3);
        if (tris > 190000) fails.Add($"tris {tris} > 190k");
        Debug.Log($"ShopSceneBuilder: {placed.Count} groups, {tris} tris, pocket {pocket:F3}, queue {queue:F3}, exit {exit:F3} -> {ScenePath}");
    }

    // Pairwise overlap of wall-mount rectangles; a mount resting on another one is skipped, not failed.
    static void CheckMounts(List<(string name, Bounds b)> list, Func<Bounds, Rect> rect, string wall)
    {
        for (int i = 0; i < list.Count; i++)
        {
            for (int j = i + 1; j < list.Count; j++)
            {
                var a = list[i].b;
                var b = list[j].b;
                if (a.min.y >= b.max.y - 0.005f || b.min.y >= a.max.y - 0.005f)
                {
                    continue;   // stacked: the upper item stands on the lower one
                }
                if (rect(a).Overlaps(rect(b)))
                {
                    fails.Add($"wall mount overlap ({wall}): {list[i].name} x {list[j].name}");
                }
            }
        }
    }

    // Copies `parts` out of Assets/Models/<batch>.glb into one group, yaws it, then moves it so the anchor
    // of the group's rendered bounds lands on `at`. Bottom/Top: footprint centre at the bottom/top face.
    // Min: bbox min corner. Back/Front/Left/Right: wall mounts; bottom at at.y, min z / max z / min x / max x
    // on the wall face, centred along the wall. Missing names are collected, not thrown (§10.5).
    static Transform Place(Transform parent, string batch, Vector3 at, float yaw, Align align, params string[] parts)
    {
        counts.TryGetValue(parts[0], out var n);
        counts[parts[0]] = n + 1;
        var go = new GameObject(n == 0 ? parts[0] : $"{parts[0]}_{n}").transform;
        go.SetParent(parent, false);
        placed.Add(go);

        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>($"Assets/Models/{batch}.glb");
        if (prefab == null)
        {
            missing.Add($"Assets/Models/{batch}.glb");
            return go;
        }
        var tmp = Object.Instantiate(prefab);
        var all = tmp.GetComponentsInChildren<Transform>(true);
        foreach (var name in parts)
        {
            var t = all.FirstOrDefault(c => c.name == name);
            if (t == null)
            {
                missing.Add($"{batch}.glb: {name}");
                continue;
            }
            t.SetParent(go, true);   // tmp and go sit at the origin, so world = GLB space
        }
        Object.DestroyImmediate(tmp);

        go.rotation = Quaternion.Euler(0, yaw, 0);
        go.position += at - Anchor(Bnd(go), align);
        var err = (Anchor(Bnd(go), align) - at).magnitude;   // §10.4 pivot check
        if (err > 0.001f)
        {
            fails.Add($"{go.name}: anchor off by {err * 1000:F1} mm");
        }
        // ponytail: all static-batched; un-flag drawers, tray, tablet, cups and people when gameplay moves them
        foreach (var t in go.GetComponentsInChildren<Transform>(true))
        {
            GameObjectUtility.SetStaticEditorFlags(t.gameObject, StaticEditorFlags.BatchingStatic);
        }
        return go;
    }

    static Vector3 Anchor(Bounds b, Align a)
    {
        switch (a)
        {
            case Align.Top: return new Vector3(b.center.x, b.max.y, b.center.z);
            case Align.Min: return b.min;
            case Align.Back: return new Vector3(b.center.x, b.min.y, b.min.z);
            case Align.Front: return new Vector3(b.center.x, b.min.y, b.max.z);
            case Align.Left: return new Vector3(b.min.x, b.min.y, b.center.z);
            case Align.Right: return new Vector3(b.max.x, b.min.y, b.center.z);
            default: return new Vector3(b.center.x, b.min.y, b.center.z);
        }
    }

    // World bounds of a group (or one of its parts) from its renderers; an empty group yields its position.
    static Bounds Bnd(Transform t, string part = null)
    {
        var src = part == null ? t : t.Find(part) ?? t;
        var rs = src.GetComponentsInChildren<Renderer>(true);
        if (rs.Length == 0)
        {
            return new Bounds(t.position, Vector3.zero);
        }
        var b = rs[0].bounds;
        foreach (var r in rs)
        {
            b.Encapsulate(r.bounds);
        }
        return b;
    }

    // Surface point for stacking: centre of the top face.
    static Vector3 TopOf(Transform t, string part = null)
    {
        var b = Bnd(t, part);
        return new Vector3(b.center.x, b.max.y, b.center.z);
    }

    // Tap target for BaristaStation: a box around the group's rendered bounds, at least 0.35 m so small props stay
    // tappable on a phone. Assumes yaw 0 and unit scale (true for every caller).
    static BoxCollider TapBox(Transform t)
    {
        var b = Bnd(t);
        var c = t.gameObject.AddComponent<BoxCollider>();
        c.center = t.InverseTransformPoint(b.center);
        c.size = Vector3.Max(b.size, Vector3.one * 0.35f);
        return c;
    }

    static Rect XZ(Bounds b) => Rect.MinMaxRect(b.min.x, b.min.z, b.max.x, b.max.z);

    static string[] Rig(string who) => new[] { "pelvis", "torso", "head", "hair", "arm_upper_l", "arm_upper_r",
        "arm_lower_l", "arm_lower_r", "leg_l", "leg_r" }.Select(s => $"{who}_{s}").ToArray();

    static Transform Node(Transform parent, string name)
    {
        var t = new GameObject(name).transform;
        t.SetParent(parent, false);
        return t;
    }

    static void Anchor(Transform parent, string name, Vector3 at, float yaw)
    {
        Point(parent, name, at, yaw);
    }

    // Named scene point (empty transform) whose position/rotation is read at runtime, e.g. route waypoints.
    static Transform Point(Transform parent, string name, Vector3 at, float yaw = 0)
    {
        var t = Node(parent, name);
        t.SetPositionAndRotation(at, Quaternion.Euler(0, yaw, 0));
        return t;
    }

    static Light AddLight(Transform parent, string name, LightType type, Vector3 at, float intensity, float range)
    {
        var light = new GameObject(name).AddComponent<Light>();
        light.transform.SetParent(parent, false);
        light.transform.position = at;
        light.type = type;
        light.intensity = intensity;
        light.color = type == LightType.Directional ? Color.white : new Color(1f, 0.8f, 0.6f);
        if (type != LightType.Directional)
        {
            light.range = range;
            light.shadows = LightShadows.None;
        }
        return light;
    }

    // Registers TagManager layer 6 as DioramaFront; refuses to overwrite a slot someone else named.
    static void EnsureFrontLayer()
    {
        var tags = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        var slot = tags.FindProperty("layers").GetArrayElementAtIndex(FrontLayer);
        if (slot.stringValue == "DioramaFront")
        {
            return;
        }
        if (!string.IsNullOrEmpty(slot.stringValue))
        {
            throw new Exception($"layer {FrontLayer} is already '{slot.stringValue}'");
        }
        slot.stringValue = "DioramaFront";
        tags.ApplyModifiedPropertiesWithoutUndo();
    }

    // Kinematic walker rig for a people.glb character (customer template or barista): re-parented under a Body node,
    // with hip/shoulder pivots at the SPEC joints (hip +-95 @ 695 mm, shoulder +-222 @ 1420 mm).
    static CustomerWalker Walker(Transform parent, string who)
    {
        var root = Place(parent, "people", Vector3.zero, 0, Align.Bottom, Rig(who));
        root.localPosition = Vector3.zero;
        var b = Bnd(root);   // feet centre: bottom-centre of the figure
        var delta = new Vector3(root.position.x - b.center.x, root.position.y - b.min.y, root.position.z - b.center.z);
        foreach (Transform part in root)
        {
            part.position += delta;
        }
        var body = Node(root, "Body");
        foreach (var part in root.Cast<Transform>().Where(t => t != body).ToList())
        {
            part.SetParent(body, true);
        }
        var zc = Bnd(body, $"{who}_pelvis").center.z;
        Transform Pivot(string name, float y, params string[] limbs)
        {
            var p = Node(body, name);
            p.position = new Vector3(Bnd(body, limbs[0]).center.x, y, zc);
            foreach (var l in limbs)
            {
                body.Find(l).SetParent(p, true);
            }
            return p;
        }
        var w = root.gameObject.AddComponent<CustomerWalker>();   // RequireComponent adds the AudioSource
        w.body = body;
        w.hipL = Pivot("hip_l", 0.695f, $"{who}_leg_l");
        w.hipR = Pivot("hip_r", 0.695f, $"{who}_leg_r");
        w.shoulderL = Pivot("shoulder_l", 1.420f, $"{who}_arm_upper_l", $"{who}_arm_lower_l");
        w.shoulderR = Pivot("shoulder_r", 1.420f, $"{who}_arm_upper_r", $"{who}_arm_lower_r");
        w.footsteps = AssetDatabase.FindAssets("t:AudioClip", new[] { "Assets/Audio/Footsteps" })
            .Select(g => AssetDatabase.LoadAssetAtPath<AudioClip>(AssetDatabase.GUIDToAssetPath(g))).ToArray();
        if (w.footsteps.Length == 0)
        {
            fails.Add("no footstep clips in Assets/Audio/Footsteps");
        }
        CameraAudio(root.GetComponent<AudioSource>());
        foreach (var t in root.GetComponentsInChildren<Transform>(true))
        {
            GameObjectUtility.SetStaticEditorFlags(t.gameObject, 0);   // it moves: no static batching
        }
        return w;
    }

    static void CameraAudio(AudioSource s)
    {
        s.playOnAwake = false;
        s.spatialBlend = 0.8f;
        s.rolloffMode = AudioRolloffMode.Linear;
        s.minDistance = 8;    // camera sits ~10-12 m away
        s.maxDistance = 30;
    }

    static AudioClip BarClip(string name)
    {
        var g = AssetDatabase.FindAssets($"{name} t:AudioClip", new[] { "Assets/Audio/Bar" }).FirstOrDefault();
        if (g == null) fails.Add($"no {name} clip in Assets/Audio/Bar");
        return g == null ? null : AssetDatabase.LoadAssetAtPath<AudioClip>(AssetDatabase.GUIDToAssetPath(g));
    }

    // Chalk menu on the board's recessed face (front plane 28 mm from the back): Caveat SDF, off-white face
    // with a grain texture and a faint dust underlay; ChalkWriter writes it on in play mode.
    static void AddChalkMenu(Transform board)
    {
        var text = "<align=center><size=140%>Menu Kopi</size></align>\n";
        foreach (var r in Menu.Recipes)
        {
            text += $"<align=left>{r.name}<line-height=0>\n<align=right>Rp {Menu.Rp(r.price)}</line-height>\n";
        }
        var b = Bnd(board);
        var go = new GameObject("MenuText", typeof(RectTransform));
        go.transform.SetParent(board, false);
        go.transform.SetPositionAndRotation(new Vector3(b.center.x, b.center.y, b.min.z + 0.030f), Quaternion.Euler(0, 180, 0));
        var tmp = go.AddComponent<TextMeshPro>();
        tmp.font = ChalkFont(text);
        tmp.fontSharedMaterial = ChalkMaterial(tmp.font);
        tmp.text = text;
        tmp.color = Color.white;
        tmp.rectTransform.sizeDelta = new Vector2(0.98f, 0.68f);   // 1.10 x 0.80 face minus 60 mm padding
        tmp.enableAutoSizing = true;
        tmp.fontSizeMin = 0.1f;
        tmp.fontSizeMax = 3f;
        tmp.horizontalMapping = TextureMappingOptions.Paragraph;   // continuous chalk grain
        tmp.verticalMapping = TextureMappingOptions.Paragraph;
        go.AddComponent<ChalkWriter>();
    }

    // UI helpers. Palette and dimensions live in UiTheme so runtime scripts and the builder stay aligned.
    static class Ui
    {
        public static TMP_FontAsset Font, Accent;
        public static Sprite Round, Ring, IconDay, IconClock, IconCoin;

        public static RectTransform Rect(Transform parent, string name, Vector2 anchor, Vector2 pos, Vector2 size)
        {
            var rt = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            rt.SetParent(parent, false);
            rt.anchorMin = rt.anchorMax = rt.pivot = anchor;
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            return rt;
        }

        public static Image Panel(Transform parent, string name, Color color, float radius = UiTheme.RLg, bool shadow = false)
        {
            var rt = Rect(parent, name, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
            var img = rt.gameObject.AddComponent<Image>();
            img.sprite = Round;
            img.type = Image.Type.Sliced;
            img.pixelsPerUnitMultiplier = 24f / radius;   // UiRound's 9-slice border is 24 px
            img.color = color;
            img.raycastTarget = false;
            if (shadow)
            {
                var s = rt.gameObject.AddComponent<Shadow>();
                s.effectColor = new Color(UiTheme.Walnut.r, UiTheme.Walnut.g, UiTheme.Walnut.b, 0.25f);
                s.effectDistance = new Vector2(0, -4);
            }
            return img;
        }

        public static TextMeshProUGUI Text(Transform parent, string name, float size, Color color, TextAlignmentOptions align, bool bold = false, TMP_FontAsset font = null)
        {
            var rt = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            rt.SetParent(parent, false);
            var t = rt.gameObject.AddComponent<TextMeshProUGUI>();
            t.font = font ?? Font;
            t.fontSize = size;
            t.color = color;
            t.alignment = align;
            t.fontStyle = bold ? FontStyles.Bold : FontStyles.Normal;
            t.raycastTarget = false;
            return t;
        }

        // Vertical or horizontal layout group; fit adds a preferred-size fitter (padding is left, right, top, bottom).
        public static HorizontalOrVerticalLayoutGroup Stack(RectTransform rt, bool vertical, float gap, Vector4 pad = default, bool fit = true, TextAnchor align = TextAnchor.UpperLeft)
        {
            var g = vertical ? (HorizontalOrVerticalLayoutGroup)rt.gameObject.AddComponent<VerticalLayoutGroup>()
                             : rt.gameObject.AddComponent<HorizontalLayoutGroup>();
            g.spacing = gap;
            g.padding = new RectOffset(Mathf.RoundToInt(pad.x), Mathf.RoundToInt(pad.y), Mathf.RoundToInt(pad.z), Mathf.RoundToInt(pad.w));
            g.childControlWidth = true;
            g.childControlHeight = true;
            g.childForceExpandWidth = false;
            g.childForceExpandHeight = false;
            g.childAlignment = align;
            if (fit)
            {
                var f = rt.gameObject.AddComponent<ContentSizeFitter>();
                f.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
                f.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            }
            return g;
        }

        public static LayoutElement Element(GameObject go)
        {
            var le = go.GetComponent<LayoutElement>();
            if (le == null)
            {
                le = go.AddComponent<LayoutElement>();
            }
            return le;
        }

        public static void Fixed(GameObject go, float w, float h)
        {
            var le = Element(go);
            if (w >= 0)
            {
                le.preferredWidth = le.minWidth = w;
            }
            if (h >= 0)
            {
                le.preferredHeight = le.minHeight = h;
            }
        }

        public static void Flex(GameObject go) => Element(go).flexibleWidth = 1;

        public static void Stretch(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = rt.offsetMax = Vector2.zero;
        }

        public static Button Button(Transform parent, string name, string label, Color bg, Color fg, Vector2 size, float textSize, float radius = UiTheme.RMd)
        {
            var img = Panel(parent, name, bg, radius, false);
            img.raycastTarget = true;
            var rt = img.rectTransform;
            rt.anchoredPosition = Vector2.zero;
            rt.sizeDelta = new Vector2(Mathf.Max(size.x, 0), Mathf.Max(size.y, 0));
            var b = img.gameObject.AddComponent<Button>();
            b.targetGraphic = img;
            var cb = b.colors;
            cb.normalColor = Color.white;
            cb.highlightedColor = new Color(0.95f, 0.95f, 0.95f, 1f);
            cb.pressedColor = new Color(0.85f, 0.85f, 0.85f, 1f);
            cb.selectedColor = Color.white;
            cb.disabledColor = new Color(1f, 1f, 1f, 0.5f);
            cb.colorMultiplier = 1f;
            cb.fadeDuration = 0.08f;
            b.colors = cb;
            img.gameObject.AddComponent<CanvasGroup>();
            img.gameObject.AddComponent<UiPop>();
            var le = Element(img.gameObject);
            if (size.x >= 0)
            {
                le.preferredWidth = le.minWidth = size.x;
            }
            else
            {
                le.flexibleWidth = 1;
            }
            if (size.y >= 0)
            {
                le.preferredHeight = le.minHeight = size.y;
            }
            var t = Text(rt, "Label", textSize, fg, TextAlignmentOptions.Center, true);
            t.text = label;
            Stretch(t.rectTransform);
            return b;
        }

        public static float Contrast(Color a, Color b)
        {
            float la = Luminance(a), lb = Luminance(b);
            return (Mathf.Max(la, lb) + 0.05f) / (Mathf.Min(la, lb) + 0.05f);
        }

        static float Luminance(Color c)
        {
            float Lin(float v) => v <= 0.04045f ? v / 12.92f : Mathf.Pow((v + 0.055f) / 1.055f, 2.4f);
            return 0.2126f * Lin(c.r) + 0.7152f * Lin(c.g) + 0.0722f * Lin(c.b);
        }

        public static Sprite SdfSprite(string file, Func<Vector2, float> dist, float soft, Vector4 border)
        {
            var path = $"{GenDir}/{file}.png";
            var t = new Texture2D(64, 64, TextureFormat.RGBA32, false);
            for (int y = 0; y < 64; y++)
            for (int x = 0; x < 64; x++)
            {
                float d = dist(new Vector2(x + 0.5f, y + 0.5f));
                t.SetPixel(x, y, new Color(1, 1, 1, Mathf.Clamp01((0.5f * soft - d) / soft)));
            }
            t.Apply();
            WriteTexture(path, t, TextureWrapMode.Clamp);
            var imp = (TextureImporter)AssetImporter.GetAtPath(path);
            imp.textureType = TextureImporterType.Sprite;
            imp.spriteImportMode = SpriteImportMode.Single;
            imp.spriteBorder = border;
            imp.alphaIsTransparency = true;
            imp.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        static float Rounded(Vector2 p, float radius)
        {
            float dx = Mathf.Abs(p.x - 32f) - (32f - radius);
            float dy = Mathf.Abs(p.y - 32f) - (32f - radius);
            return Mathf.Sqrt(Mathf.Max(dx, 0) * Mathf.Max(dx, 0) + Mathf.Max(dy, 0) * Mathf.Max(dy, 0))
                + Mathf.Min(Mathf.Max(dx, dy), 0) - radius;
        }

        public static Sprite RoundSprite() => SdfSprite("UiRound", p => Rounded(p, 24), 1, new Vector4(24, 24, 24, 24));

        static float Seg(Vector2 q, Vector2 a, Vector2 b, float r)
        {
            Vector2 pa = q - a, ba = b - a;
            float h = Mathf.Clamp01(Vector2.Dot(pa, ba) / Vector2.Dot(ba, ba));
            return (pa - ba * h).magnitude - r;
        }

        // Soft annulus for the hint glow and tap ripple.
        public static float RingDist(Vector2 p)
        {
            Vector2 q = p - new Vector2(32, 32);
            return Mathf.Abs(q.magnitude - 26f) - 2.5f;
        }

        // Sun: disc + 8 rays.
        public static float DayDist(Vector2 p)
        {
            Vector2 q = p - new Vector2(32, 32);
            float d = q.magnitude - 10f;
            for (int i = 0; i < 8; i++)
            {
                float a = i * Mathf.PI * 0.25f;
                var dir = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
                d = Mathf.Min(d, Seg(q, dir * 16f, dir * 26f, 2.5f));
            }
            return d;
        }

        // Clock: ring + minute/hour hands.
        public static float ClockDist(Vector2 p)
        {
            Vector2 q = p - new Vector2(32, 32);
            float d = Mathf.Abs(q.magnitude - 23f) - 3f;
            d = Mathf.Min(d, Seg(q, Vector2.zero, new Vector2(0, 14), 2.5f));
            d = Mathf.Min(d, Seg(q, Vector2.zero, new Vector2(11, 0), 2.5f));
            return d;
        }

        // Coin: disc with a carved concentric groove.
        public static float CoinDist(Vector2 p)
        {
            Vector2 q = p - new Vector2(32, 32);
            float disc = q.magnitude - 24f;
            float groove = Mathf.Abs(q.magnitude - 16f) - 2.2f;
            return Mathf.Max(disc, -groove);
        }
    }

    // Screen-space HUD (day/clock/money chips, bottom-center action card, end-of-day summary card) at the scene root
    // (outside Shop, so Validate's Shop checks don't see it). The project runs the Input System only:
    // InputSystemUIInputModule, whose editor Reset assigns the default UI actions on AddComponent.
    static DayManager BuildUI(CustomerSpawner spawner, BaristaStation station)
    {
        var ui = new GameObject("GameUI", typeof(RectTransform));
        ui.AddComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = ui.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;
        ui.AddComponent<GraphicRaycaster>();
        new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));

        var day = ui.AddComponent<DayManager>();
        day.payClip = BarClip("payCoins");
        day.clickClip = BarClip("uiClick");
        day.GetComponent<AudioSource>().playOnAwake = false;   // 2D UI sound
        day.spawner = spawner;
        day.station = station;

        var safe = Ui.Rect(ui.transform, "Safe", Vector2.zero, Vector2.zero, Vector2.zero);
        Ui.Stretch(safe);
        day.safe = safe;

        // HUD chips: one row top-left. Sample values also serve the Capture preview; DayManager overwrites them.
        var chips = Ui.Rect(safe, "Chips", new Vector2(0, 1), new Vector2(UiTheme.XL, -UiTheme.XL), Vector2.zero);
        Ui.Stack(chips, false, UiTheme.M, default, true, TextAnchor.MiddleLeft);

        var panelBg = new Color(UiTheme.Sage.r, UiTheme.Sage.g, UiTheme.Sage.b, UiTheme.PanelAlpha);
        TMP_Text Chip(string name, Sprite icon, string caption, string sample)
        {
            var bg = Ui.Panel(chips, name, panelBg, UiTheme.RLg, true);
            Ui.Stack(bg.rectTransform, false, UiTheme.S, new Vector4(UiTheme.M, UiTheme.L, UiTheme.S, UiTheme.S), false, TextAnchor.MiddleLeft);
            var iconRt = Ui.Rect(bg.rectTransform, "Icon", new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(40, 40));
            var iconIm = iconRt.gameObject.AddComponent<Image>();
            iconIm.sprite = icon;
            iconIm.color = UiTheme.Brass;
            iconIm.raycastTarget = false;
            Ui.Fixed(iconRt.gameObject, 40, 40);
            var col = Ui.Rect(bg.rectTransform, "Texts", new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
            Ui.Stack(col, true, 0, default, false, TextAnchor.MiddleLeft);
            var cap = Ui.Text(col, "Caption", UiTheme.Caption, UiTheme.CreamDeep, TextAlignmentOptions.Left, true);
            cap.text = caption;
            cap.characterSpacing = 8;
            var value = Ui.Text(col, "Value", UiTheme.Label, UiTheme.Cream, TextAlignmentOptions.Left, true);
            value.text = sample;
            return value;
        }

        day.dayText = Chip("DayChip", Ui.IconDay, "DAY", "1");
        day.timeText = Chip("TimeChip", Ui.IconClock, "TIME", "9:00 AM");
        day.moneyText = Chip("MoneyChip", Ui.IconCoin, "TILL", "Rp 0");

        // Bottom-center action card: brass stripe shown only while a tap is due (DayManager toggles Image.enabled).
        var card = Ui.Panel(safe, "ActionCard", panelBg, UiTheme.RLg, true);
        var cardRt = card.rectTransform;
        cardRt.anchorMin = cardRt.anchorMax = cardRt.pivot = new Vector2(0.5f, 0);
        cardRt.anchoredPosition = new Vector2(0, UiTheme.XL);
        cardRt.sizeDelta = new Vector2(880, 120);
        Ui.Stack(cardRt, false, UiTheme.M, default, false, TextAnchor.MiddleLeft);
        cardRt.gameObject.AddComponent<CanvasGroup>();
        var actionPop = cardRt.gameObject.AddComponent<UiPop>();
        actionPop.press = false;
        actionPop.from = 0.97f;
        day.actionPop = actionPop;
        var accent = Ui.Panel(cardRt, "Accent", UiTheme.Brass, 4);
        Ui.Fixed(accent.gameObject, 8, -1);
        Ui.Element(accent.gameObject).flexibleHeight = 1;
        day.actionAccent = accent;
        var texts = Ui.Rect(cardRt, "Texts", new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
        Ui.Stack(texts, true, UiTheme.XS, default, false, TextAnchor.MiddleLeft);
        Ui.Flex(texts.gameObject);
        day.actionTitle = Ui.Text(texts, "Title", UiTheme.Label, UiTheme.Cream, TextAlignmentOptions.Left, true);
        day.actionTitle.text = "Waiting for customers";
        day.actionStep = Ui.Text(texts, "Step", UiTheme.Body, UiTheme.CreamDeep, TextAlignmentOptions.Left);
        day.actionStep.text = "";
        day.actionStep.gameObject.SetActive(false);

        var pipRow = Ui.Rect(cardRt, "PipRow", new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
        Ui.Stack(pipRow, false, UiTheme.M, default, true, TextAnchor.MiddleLeft);
        day.pipRow = pipRow.gameObject;
        day.pips = new Image[3];
        Image Pip(int index, string label, Color dot)
        {
            var pip = Ui.Rect(pipRow, $"Pip{label}", new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
            Ui.Stack(pip, false, UiTheme.S, default, false, TextAnchor.MiddleLeft);
            var dotIm = Ui.Panel(pip, "Dot", dot, 8);
            Ui.Fixed(dotIm.gameObject, 16, 16);
            day.pips[index] = dotIm;
            var t = Ui.Text(pip, "Label", UiTheme.Caption, UiTheme.CreamDeep, TextAlignmentOptions.Left);
            t.text = label;
            return dotIm;
        }
        var pendingPip = new Color(UiTheme.Cream.r, UiTheme.Cream.g, UiTheme.Cream.b, 0.35f);
        Pip(0, "Brew", UiTheme.Leaf);
        Pip(1, "Milk", UiTheme.Brass);
        Pip(2, "Serve", pendingPip);

        // Centered end-of-day summary. Sample values match the Capture preview; EndDay overwrites them.
        var summary = Ui.Rect(ui.transform, "Summary", Vector2.zero, Vector2.zero, Vector2.zero);
        summary.anchorMin = Vector2.zero;
        summary.anchorMax = Vector2.one;
        summary.offsetMin = summary.offsetMax = Vector2.zero;
        var scrim = summary.gameObject.AddComponent<Image>();
        scrim.color = UiTheme.Scrim;
        scrim.raycastTarget = true;   // blocks scene taps behind the card
        day.summary = summary.gameObject;
        summary.gameObject.AddComponent<CanvasGroup>();
        var scrimPop = summary.gameObject.AddComponent<UiPop>();
        scrimPop.press = false;
        scrimPop.from = 1f;

        var summaryCard = Ui.Panel(summary, "Card", UiTheme.Cream, UiTheme.RLg, true);
        var scRt = summaryCard.rectTransform;
        scRt.anchorMin = scRt.anchorMax = scRt.pivot = new Vector2(0.5f, 0.5f);
        scRt.anchoredPosition = Vector2.zero;
        scRt.sizeDelta = new Vector2(720, 0);
        Ui.Stack(scRt, true, UiTheme.M, new Vector4(UiTheme.XL, UiTheme.XL, UiTheme.XL, UiTheme.XL), false, TextAnchor.UpperCenter);
        var scFit = scRt.gameObject.AddComponent<ContentSizeFitter>();
        scFit.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
        scFit.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        scRt.gameObject.AddComponent<CanvasGroup>();
        var summaryPop = scRt.gameObject.AddComponent<UiPop>();
        summaryPop.press = false;
        summaryPop.from = 0.96f;
        summaryPop.rise = -24f;

        var endCaption = Ui.Text(scRt, "Caption", UiTheme.Caption, UiTheme.Muted, TextAlignmentOptions.Center, true);
        endCaption.text = "END OF DAY";
        endCaption.characterSpacing = 8;
        day.summaryTitle = Ui.Text(scRt, "Title", UiTheme.Hero, UiTheme.Walnut, TextAlignmentOptions.Center, font: Ui.Accent);
        day.summaryTitle.text = "Day 1 closed";
        var divider1 = Ui.Panel(scRt, "Divider1", UiTheme.Brass, 2);
        Ui.Fixed(divider1.gameObject, -1, 3);
        Ui.Flex(divider1.gameObject);

        RectTransform Row(string name, string label, string value, float valueSize, bool valueBold, out TMP_Text valueText)
        {
            var rt = Ui.Rect(scRt, name, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
            Ui.Fixed(rt.gameObject, -1, 64);
            Ui.Flex(rt.gameObject);
            Ui.Stack(rt, false, 16, new Vector4(16, 16, 0, 0), false, TextAnchor.MiddleLeft);
            var l = Ui.Text(rt, "Label", UiTheme.Body, UiTheme.Muted, TextAlignmentOptions.Left);
            l.text = label;
            Ui.Flex(l.gameObject);
            valueText = Ui.Text(rt, "Value", valueSize, UiTheme.Ink, TextAlignmentOptions.Right, valueBold);
            valueText.text = value;
            return rt;
        }

        Row("RowServed", "Served", "24", UiTheme.Label, false, out day.servedText);
        Row("RowMissed", "Missed", "2", UiTheme.Label, false, out day.missedText);
        Row("RowSales", "Sales", "Rp 640.000", UiTheme.Label, false, out day.salesText);
        var divider2 = Ui.Panel(scRt, "Divider2", UiTheme.Brass, 2);
        Ui.Fixed(divider2.gameObject, -1, 3);
        Ui.Flex(divider2.gameObject);
        Row("RowTotal", "Till total", "Rp 640.000", UiTheme.Metric, true, out day.totalText);
        day.nextDay = Ui.Button(scRt, "NextDay", "Next Day", UiTheme.Sage, UiTheme.Cream, new Vector2(-1, 96), UiTheme.Label, UiTheme.RMd);
        summary.gameObject.SetActive(false);

        // Dev tools top-right (DebugPanel): authored inactive; Awake shows the toggle only with GameUI's showToggle
        // ticked or -debugTools, and opens the tray on demand.
        var dbg = ui.AddComponent<DebugPanel>();
        dbg.spawner = spawner;
        var toggle = Ui.Button(safe, "DebugToggle", "DEBUG", UiTheme.Walnut, UiTheme.Cream, new Vector2(220, 72), UiTheme.Body, UiTheme.RSm);
        var toggleRt = toggle.GetComponent<RectTransform>();
        toggleRt.anchorMin = toggleRt.anchorMax = toggleRt.pivot = new Vector2(1, 1);
        toggleRt.anchoredPosition = new Vector2(-UiTheme.XL, -UiTheme.XL);
        dbg.toggle = toggle;
        var tray = Ui.Panel(safe, "DebugTools", new Color(UiTheme.Ink.r, UiTheme.Ink.g, UiTheme.Ink.b, 0.9f), UiTheme.RLg);
        var trayRt = tray.rectTransform;
        trayRt.anchorMin = trayRt.anchorMax = trayRt.pivot = new Vector2(1, 1);
        trayRt.anchoredPosition = new Vector2(-UiTheme.XL, -UiTheme.XL - 72 - UiTheme.M);
        trayRt.sizeDelta = Vector2.zero;
        Ui.Stack(trayRt, true, 12, new Vector4(16, 16, 16, 16), true, TextAnchor.UpperRight);
        dbg.panel = tray.gameObject;
        dbg.spawn = Ui.Button(trayRt, "Spawn", "Spawn", UiTheme.Walnut, UiTheme.Cream, new Vector2(400, 72), UiTheme.Body, UiTheme.RSm);
        var speeds = Ui.Rect(trayRt, "Speeds", new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
        Ui.Stack(speeds, false, 12, default, true, TextAnchor.MiddleLeft);
        dbg.speeds = new[] { 1, 2, 3, 5 }.Select(s =>
            Ui.Button(speeds, $"Speed{s}x", $"{s}x", UiTheme.Walnut, UiTheme.Cream, new Vector2(88, 64), UiTheme.Body, UiTheme.RSm)).ToArray();
        toggle.gameObject.SetActive(false);
        tray.gameObject.SetActive(false);
        return day;
    }

    // Build-time UI assertions: wiring complete, debug toggle hidden by default, summary inactive, no stray raycast
    // blockers over the world, and every text pair meets WCAG AA contrast.
    static void ValidateUI(DayManager day, DebugPanel dbg, BaristaStation station)
    {
        if (day.dayText == null || day.timeText == null || day.moneyText == null
            || day.actionTitle == null || day.actionStep == null
            || day.summaryTitle == null || day.salesText == null || day.servedText == null || day.missedText == null || day.totalText == null
            || day.actionAccent == null || day.actionPop == null || day.summary == null || day.nextDay == null
            || day.safe == null || day.pipRow == null || day.pips == null || day.pips.Length != 3 || day.pips.Any(p => p == null)
            || day.clickClip == null)
        {
            fails.Add("UI wiring incomplete: a DayManager HUD/summary field is null");
        }
        if (station == null || station.glow == null || station.ripple == null)
        {
            fails.Add("UI wiring incomplete: a BaristaStation tap-juice field is null");
        }
        else if (station.glow.GetComponentInChildren<Collider>(true) != null || station.ripple.GetComponentInChildren<Collider>(true) != null)
        {
            fails.Add("UI wiring: TapGlow/TapRipple must not carry a Collider");
        }
        if (dbg == null || dbg.toggle == null || dbg.spawn == null || dbg.panel == null || dbg.spawner == null
            || dbg.speeds == null || dbg.speeds.Length != 4 || dbg.speeds.Any(b => b == null))
        {
            fails.Add("UI wiring incomplete: a DebugPanel field is null");
        }
        if (dbg != null && dbg.showToggle)
        {
            fails.Add("UI wiring: DebugPanel.showToggle should default to false");
        }
        if (dbg != null && ((dbg.toggle != null && dbg.toggle.gameObject.activeSelf) || (dbg.panel != null && dbg.panel.activeSelf)))
        {
            fails.Add("UI wiring: debug controls should be inactive by default");
        }
        if (day.summary != null && day.summary.activeSelf)
        {
            fails.Add("UI wiring: Summary should start inactive");
        }
        var ui = day.gameObject;
        var scrim = day.summary != null ? day.summary.GetComponent<Image>() : null;
        foreach (var g in ui.GetComponentsInChildren<Graphic>(true))
        {
            if (!g.raycastTarget || g == scrim)
            {
                continue;
            }
            if (g.GetComponentInParent<Button>(true) == null)
            {
                fails.Add($"UI raycast blocker: {g.name} would swallow world taps");
            }
        }
        // Text pairs only; Rust/Leaf are ring and pip fills, never text backgrounds. The action card is Sage at PanelAlpha
        // over the scene, so white is its worst-case backdrop (bright window/sky).
        var panelOnWhite = Color.Lerp(Color.white, UiTheme.Sage, UiTheme.PanelAlpha);
        var pairs = new (string name, Color a, Color b)[]
        {
            ("Cream/Sage", UiTheme.Cream, UiTheme.Sage),
            ("CreamDeep/Sage", UiTheme.CreamDeep, UiTheme.Sage),
            ("Cream/PanelOnWhite", UiTheme.Cream, panelOnWhite),
            ("Ink/Cream", UiTheme.Ink, UiTheme.Cream),
            ("Muted/Cream", UiTheme.Muted, UiTheme.Cream),
            ("Cream/Walnut", UiTheme.Cream, UiTheme.Walnut),
        };
        foreach (var p in pairs)
        {
            if (Ui.Contrast(p.a, p.b) < 4.5f)
            {
                fails.Add($"UI contrast {p.name}: {Ui.Contrast(p.a, p.b):F2} < 4.5");
            }
        }
    }

    // Patience ring + order label above a customer: world-space canvas, dark disc, radial-filled coloured disc, dark inner
    // disc (ring look) and a dark panel with the order text. CustomerSpawner clones it per customer and drives "Fill".
    static GameObject PatienceTemplate(Transform parent, TMP_FontAsset font)
    {
        var go = new GameObject("PatienceTemplate", typeof(RectTransform));
        go.transform.SetParent(parent, false);
        go.AddComponent<Canvas>().renderMode = RenderMode.WorldSpace;
        go.AddComponent<FaceCamera>();
        var rt = (RectTransform)go.transform;
        rt.sizeDelta = new Vector2(100, 100);
        rt.localScale = Vector3.one * 0.003f;   // 100 px = 0.3 m
        var knob = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Knob.psd");
        Image Disc(string name, float size, Color c)
        {
            var im = new GameObject(name, typeof(RectTransform)).AddComponent<Image>();
            im.transform.SetParent(go.transform, false);
            im.rectTransform.sizeDelta = new Vector2(size, size);
            im.sprite = knob;
            im.color = c;
            im.raycastTarget = false;
            return im;
        }
        Disc("Back", 100, new Color(UiTheme.Ink.r, UiTheme.Ink.g, UiTheme.Ink.b, 0.45f));
        var fill = Disc("Fill", 100, UiTheme.Brass);
        fill.type = Image.Type.Filled;
        fill.fillMethod = Image.FillMethod.Radial360;
        fill.fillOrigin = (int)Image.Origin360.Top;
        fill.fillClockwise = false;
        Disc("Inner", 64, new Color(UiTheme.Ink.r, UiTheme.Ink.g, UiTheme.Ink.b, 0.9f));
        var panel = new GameObject("OrderPanel", typeof(RectTransform)).AddComponent<Image>();
        panel.transform.SetParent(go.transform, false);
        panel.rectTransform.sizeDelta = new Vector2(460, 170);
        panel.rectTransform.anchoredPosition = new Vector2(0, 140);
        panel.sprite = Ui.Round;
        panel.type = Image.Type.Sliced;
        panel.pixelsPerUnitMultiplier = 24f / UiTheme.RMd;
        panel.color = new Color(UiTheme.Cream.r, UiTheme.Cream.g, UiTheme.Cream.b, 0.95f);
        panel.raycastTarget = false;
        var label = new GameObject("Order", typeof(RectTransform)).AddComponent<TextMeshProUGUI>();
        label.transform.SetParent(panel.transform, false);
        label.rectTransform.sizeDelta = new Vector2(460, 170);
        label.font = font;
        label.enableAutoSizing = true;
        label.fontSizeMin = 24;
        label.fontSizeMax = 40;
        label.alignment = TextAlignmentOptions.Left;
        label.margin = new Vector4(UiTheme.L, UiTheme.S, UiTheme.L, UiTheme.S);
        label.color = UiTheme.Ink;
        label.raycastTarget = false;
        go.SetActive(false);
        return go;
    }

    static TMP_FontAsset SdfFont(string family, string text)
    {
        var path = $"Assets/Fonts/{family}/{family} SDF.asset";
        var fa = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(path);
        if (fa == null)
        {
            var font = AssetDatabase.LoadAssetAtPath<Font>($"Assets/Fonts/{family}/{family}.ttf");
            fa = TMP_FontAsset.CreateFontAsset(font, 90, 9, GlyphRenderMode.SDFAA, 1024, 1024, AtlasPopulationMode.Dynamic, false);
            fa.name = $"{family} SDF";
            AssetDatabase.CreateAsset(fa, path);
            fa.atlasTexture.name = $"{family} SDF Atlas";
            AssetDatabase.AddObjectToAsset(fa.atlasTexture, fa);
            fa.material.name = $"{family} SDF Material";
            AssetDatabase.AddObjectToAsset(fa.material, fa);
        }
        fa.TryAddCharacters(text + "0123456789.Rp ");
        EditorUtility.SetDirty(fa);
        AssetDatabase.SaveAssets();
        return fa;
    }

    static TMP_FontAsset ChalkFont(string text) => SdfFont("Caveat", text);
    static TMP_FontAsset UiFont(string text) => SdfFont("Fredoka", text);   // HUD, order labels, tap hint

    static Material ChalkMaterial(TMP_FontAsset fa)
    {
        var grain = GrainTexture($"{FontDir}/ChalkGrain.png");
        var m = new Material(fa.material) { name = "Chalk", shader = Shader.Find("TextMeshPro/Distance Field") };
        m.SetColor(ShaderUtilities.ID_FaceColor, new Color(0.94f, 0.94f, 0.90f, 0.92f));
        m.SetTexture(ShaderUtilities.ID_FaceTex, grain);
        m.SetTextureScale(ShaderUtilities.ID_FaceTex, new Vector2(4, 4));
        m.SetFloat(ShaderUtilities.ID_FaceDilate, -0.05f);
        m.SetFloat(ShaderUtilities.ID_OutlineSoftness, 0.08f);
        m.EnableKeyword(ShaderUtilities.Keyword_Underlay);
        m.SetColor(ShaderUtilities.ID_UnderlayColor, new Color(1, 1, 1, 0.12f));
        m.SetFloat(ShaderUtilities.ID_UnderlaySoftness, 0.6f);
        m.SetFloat(ShaderUtilities.ID_UnderlayDilate, 0.4f);
        return SaveAsset(m, $"{FontDir}/Chalk.mat");
    }

    // Fake sunshine through a wall window (URP Mobile: no volumetrics, no additional-light shadows):
    // HDR outdoor backdrop behind the glass, an additive light shaft and a floor patch (with the mullion's
    // shadow) projected along dir, a warm unshadowed spot, and dust motes drifting in the beam.
    // side +1 = window in the +X wall, -1 = in the x=0 wall; tag prefixes every saved asset and the light, because
    // SaveAsset deletes an existing path and a shared path would strip the first window's materials.
    static void AddSunshine(Transform parent, Transform lighting, Bounds glass, float patchY, float side = 1, string tag = "")
    {
        var dir = new Vector3(-side, -1f, -0.15f).normalized;   // from outdoors, 45 deg down
        var x = side > 0 ? glass.min.x - 0.01f : glass.max.x + 0.01f;
        var near = new[] { new Vector3(x, glass.max.y, glass.min.z), new Vector3(x, glass.max.y, glass.max.z),
                           new Vector3(x, glass.min.y, glass.max.z), new Vector3(x, glass.min.y, glass.min.z) };
        var far = near.Select(p => p + dir * ((patchY - p.y) / dir.y)).ToArray();

        // shaft: 4 side quads, bright at the glass, fading toward the floor
        var v = new List<Vector3>();
        var c = new List<Color>();
        var tri = new List<int>();
        for (int i = 0; i < 4; i++)
        {
            int j = (i + 1) % 4, k = v.Count;
            v.AddRange(new[] { near[i], near[j], far[j], far[i] });
            c.AddRange(new[] { new Color(1, 1, 1, 0.08f), new Color(1, 1, 1, 0.08f), new Color(1, 1, 1, 0.012f), new Color(1, 1, 1, 0.012f) });
            tri.AddRange(new[] { k, k + 1, k + 2, k, k + 2, k + 3 });
        }
        var shaftMesh = new Mesh { name = "SunShaft", vertices = v.ToArray(), colors = c.ToArray(), triangles = tri.ToArray() };
        MeshObject(parent, "Sun Shaft", SaveAsset(shaftMesh, $"{GenDir}/{tag}SunShaft.asset"),
            Additive(tag + "SunShaft", Texture2D.whiteTexture, new Color(1f, 0.86f, 0.62f, 1f)));

        var patchMesh = new Mesh { name = "SunPatch", vertices = far, uv = new[] { new Vector2(0, 1), new Vector2(1, 1), new Vector2(1, 0), new Vector2(0, 0) },
            triangles = new[] { 0, 1, 2, 0, 2, 3 } };
        MeshObject(parent, "Sun Patch", SaveAsset(patchMesh, $"{GenDir}/{tag}SunPatch.asset"),
            Additive(tag + "SunPatch", PatchTexture($"{GenDir}/{tag}SunPatch.png"), new Color(1f, 0.86f, 0.62f, 0.55f)));

        var sky = GameObject.CreatePrimitive(PrimitiveType.Quad);
        Object.DestroyImmediate(sky.GetComponent<Collider>());
        sky.name = "Outdoor Backdrop";
        sky.transform.SetParent(parent, false);
        // Just behind the wall's outer face, 1.5 x 1.44 m: any taller and the diorama camera sees it over the
        // 2.40 wall top (rays from (4,7.714,7.92) clear y=2.40 at x=8 at y<2.32 on the x=8.06 plane; backdrop top 2.27).
        sky.transform.SetPositionAndRotation(new Vector3(side > 0 ? glass.max.x + 0.02f : glass.min.x - 0.02f, 1.55f, glass.center.z),
            Quaternion.Euler(0, 90 * side, 0));
        sky.transform.localScale = new Vector3(1.5f, 1.44f, 1);
        var skyMat = new Material(Shader.Find("Universal Render Pipeline/Unlit")) { name = tag + "OutdoorBackdrop" };
        skyMat.SetTexture("_BaseMap", SkyTexture($"{GenDir}/{tag}OutdoorSky.png"));
        skyMat.SetColor("_BaseColor", new Color(1.6f, 1.6f, 1.6f, 1));   // HDR: bloom glow through the glass
        var skyR = sky.GetComponent<MeshRenderer>();
        skyR.sharedMaterial = SaveAsset(skyMat, $"{GenDir}/{tag}OutdoorBackdrop.mat");
        skyR.shadowCastingMode = ShadowCastingMode.Off;
        skyR.receiveShadows = false;

        var spot = AddLight(lighting, tag + "Window Sun Light", LightType.Spot, new Vector3(x - 0.05f * side, glass.center.y + 0.3f, glass.center.z), 2f, 4.5f);
        spot.spotAngle = 55;
        spot.color = new Color(1f, 0.88f, 0.70f);
        spot.transform.rotation = Quaternion.LookRotation(dir);

        var dust = new GameObject("Sun Dust").AddComponent<ParticleSystem>();
        dust.transform.SetParent(parent, false);
        dust.transform.SetPositionAndRotation((near.Aggregate(Vector3.zero, (a, p) => a + p) + far.Aggregate(Vector3.zero, (a, p) => a + p)) / 8, Quaternion.LookRotation(dir));
        var main = dust.main;
        main.startLifetime = 8;
        main.startSpeed = 0.02f;
        main.startSize = new ParticleSystem.MinMaxCurve(0.03f, 0.06f);
        main.startColor = new Color(1f, 0.92f, 0.75f, 0.8f);
        main.maxParticles = 120;
        main.prewarm = true;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        var em = dust.emission;
        em.rateOverTime = 14;
        var sh = dust.shape;
        sh.shapeType = ParticleSystemShapeType.Box;
        sh.scale = new Vector3(glass.size.z * 0.9f, glass.size.y * 0.7f, Vector3.Distance(near[0], far[0]) * 0.8f);
        var noise = dust.noise;
        noise.enabled = true;
        noise.strength = 0.03f;
        noise.frequency = 0.3f;
        dust.GetComponent<ParticleSystemRenderer>().sharedMaterial =
            Additive(tag + "SunDust", AssetDatabase.GetBuiltinExtraResource<Texture2D>("Default-Particle.psd"), Color.white);
    }

    static Transform MeshObject(Transform parent, string name, Mesh mesh, Material mat)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.AddComponent<MeshFilter>().sharedMesh = mesh;
        var r = go.AddComponent<MeshRenderer>();
        r.sharedMaterial = mat;
        r.shadowCastingMode = ShadowCastingMode.Off;
        r.receiveShadows = false;
        return go.transform;
    }

    // URP Particles/Unlit, additive, no depth write: the faked sun beam and the dust motes.
    static Material Additive(string name, Texture tex, Color color)
    {
        var m = new Material(Shader.Find("Universal Render Pipeline/Particles/Unlit")) { name = name };
        m.SetTexture("_BaseMap", tex);
        m.SetColor("_BaseColor", color);
        m.SetFloat("_Surface", 1);
        m.SetFloat("_Blend", 2);
        m.SetFloat("_Cull", 0);
        m.SetFloat("_ZWrite", 0);
        m.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
        m.SetFloat("_DstBlend", (float)BlendMode.One);
        m.SetOverrideTag("RenderType", "Transparent");
        m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        m.renderQueue = 3000;
        return SaveAsset(m, $"{GenDir}/{name}.mat");
    }

    // Phase 0 textures: swap glTFast palette materials for Shop/SurfaceTriplanar (palette colour × CC0 texture detail).
    // Static renderers project in world space (floor modules tile seamlessly), moving ones in object space; baked AO
    // vertex colour only where the mesh has it. A material whose textures are absent stays the glTFast one.
    static void ApplySurfaces()
    {
        var shader = Shader.Find("Shop/SurfaceTriplanar");
        if (shader == null)
        {
            fails.Add("Shop/SurfaceTriplanar shader missing or failed to compile");
            return;
        }
        Directory.CreateDirectory($"{GenDir}/Surfaces");
        var made = new Dictionary<string, Material>();
        foreach (var r in Object.FindObjectsByType<MeshRenderer>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            var mesh = r.GetComponent<MeshFilter>()?.sharedMesh;
            bool obj = !GameObjectUtility.GetStaticEditorFlags(r.gameObject).HasFlag(StaticEditorFlags.BatchingStatic);
            bool vc = mesh != null && mesh.HasVertexAttribute(VertexAttribute.Color);
            var mats = r.sharedMaterials;
            bool changed = false;
            for (int i = 0; i < mats.Length; i++)
            {
                var src = mats[i];
                if (src == null || !SurfaceTile.TryGetValue(src.name, out var s))
                {
                    continue;
                }
                var albedo = SurfaceTexture(src.name, "albedo", false);
                var normal = SurfaceTexture(src.name, "normal", true);
                var rough = SurfaceTexture(src.name, "rough", false);
                if (albedo == null || normal == null)
                {
                    continue;
                }
                var key = src.name + (obj ? "_obj" : "") + (vc ? "_vc" : "");
                if (!made.TryGetValue(key, out var m))
                {
                    m = new Material(shader) { name = key };
                    m.SetColor("_BaseColor", src.GetColor("baseColorFactor"));
                    m.SetFloat("_Metallic", src.GetFloat("metallicFactor"));
                    m.SetFloat("_Smoothness", 1 - src.GetFloat("roughnessFactor"));
                    m.SetTexture("_BaseMap", albedo);
                    m.SetTexture("_BumpMap", normal);
                    m.SetFloat("_TileSize", s.tile);
                    m.SetFloat("_Detail", s.detail);
                    if (rough != null)
                    {
                        m.SetTexture("_RoughMap", rough);
                        m.SetFloat("_RoughDetail", s.rough);
                    }
                    m.SetFloat("_ObjectSpace", obj ? 1 : 0);
                    m.SetFloat("_VertexColor", vc ? 1 : 0);
                    if (obj) m.EnableKeyword("_OBJECT_SPACE");
                    if (vc) m.EnableKeyword("_VERTEX_COLOR");
                    made[key] = m = SaveAsset(m, $"{GenDir}/Surfaces/{key}.mat");
                }
                mats[i] = m;
                changed = true;
            }
            if (changed)
            {
                r.sharedMaterials = mats;
            }
        }
        Debug.Log($"ShopSceneBuilder.ApplySurfaces: {made.Count} material(s): {string.Join(", ", made.Keys.OrderBy(k => k))}");
        if (made.Count == 0 && Directory.Exists(SurfaceTexDir) && Directory.GetFiles(SurfaceTexDir, "*_albedo.jpg").Length > 0)
        {
            fails.Add("ApplySurfaces: textures present but no material matched (glTFast material names changed?)");
        }
    }

    // Import settings applied once: 1K, mipmaps (the shader reads the smallest mip as the mean), repeat, normal map type, linear roughness.
    static Texture2D SurfaceTexture(string mat, string kind, bool normal)
    {
        var path = $"{SurfaceTexDir}/{mat}_{kind}.jpg";
        if (AssetImporter.GetAtPath(path) is not TextureImporter imp)
        {
            return null;
        }
        var type = normal ? TextureImporterType.NormalMap : TextureImporterType.Default;
        bool srgb = kind != "rough";
        if (imp.textureType != type || imp.maxTextureSize != 1024 || !imp.mipmapEnabled || imp.wrapMode != TextureWrapMode.Repeat || (!normal && imp.sRGBTexture != srgb))
        {
            imp.textureType = type;
            imp.maxTextureSize = 1024;
            imp.mipmapEnabled = true;
            imp.wrapMode = TextureWrapMode.Repeat;
            if (!normal) imp.sRGBTexture = srgb;
            imp.SaveAndReimport();
        }
        return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
    }

    // Rerunnable save: delete, create, return the same object (so a rebuild never duplicates assets).
    static T SaveAsset<T>(T obj, string path) where T : Object
    {
        AssetDatabase.DeleteAsset(path);
        AssetDatabase.CreateAsset(obj, path);
        return obj;
    }

    static Texture2D WriteTexture(string path, Texture2D tex, TextureWrapMode wrap)
    {
        File.WriteAllBytes(path, tex.EncodeToPNG());
        Object.DestroyImmediate(tex);
        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
        var imp = (TextureImporter)AssetImporter.GetAtPath(path);
        imp.wrapMode = wrap;
        imp.mipmapEnabled = false;
        imp.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
    }

    // 256^2 chalk grain: value noise with a few dropped texels so the chalk looks broken, not printed.
    static Texture2D GrainTexture(string path)
    {
        var rnd = new System.Random(7);
        var t = new Texture2D(256, 256, TextureFormat.RGB24, false);
        for (int y = 0; y < 256; y++)
        {
            for (int x = 0; x < 256; x++)
            {
                var v = 1f - 0.35f * (float)rnd.NextDouble();
                if (rnd.NextDouble() < 0.12)
                {
                    v = 0.35f;
                }
                t.SetPixel(x, y, new Color(v, v, v));
            }
        }
        t.Apply();
        return WriteTexture(path, t, TextureWrapMode.Repeat);
    }

    // 128^2 white patch: soft rim, plus the mullion's stripe of shadow down the middle.
    static Texture2D PatchTexture(string path)
    {
        var t = new Texture2D(128, 128, TextureFormat.RGBA32, false);
        for (int y = 0; y < 128; y++)
        {
            for (int x = 0; x < 128; x++)
            {
                float u = (x + 0.5f) / 128f, v = (y + 0.5f) / 128f;
                var a = Mathf.SmoothStep(0, 1, Mathf.Min(u, 1 - u) / 0.18f) * Mathf.SmoothStep(0, 1, Mathf.Min(v, 1 - v) / 0.18f);
                if (Mathf.Abs(u - 0.5f) < 0.025f)
                {
                    a *= 0.15f;
                }
                t.SetPixel(x, y, new Color(1, 1, 1, a));
            }
        }
        t.Apply();
        return WriteTexture(path, t, TextureWrapMode.Clamp);
    }

    // 4 x 256 outdoors: greenery at the bottom, warm haze above it, sky at the top.
    static Texture2D SkyTexture(string path)
    {
        var t = new Texture2D(4, 256, TextureFormat.RGB24, false);
        var low = new Color(0.45f, 0.60f, 0.35f);
        var haze = new Color(1.00f, 0.93f, 0.80f);
        var sky = new Color(0.62f, 0.80f, 0.95f);
        for (int y = 0; y < 256; y++)
        {
            var v = (y + 0.5f) / 256f;
            var col = v < 0.25f ? low : v < 0.40f ? Color.Lerp(low, haze, (v - 0.25f) / 0.15f) : Color.Lerp(haze, sky, (v - 0.40f) / 0.60f);
            for (int x = 0; x < 4; x++)
            {
                t.SetPixel(x, y, col);
            }
        }
        t.Apply();
        return WriteTexture(path, t, TextureWrapMode.Clamp);
    }

    // Bakes the reflection probe, then renders the game camera and a top-down plan to /tmp for review.
    // Needs a GPU: run batchmode WITHOUT -nographics: -executeMethod ShopSceneBuilder.Capture
    public static void Capture()
    {
        var scene = EditorSceneManager.OpenScene(ScenePath);
        var probe = GameObject.Find("Shop/Lighting/Reflection Probe").GetComponent<ReflectionProbe>();
        Directory.CreateDirectory(Path.GetDirectoryName(ProbePath));
        if (!Lightmapping.BakeReflectionProbe(probe, ProbePath))
        {
            throw new Exception("reflection probe bake failed");
        }
        AssetDatabase.ImportAsset(ProbePath);
        probe.customBakedTexture = AssetDatabase.LoadAssetAtPath<Texture>(ProbePath);
        EditorSceneManager.SaveScene(scene);

        var cam = Camera.main;
        // ponytail: the first offline render of a batchmode session comes out with black albedo (Showroom too);
        // a throwaway warm-up frame fixes it. Drop it if a future editor renders the first frame correctly.
        Shot(cam, 64, 36, "/tmp/shopscene_warmup.png");
        Shot(cam, 1920, 1080, "/tmp/shopscene_16x9.png");
        Shot(cam, 1440, 1080, "/tmp/shopscene_4x3.png");
        var top = new GameObject("Top Camera").AddComponent<Camera>();
        top.orthographic = true;
        top.orthographicSize = 3.3f;
        top.transform.SetPositionAndRotation(new Vector3(4, 20, 3), Quaternion.Euler(90, 0, 0));   // x right, +Z up
        Shot(top, 1920, 1080, "/tmp/shopscene_top.png");
        Object.DestroyImmediate(top.gameObject);

        // Chalk menu close-up, straight on from the room.
        var menuCam = new GameObject("Menu Camera").AddComponent<Camera>();
        menuCam.fieldOfView = 40;
        menuCam.transform.SetPositionAndRotation(new Vector3(3.25f, 1.90f, 1.90f), Quaternion.Euler(0, 180, 0));
        Shot(menuCam, 1600, 1200, "/tmp/shopscene_menu.png");
        Object.DestroyImmediate(menuCam.gameObject);

        // Right-wall window from the barista pocket: opening, frame, backdrop, shaft and floor patch.
        var winCam = new GameObject("Window Camera").AddComponent<Camera>();
        winCam.transform.SetPositionAndRotation(new Vector3(4.6f, 1.7f, 3.2f), Quaternion.LookRotation(new Vector3(7.5f, 1.0f, 1.9f) - new Vector3(4.6f, 1.7f, 3.2f)));
        Shot(winCam, 1920, 1080, "/tmp/shopscene_window.png");
        Object.DestroyImmediate(winCam.gameObject);

        // Queue: 4 stand-in customers (one ordering, three queued) with the game camera, then removed again
        // so the saved scene keeps only the inactive template.
        var spawner = Object.FindAnyObjectByType<CustomerSpawner>();
        if (spawner != null)
        {
            var clones = new List<GameObject>();
            for (int i = 0; i < 4; i++)
            {
                var c = Object.Instantiate(spawner.template);
                c.gameObject.SetActive(true);
                var at = i == 0 ? spawner.orderPoint.position : spawner.queueSlots[i - 1].position;
                c.transform.SetPositionAndRotation(at, Quaternion.Euler(0, i == 0 ? spawner.orderPoint.eulerAngles.y : 180f, 0));
                clones.Add(c.gameObject);
            }
            Shot(cam, 1920, 1080, "/tmp/shopscene_queue.png");
            foreach (var c in clones)
            {
                Object.DestroyImmediate(c);
            }
        }

        // Overlay canvases do not render into a camera target. Temporarily switch GameUI to camera-space for previews;
        // restore its authored state afterward and leave the saved scene untouched.
        var gameUi = GameObject.Find("GameUI");
        if (gameUi != null)
        {
            var canvas = gameUi.GetComponent<Canvas>();
            var summary = gameUi.transform.Find("Summary");
            var wasActive = summary.gameObject.activeSelf;
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = cam;
            canvas.planeDistance = 1;
            Shot(cam, 1920, 1080, "/tmp/shopscene_hud.png");
            Shot(cam, 2400, 1080, "/tmp/shopscene_hud_20x9.png");
            summary.gameObject.SetActive(true);
            Shot(cam, 1920, 1080, "/tmp/shopscene_summary.png");
            Shot(cam, 1440, 1080, "/tmp/shopscene_summary_4x3.png");
            Shot(cam, 2400, 1080, "/tmp/shopscene_summary_20x9.png");
            summary.gameObject.SetActive(wasActive);
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.worldCamera = null;
        }
    }

    static void Shot(Camera cam, int w, int h, string path)
    {
        var rig = cam.GetComponent<ShopCameraRig>();
        if (rig != null)
        {
            cam.fieldOfView = rig.FovFor((float)w / h);
        }
        var rt = new RenderTexture(w, h, 24);
        cam.targetTexture = rt;
        Canvas.ForceUpdateCanvases();
        cam.Render();
        RenderTexture.active = rt;
        var tex = new Texture2D(w, h, TextureFormat.RGB24, false);
        tex.ReadPixels(new Rect(0, 0, w, h), 0, 0);
        File.WriteAllBytes(path, tex.EncodeToPNG());
        cam.targetTexture = null;
        RenderTexture.active = null;
        Object.DestroyImmediate(rt);
    }
}
