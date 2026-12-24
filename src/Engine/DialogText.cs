// DialogText: splits the raw event dialog text exactly as the client does, so that option positions
// match the numbers the client gives its options. See docs/maps.md, "Event dialog".
using System;
using System.Collections.Generic;

namespace FFXI.Memory.Engine
{
    internal static class DialogText
    {
        private const byte SEPARATOR = 0x07;
        private const byte OPTIONS_START = 0x0B;
        private const byte CONTROL = 0x7F;
        private const byte COLOR_1 = 0x1E;
        private const byte COLOR_2 = 0x1F;

        /// <summary>
        /// Splits raw dialog text and removes the control sequences, which the client does not display. Empty options are
        /// included, because the client numbers those too. Returns null, with the whole text as the question, when the
        /// text has no options.
        /// </summary>
        public static List<string> Split(string text, out string question)
        {
            byte[] bytes = GameText.Raw.GetBytes(text);
            var part = new List<byte>();
            List<string> options = null;
            question = null;
            int i = 0;
            while (i < bytes.Length)
            {
                int length = Math.Min(SequenceLength(bytes, i), bytes.Length - i);
                if (options == null && bytes[i] == OPTIONS_START)
                {
                    if (part.Count > 0 && part[part.Count - 1] == SEPARATOR) part.RemoveAt(part.Count - 1);
                    question = TakeText(part);
                    options = new List<string>();
                }
                else if (options != null && bytes[i] == SEPARATOR)
                {
                    options.Add(TakeText(part));
                }
                else if (bytes[i] != CONTROL)
                {
                    for (int k = 0; k < length; k++) part.Add(bytes[i + k]);
                }

                i += length;
            }

            if (options != null) options.Add(TakeText(part));
            else question = TakeText(part);
            return options;
        }

        /// <summary>
        /// Returns the collected text without colour codes (0x1E or 0x1F and the byte after it) and clears it. The
        /// client handles these when it draws a part, so after splitting: a code can be cut off at the end.
        /// </summary>
        private static string TakeText(List<byte> part)
        {
            var text = new List<byte>();
            for (int i = 0; i < part.Count; i++)
            {
                if (part[i] == COLOR_1 || part[i] == COLOR_2) i++;
                else text.Add(part[i]);
            }

            part.Clear();
            return GameText.Raw.GetString(text.ToArray());
        }

        /// <summary>
        /// Bytes the client's parser consumes at once. Bytes inside a sequence are never separators. 0x1E and 0x1F
        /// are ordinary characters at this stage, unlike in chat lines, so a 0x07 after them does separate.
        /// </summary>
        private static int SequenceLength(byte[] bytes, int index)
        {
            if (bytes[index] >= 0x80) return 2; // two-byte character
            if (bytes[index] != CONTROL || index + 1 >= bytes.Length) return 1;
            switch (bytes[index + 1])
            {
                case 0x38:
                    return 4;
                case 0x34:
                case 0x35:
                case 0x36:
                case 0x80:
                case 0x84:
                case 0x86:
                case 0x8C:
                case 0x92:
                    return 3;
                default:
                    return 2;
            }
        }
    }
}
