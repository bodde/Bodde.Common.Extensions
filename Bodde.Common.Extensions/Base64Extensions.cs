using System.Text;

namespace Bodde.Common.Extensions;

public static class Base64Extensions
{
    extension(string me)
    {
        /// <summary>
        /// Converts a Base64 encoded string to a UTF-8 string.
        /// </summary>
        /// <returns>The decoded string.</returns>
        public string FromBase64()
        {
            var bytes = Convert.FromBase64String(me);
            return Encoding.UTF8.GetString(bytes);
        } 

        /// <summary>
        /// Converts a UTF-8 string to a Base64 encoded string.
        /// </summary>
        /// <returns>The encoded string.</returns>
        public string ToBase64()
        {
            var bytes = Encoding.UTF8.GetBytes(me);
            return Convert.ToBase64String(bytes);
        }
    }
}


