using UnityEngine;
using UnityEngine.EventSystems;

namespace DesertTribes
{
    /// <summary>Grid placement: pick a building in the HUD, then tap the sand.</summary>
    public class BuildSystem : MonoBehaviour
    {
        public static BuildSystem Instance { get; private set; }
        public bool IsPlacing => _placing.HasValue;
        public BuildingType? PlacingType => _placing;

        private BuildingType? _placing;
        private GameObject _ghost;
        private Vector3 _ghostPos;
        private bool _ghostValid;
        private Vector2 _pressPos;
        private float _pressTime;

        private void Awake() { Instance = this; }

        public void BeginPlacement(BuildingType type)
        {
            CancelPlacement();
            _placing = type;
            _ghost = GameObject.CreatePrimitive(PrimitiveType.Cube);
            _ghost.name = "PlacementGhost";
            _ghost.transform.localScale = new Vector3(3.6f, 2.6f, 3.6f);
            Material mat = new Material(Shader.Find("Standard"))
            {
                color = new Color(0.3f, 0.9f, 0.4f, 0.45f)
            };
            mat.SetFloat("_Mode", 3f);
            mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            mat.SetInt("_ZWrite", 0);
            mat.DisableKeyword("_ALPHATEST_ON");
            mat.EnableKeyword("_ALPHABLEND_ON");
            mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
            mat.renderQueue = 3000;
            _ghost.GetComponent<Renderer>().sharedMaterial = mat;
            PrimitiveBuilder.RemoveCollider(_ghost);
            GameManager.Instance.ShowMessage("اضغط على الرمل لوضع " + Balance.BuildingNameAr(type) +
                " — التكلفة " + Balance.BuildingGoldCost(type) + " ذهب");
        }

        public void CancelPlacement()
        {
            _placing = null;
            if (_ghost != null) Destroy(_ghost);
            _ghost = null;
        }

        private void Update()
        {
            if (!_placing.HasValue) return;
            if (Input.GetKeyDown(KeyCode.Escape) || Input.GetMouseButtonDown(1))
            {
                CancelPlacement();
                return;
            }

            UpdateGhost();

            if (Input.GetMouseButtonDown(0))
            {
                _pressPos = Input.mousePosition;
                _pressTime = Time.time;
            }
            if (Input.GetMouseButtonUp(0))
            {
                bool isClick = Vector2.Distance(_pressPos, Input.mousePosition) < 14f
                               && Time.time - _pressTime < 0.6f;
                bool overUi = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
                if (isClick && !overUi && _ghostValid) Place();
                else if (isClick && !overUi && !_ghostValid)
                    GameManager.Instance.ShowMessage("لا يمكن البناء هنا: المكان مشغول أو خارج القرية");
            }
        }

        private void UpdateGhost()
        {
            Camera cam = Camera.main;
            if (cam == null || _ghost == null) return;
            Ray ray = cam.ScreenPointToRay(Input.mousePosition);
            Plane ground = new Plane(Vector3.up, Vector3.zero);
            if (!ground.Raycast(ray, out float enter)) return;
            Vector3 point = ray.GetPoint(enter);
            // Snap to a 2 m grid.
            point.x = Mathf.Round(point.x / 2f) * 2f;
            point.z = Mathf.Round(point.z / 2f) * 2f;
            point.y = 1.3f;
            _ghostPos = point;
            _ghost.transform.position = point;
            _ghostValid = IsFree(new Vector3(point.x, 0f, point.z));
            _ghost.GetComponent<Renderer>().sharedMaterial.color =
                _ghostValid ? new Color(0.3f, 0.9f, 0.4f, 0.45f) : new Color(0.9f, 0.25f, 0.2f, 0.45f);
        }

        private bool IsFree(Vector3 pos)
        {
            if (GameManager.Instance.InRaid) return false;
            if (pos.magnitude > 18.5f) return false; // inside the walls
            foreach (Building b in GameManager.Instance.PlayerBuildings)
            {
                if (b == null) continue;
                Vector3 bp = b.transform.position;
                float minDist = b.Type == BuildingType.Wall || _placing == BuildingType.Wall ? 2.6f : 4.4f;
                if (Vector2.Distance(new Vector2(pos.x, pos.z), new Vector2(bp.x, bp.z)) < minDist)
                    return false;
            }
            return true;
        }

        private void Place()
        {
            BuildingType type = _placing.Value;
            int cost = Balance.BuildingGoldCost(type);
            if (!GameManager.Instance.TrySpendGold(cost)) return;
            Vector3 pos = new Vector3(_ghostPos.x, 0f, _ghostPos.z);
            Building building = BuildingFactory.Create(type, pos, GameManager.Instance.VillageRoot);
            GameManager.Instance.RegisterPlayerBuilding(building, addToSave: false);
            GameManager.Instance.Save();
            GameManager.Instance.ShowMessage("تم بناء " + Balance.BuildingNameAr(type));
            // Walls stay in placement mode for drawing a line; others finish.
            if (type != BuildingType.Wall) CancelPlacement();
        }
    }
}
