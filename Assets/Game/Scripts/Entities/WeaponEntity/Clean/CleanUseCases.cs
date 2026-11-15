using Atomic.Entities;
using UnityEngine;
using System.Collections.Generic;

namespace Game
{
    public static class CleanUseCases
    {
        private static readonly int MaskId = Shader.PropertyToID("_Mask");
        
        static readonly Collider[] buffer = new Collider[32];
        
        // public static void RayClean(Vector3 position, Vector3 direction, float distance, LayerMask layerMask,
        //     IWeaponEntity weapon)
        // {
        //     if (!Physics.Raycast(position, direction, out RaycastHit hit, distance, layerMask))
        //         return;
        //
        //     if (hit.collider.gameObject.TryGetComponent<IGameEntity>(out var entity) && entity.HasBucketTag())
        //     {
        //         CleanMop(entity, weapon);
        //         return;
        //     }
        //     
        //     int n = Physics.OverlapSphereNonAlloc(hit.point, 1, buffer, layerMask);
        //     for (int i = 0; i < n; i++)
        //     {
        //         CleanTarget(buffer[i], weapon, hit.textureCoord);
        //         // if (!stain) continue;
        //         //
        //         // Vector3 closest = buffer[i].ClosestPoint(hit.point);
        //         // float d = Vector3.Distance(closest, hit.point);
        //         // float falloff = 1f - Mathf.Clamp01(d / radius);   // в центре 1, на краю 0
        //         //
        //         // stain.Clean(power * falloff * Time.deltaTime, tool);
        //         
        //     }
        // }
        
        public static void RayClean(Vector3 position, Vector3 direction, float distance,
            LayerMask layerMask,  IWeaponEntity weapon, float radius = 1f)
        {
            if (!Physics.Raycast(position, direction, out RaycastHit hit, distance, layerMask))
                return;

            if (hit.collider.TryGetComponent<IGameEntity>(out var entity) && entity.HasBucketTag())
            {
                CleanMop(entity, weapon);
                return;
            }

            int n = Physics.OverlapSphereNonAlloc(hit.point, radius, buffer, layerMask);
            for (int i = 0; i < n; i++)
            {
                Collider col = buffer[i];

                // Тот, в кого попал луч: UV уже есть
                if (col == hit.collider)
                {
                    CleanTarget(col, weapon, hit.textureCoord);
                    continue;
                }

                // Остальные: ищем свою точку и свой UV
                if (TryGetUV(col, hit, radius, out Vector2 uv))
                    CleanTarget(col, weapon, uv);
            }
        }

        static bool TryGetUV(Collider col, RaycastHit center, float radius, out Vector2 uv)
        {
            uv = default;

            // 1) Вдоль нормали: подходит для объектов под или над центром кисти
            //    (наложенные коллайдеры, нижние слои)
            var ray = new Ray(center.point + center.normal * radius, -center.normal);
            if (col.Raycast(ray, out RaycastHit h, radius * 2f))
            {
                uv = h.textureCoord;
                return true;
            }

            // 2) В сторону объекта: подходит для соседних поверхностей (стена рядом с полом)
            Vector3 target = col.bounds.ClosestPoint(center.point);
            Vector3 dir = target - center.point;
            float len = dir.magnitude;
            if (len < 0.0001f) return false;
            dir /= len;

            ray = new Ray(center.point - dir * 0.05f, dir);
            if (col.Raycast(ray, out h, len + 0.1f))
            {
                uv = h.textureCoord;
                return true;
            }

            return false;
        }
        
        private static bool CleanTarget(Collider collider, IWeaponEntity weapon, Vector2 uv)
        {
            if (collider.TryGetComponent(out IGameEntity entity) && entity.HasCleanableTag() && weapon.HasMopTag() && weapon.GetHealth().Value >0)
            {
                entity.GetCleanCommand().Invoke(weapon, uv);
                weapon.GetHealth().Value -= 1;
                return true;
            }
            return false;
        }
        
        public static void RayCleanTrash(Vector3 position, Vector3 direction, float distance, LayerMask layerMask,
            IWeaponEntity weapon)
        {
            if (!Physics.Raycast(position, direction, out RaycastHit hit, distance, layerMask))
                return;

            CleanTrash(hit.collider, weapon);
        }

        private static bool CleanTrash(Collider collider, IWeaponEntity weapon)
        {
            if (collider.TryGetComponent(out IGameEntity entity) && entity.HasCleanableTag() && weapon.HasTrashBagTag() && weapon.GetHealth().Value >0 )
            {
                entity.GetCleanTrashCommand().Invoke(weapon);
                weapon.GetHealth().Value -= 1;
                return true;
            }
            return false;
        }

        public static bool CleanMop(IGameEntity bucket, IWeaponEntity mop)
        {
            var health = bucket.GetHealth().Value;

            if (health > 0)
            {
                mop.GetHealth().Value = mop.GetMaxHealth().Value;
                bucket.GetHealth().Value -= 1;
                return true;
            }
            return false;
        }

        public static bool CleanTexture(this IGameEntity entity, Texture2D brush , Vector2 uv)
        {
            var mat = entity.GetDirtMaskMaterial().Value;
            Texture2D text = mat.GetTexture(MaskId) as Texture2D;
            
            int startX = (int)(uv.x * text.width) - brush.width / 2;
            int startY = (int)(uv.y * text.height) - brush.height / 2;
            
            for (int y = 0; y < brush.height; y++)
            {
                int ty = startY + y;
                if (ty < 0 || ty >= text.height) continue;

                for (int x = 0; x < brush.width; x++)
                {
                    int tx = startX + x;
                    if (tx < 0 || tx >= text.width) continue;

                    Color brushC = brush.GetPixel(x, y);
                    Color dirtC = text.GetPixel(tx, ty);

                    text.SetPixel(tx, ty,
                        new Color(0, dirtC.g * brushC.g, 0, brushC.a * dirtC.a));
                }
            }
            text.Apply();
            return true;
        }
    }
}