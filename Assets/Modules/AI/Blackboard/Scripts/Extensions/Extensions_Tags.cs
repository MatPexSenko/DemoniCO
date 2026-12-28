using System.Collections.Generic;
using System.Runtime.CompilerServices;
using static Modules.AI.BlackboardKeys;

namespace Modules.AI
{
    public static partial class Extensions
    {
        #region AddTag

        /// <summary>
        /// Adds a tag to the entity.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool AddTag(this Blackboard entity, string tag) => entity.AddTag(NameToId(tag));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool AddTag(this Blackboard entity, BlackboardTagKey tag) => entity.AddTag(tag.Id);

        /// <summary>
        /// Adds a tag to the entity and returns its numeric ID.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool AddTag(this Blackboard entity, string tag, out int id)
        {
            id = NameToId(tag);
            return entity.AddTag(id);
        }

        #endregion

        #region AddTags

        /// <summary>
        /// Adds multiple tags to the entity.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void AddTags(this Blackboard entity, IEnumerable<int> tags)
        {
            if (tags == null)
                return;

            foreach (int tag in tags)
                entity.AddTag(tag);
        }

        /// <summary>
        /// Adds multiple tags by string identifiers.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void AddTags(this Blackboard entity, IEnumerable<string> tags)
        {
            if (tags == null)
                return;

            foreach (string tag in tags)
                entity.AddTag(tag);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void AddTags(this Blackboard entity, IEnumerable<BlackboardTagKey> tags)
        {
            if (tags == null)
                return;

            foreach (BlackboardTagKey tag in tags)
                entity.AddTag(tag.Id);
        }

        #endregion

        #region DelTag

        /// <summary>
        /// Removes a tag from the entity.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool DelTag(this Blackboard entity, string tag) => entity.DelTag(NameToId(tag));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool DelTag(this Blackboard entity, BlackboardTagKey tag) => entity.DelTag(tag.Id);
        #endregion

        #region HasTag

        /// <summary>
        /// Checks if the entity has the specified tag.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool HasTag(this Blackboard entity, string tag) => entity.HasTag(NameToId(tag));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool HasTag(this Blackboard entity, BlackboardTagKey tag) => entity.HasTag(tag.Id);
        
        #endregion

        #region HasAllTags

        /// <summary>
        /// Checks if the entity contains all of the specified tags.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool HasAllTags(this Blackboard entity, params int[] tags)
        {
            for (int i = 0, count = tags.Length; i < count; i++)
                if (!entity.HasTag(tags[i]))
                    return false;

            return true;
        }

        /// <summary>
        /// Checks if the entity has all the specified tags.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool HasAllTags(this Blackboard entity, params string[] tags)
        {
            for (int i = 0, count = tags.Length; i < count; i++)
                if (!entity.HasTag(tags[i]))
                    return false;

            return true;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool HasAllTags(this Blackboard entity, params BlackboardTagKey[] tags)
        {
            for (int i = 0, count = tags.Length; i < count; i++)
                if (!entity.HasTag(tags[i].Id))
                    return false;

            return true;
        }
        
        #endregion

        #region HasAnyTag

        /// <summary>
        /// Checks if the entity has any of the specified tags.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool HasAnyTag(this Blackboard entity, params string[] tags)
        {
            for (int i = 0, count = tags.Length; i < count; i++)
                if (entity.HasTag(tags[i]))
                    return true;

            return false;
        }

        /// <summary>
        /// Checks if the entity contains any of the specified tags.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool HasAnyTag(this Blackboard entity, params int[] tags)
        {
            for (int i = 0, count = tags.Length; i < count; i++)
                if (entity.HasTag(tags[i]))
                    return true;

            return false;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool HasAnyTag(this Blackboard entity, params BlackboardTagKey[] tags)
        {
            for (int i = 0, count = tags.Length; i < count; i++)
                if (entity.HasTag(tags[i].Id))
                    return true;

            return false;
        }

        #endregion
    }
}