using Mutagen.Bethesda.Plugins.Aspects;
using Mutagen.Bethesda.Plugins.Records;

namespace Mutagen.Bethesda
{
    namespace Plugins.Aspects
    {
        /// <summary>
        /// An interface implemented by Major Records that have descriptions
        /// </summary>
        public interface IHasDescription : IHasDescriptionGetter, IHasDescriptionRequired
        {
            /// <summary>
            /// The description of the record
            /// </summary>
            new String? Description { get; set; }
        }

        /// <summary>
        /// An interface implemented by Major Records that have descriptions
        /// </summary>
        public interface IHasDescriptionGetter : IHasDescriptionRequiredGetter
        {
            /// <summary>
            /// The description of the record
            /// </summary>
            new String? Description { get; }
        }
    }

    public static class IHasDescriptionExt
    {
        /// <summary>
        /// Convenience method to check if either EditorID OR Description field contains a given string
        /// </summary>
        /// <param name="record">description record to check</param>
        /// <param name="str">String to check that either EditorID or Description contains</param>
        /// <returns>True if EITHER EditorID or Description contained string</returns>
        public static bool FieldsContain<TMajor>(this TMajor record, string str)
            where TMajor : IHasDescriptionGetter, IMajorRecordGetter
        {
            if (record.EditorID?.Contains(str) ?? false) return true;
            if (record.Description?.Contains(str) ?? false) return true;
            return false;
        }

        /// <summary>
        /// Convenience method to check if either EditorID OR Description field contains a given string
        /// </summary>
        /// <param name="record">description record to check</param>
        /// <param name="str">String to check that either EditorID or Description contains</param>
        /// <param name="stringComparison">String comparison style to use</param>
        /// <returns>True if EITHER EditorID or Description contained string</returns>
        public static bool FieldsContain<TMajor>(this TMajor record, string str, StringComparison stringComparison)
            where TMajor : IHasDescriptionGetter, IMajorRecordGetter
        {
            if (record.EditorID?.Contains(str, stringComparison) ?? false) return true;
            if (record.Description?.Contains(str, stringComparison) ?? false) return true;
            return false;
        }
    }
}
