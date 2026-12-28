using System;
using UnityEngine;
using Zenject;

namespace Game.GameEntities
{
    public sealed class FallComponent : IInitializable, IFixedTickable, IDisposable
    {
        private readonly Rigidbody _body;
        private readonly CollisionObserver _collisions;
        private readonly FragileComponent _fragile;
        private readonly float _breakHeight;
        private float _peak;
        private bool _supported;

        public FallComponent(RigidBodyComponent body, CollisionObserver collisions,
            FragileComponent fragile, float breakHeight)
        {
            _body = body.DragBody;
            _collisions = collisions;
            _fragile = fragile;
            _breakHeight = breakHeight;
        }

        public void Initialize()
        {
            _supported = true;
            _collisions.OnContact += CheckLanding;
        }

        public void FixedTick()
        {
            if (_fragile.IsBroken) return;

            // DragComponent disables gravity while the player is holding the object.
            if (!_body.useGravity || _body.isKinematic || _body.IsSleeping())
            {
                _supported = true;
                return;
            }

            float height = _body.worldCenterOfMass.y;
            _peak = _supported ? height : Mathf.Max(_peak, height);
            _supported = false;
        }

        private void CheckLanding(Collision collision)
        {
            if (_supported || _fragile.IsBroken || !_body.useGravity || _body.isKinematic) return;

            for (int i = 0; i < collision.contactCount; i++)
            {
                var contact = collision.GetContact(i);
                if (contact.normal.y < 0.5f) continue;

                _supported = true;
                var center = _body.worldCenterOfMass;
                // PhysX can report a contact just above or below the floor.
                float landingY = center.y;
                if (contact.normal.y > 0.999f)
                    landingY += contact.point.y - contact.thisCollider.bounds.min.y;

                if (_peak - landingY + 0.00001f < _breakHeight) return;

                var surface = new Plane(contact.normal, contact.point);
                _fragile.Break(surface.ClosestPointOnPlane(center), contact.normal);
                return;
            }
        }

        public void Dispose() => _collisions.OnContact -= CheckLanding;
    }
}
