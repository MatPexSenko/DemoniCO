// using UnityEngine;
//
// /// Сфера-очиститель. Вешается на любой объект: когда он пересекается с пятном,
// /// грязь в месте пересечения стирается. Работает по движению объекта в мире,
// /// мышь не нужна (двигайте её физикой, анимацией, скриптом, дроном и т.д.).
// public class CleaningSphere : MonoBehaviour
// {
//     [SerializeField] bool active = true;
//     [SerializeField, Min(0.01f)] float radius = 0.3f;                 // метры, мировой радиус
//     [SerializeField, Range(0.05f, 5f)] float cleanPerSecond = 1.5f;   // сила в центре, ед/сек
//     [SerializeField] float teleportDistance = 5f;                      // дальше за кадр = телепорт, без «протирания»
//     [SerializeField] MopBrush brush;                                   // необязательно: пропуски и шероховатость
//
//     public bool Active { get => active; set => active = value; }
//     public float Radius { get => radius; set => radius = Mathf.Max(0.01f, value); }
//
//     Vector3 lastPos;
//     bool hasLast;
//
//     void OnEnable() => hasLast = false;
//
//     void LateUpdate()
//     {
//         if (!active) { hasLast = false; return; }
//
//         Vector3 pos = transform.position;
//         Vector3 from = hasLast && (pos - lastPos).sqrMagnitude < teleportDistance * teleportDistance
//             ? lastPos : pos;
//         lastPos = pos; hasLast = true;
//
//         StainModel.SweepAll(from, pos, radius, cleanPerSecond * Time.deltaTime, brush);
//     }
//
//     void OnDrawGizmosSelected()
//     {
//         Gizmos.color = new Color(0.2f, 0.8f, 1f, 0.6f);
//         Gizmos.DrawWireSphere(transform.position, radius);
//     }
// }