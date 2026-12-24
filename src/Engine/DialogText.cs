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

        /// <summary>
        /// Splits raw dialog text. The options are uncleaned and include empty ones, because the client numbers
        /// those too. Returns null, with the whole text as the question, when the text has no options.
        /// </summary>
        public static List<string> Split(string text, out string question)
        {
            byte[] bytes = GameText.Raw.GetBytes(text);
            question = text;
            List<string> options = null;
            int start = 0;
            int i = 0;
            while (i < bytes.Length)
            {
                if (options == null && bytes[i] == OPTIONS_START)
                {
                    question = GameText.Raw.GetString(bytes, 0, Math.Max(0, i - 1)); // without the separator before it
                    options = new List<string>();
                    start = i + 1;
                }
                else if (options != null && bytes[i] == SEPARATOR)
                {
                    options.Add(GameText.Raw.GetString(bytes, start, i - start));
                    start = i + 1;
                }

                i += SequenceLength(bytes, i);
            }

            if (options != null) options.Add(GameText.Raw.GetString(bytes, start, bytes.Length - start));
            return options;
        }

        /// <summary>
        /// Bytes the client's parser consumes at once. Bytes inside a sequence are never separators. 0x1E and 0x1F
        /// are ordinary characters to this parser, unlike in chat lines, so a 0x07 after them does separate.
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
