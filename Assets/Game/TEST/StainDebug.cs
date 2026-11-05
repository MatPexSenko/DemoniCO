// using UnityEngine;
//
// /// Временный диагностический компонент. Повесьте на любой объект, зажмите ЛКМ над пятном
// /// и читайте консоль. Удалить после отладки.
// public class StainDebug : MonoBehaviour
// {
//     [SerializeField] Camera cam;
//     float nextLog;
//
//     void Awake() { if (!cam) cam = Camera.main; }
//
//     void Update()
//     {
//         if (!Input.GetMouseButton(0) || Time.time < nextLog) return;
//         nextLog = Time.time + 0.5f;
//
//         var stains = FindObjectsByType<StainModel>(FindObjectsSortMode.None);
//         Debug.Log($"[1] StainModel в сцене: {stains.Length}");
//         if (stains.Length == 0) return;
//
//         Ray ray = cam.ScreenPointToRay(Input.mousePosition);
//         if (!Physics.Raycast(ray, out var hit, 200f, ~0, QueryTriggerInteraction.Ignore))
//         { Debug.Log("[2] Луч НЕ попал ни в один коллайдер (у пола нет Collider?)"); return; }
//
//         int layer = hit.collider.gameObject.layer;
//         Debug.Log($"[2] Луч попал в '{hit.collider.name}', слой '{LayerMask.LayerToName(layer)}' ({layer}), точка {hit.point}");
//
//         foreach (var s in stains)
//         {
//             if (s.Projector == null) { Debug.Log($"[3] {s.name}: Projector null (Awake не отработал?)"); continue; }
//             Vector3 l = s.transform.InverseTransformPoint(hit.point) - s.Projector.pivot;
//             Vector3 size = s.Projector.size;
//             bool inside = Mathf.Abs(l.x) <= size.x * 0.5f && Mathf.Abs(l.y) <= size.y * 0.5f
//                                                           && Mathf.Abs(l.z) <= size.z * 0.5f;
//             Debug.Log($"[3] {s.name}: локально {l}, полуразмеры ({size.x * 0.5f}, {size.y * 0.5f}, {size.z * 0.5f}), " +
//                       $"внутри бокса: {inside}, очищено {s.CleanedRatio:P1}, активных пикселей {s.ActiveArea}/{s.InitialArea}",
//                 s);
//         }
//     }
//
//     void OnGUI()
//     {
//         var stains = FindObjectsByType<StainModel>(FindObjectsSortMode.None);
//         string t = $"Пятен: {stains.Length}";
//         foreach (var s in stains) t += $"\n{s.name}: {s.CleanedRatio:P1} (активно {s.ActiveArea}/{s.InitialArea})";
//         GUI.Label(new Rect(10, 10, 500, 200), t);
//     }
// }