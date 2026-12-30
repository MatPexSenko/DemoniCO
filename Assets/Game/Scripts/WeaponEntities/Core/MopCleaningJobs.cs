using System;
using Game.GameEntities;
using Unity.Collections;
using Unity.Jobs;
using Unity.Profiling;
using UnityEngine;
using Zenject;

namespace Game.WeaponEntities
{
    // One workspace per character. No borrowed texture memory or Unity objects go into the job.
    public sealed class MopCleaningJobs : ILateTickable, IDisposable
    {
        private static readonly ProfilerMarker PrepareMarker = new("DemoniCO.Clean.Prepare");
        private static readonly ProfilerMarker ScheduleMarker = new("DemoniCO.Clean.Schedule");
        private static readonly ProfilerMarker CompleteMarker = new("DemoniCO.Clean.Complete");
        private static readonly ProfilerMarker ApplyMarker = new("DemoniCO.Clean.Apply");

        private readonly Action _finish;
        private NativeList<BrushPixel> _stamp;
        private NativeList<BrushPixel> _ordered;
        private NativeList<Color32> _pixels;
        private NativeArray<CleanJobResult> _result;
        private BrushComponent _brush;
        private int _radius;
        private JobHandle _handle;
        private DirtComponent _pending;
        private ResourceComponent _resource;

        public MopCleaningJobs() => _finish = Complete;

        internal void PrepareBrush(BrushComponent brush)
        {
            if (_brush == brush && _radius == brush.Radius) return;
            Complete();
            if (!_stamp.IsCreated)
            {
                _stamp = new NativeList<BrushPixel>(Allocator.Persistent);
                _pixels = new NativeList<Color32>(Allocator.Persistent);
                _result = new NativeArray<CleanJobResult>(1, Allocator.Persistent);
            }
            brush.BuildStamp(_stamp);
            _brush = brush;
            _radius = brush.Radius;
        }

        internal void Schedule(BrushComponent brush, DirtComponent dirt, Vector2 uv, ResourceComponent resource)
        {
            // Nearer hits consume the same budget first. Only the last hit can be deferred.
            Complete();
            CleanMaskJob job;
            using (PrepareMarker.Auto())
            {
                PrepareBrush(brush);
                if (resource.IsEmpty || _stamp.Length == 0 || !dirt.TryCopyMask(_pixels)) return;
                var size = dirt.MaskSize;
                var center = new Vector2Int(Mathf.FloorToInt(uv.x * size.x), Mathf.FloorToInt(uv.y * size.y));
                bool limited = resource.Current < _stamp.Length;
                if (limited)
                {
                    if (!_ordered.IsCreated) _ordered = new NativeList<BrushPixel>(Allocator.Persistent);
                    brush.OrderLimitedStamp(_stamp, _ordered, uv, size, center);
                }
                job = new CleanMaskJob
                {
                    Brush = limited ? _ordered.AsArray() : _stamp.AsArray(),
                    Pixels = _pixels.AsArray(),
                    Result = _result,
                    Budget = resource.Current,
                    Width = size.x,
                    Height = size.y,
                    Center = center
                };
            }

            using (ScheduleMarker.Auto())
            {
                _handle = job.Schedule();
                _pending = dirt;
                _resource = resource;
                dirt.SetPending(_finish);
                JobHandle.ScheduleBatchedJobs();
            }
        }

        public void LateTick() => Complete();

        internal void Complete()
        {
            if (_pending == null) return;
            using (CompleteMarker.Auto())
                _handle.Complete();

            var target = _pending;
            var resource = _resource;
            _pending = null;
            _resource = null;
            using (ApplyMarker.Auto())
            {
                var result = _result[0];
                if (target.ApplyResult(_pixels.AsArray(), result))
                    resource.TrySpend(result.Spent);
            }
        }

        public void Dispose()
        {
            if (_pending != null)
            {
                _handle.Complete();
                _pending.SetPending(null);
                _pending = null;
                _resource = null;
            }
            if (_result.IsCreated) _result.Dispose();
            if (_pixels.IsCreated) _pixels.Dispose();
            if (_ordered.IsCreated) _ordered.Dispose();
            if (_stamp.IsCreated) _stamp.Dispose();
            _brush = null;
        }
    }
}
