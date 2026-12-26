using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace FFXI.Memory
{
    /// <summary>
    /// Top-level API instance for reading Final Fantasy XI game memory (chat portion).
    /// </summary>
    public partial class EliteAPI
    {
        /// <summary>
        /// A single parsed chat log entry.
        /// </summary>
        public class ChatEntry
        {
            /// <summary>Gets or sets the chat line type id.</summary>
            public int ChatType { get; set; }

            /// <summary>Gets or sets the rendered color of the chat line.</summary>
            public Color ChatColor { get; set; }

            /// <summary>Gets or sets the first internal index value from the raw feed.</summary>
            public int Index1 { get; set; }

            /// <summary>Gets or sets the second internal index value from the raw feed (used for de-duplication).</summary>
            public int Index2 { get; set; }

            /// <summary>Gets or sets the raw byte length of the chat line.</summary>
            public int Length { get; set; }

            /// <summary>Gets or sets the local timestamp when the entry was parsed.</summary>
            public DateTime Timestamp { get; set; }

            /// <summary>Gets or sets the complete raw comma-separated line from the chat feed.</summary>
            public string RawLine { get; set; }

            /// <summary>Gets or sets the raw message text before cleaning.</summary>
            public string RawText { get; set; }

            /// <summary>Gets or sets the cleaned, display-ready message text.</summary>
            public string Text { get; set; }
        }

        /// <summary>
        /// Reads and parses chat lines from the built-in UDP chat feed.
        /// </summary>
        public class ChatTools
        {
            private readonly IntPtr _instance;

            private readonly Queue<ChatEntry> _chatLog = new Queue<ChatEntry>();

            private int _lastIndex;

            /// <summary>
            /// Gets the number of chat lines currently available in the feed.
            /// Live-verified on the current client.
            /// </summary>
            public int LineCount
            {
                get
                {
                    return GetChatLineCount(_instance);
                }
            }

            /// <summary>
            /// Creates a new ChatTools wrapper for the specified API instance.
            /// </summary>
            /// <param name="apiObject">The opaque API instance handle.</param>
            public ChatTools(IntPtr apiObject)
            {
                _instance = apiObject;
                _chatLog.Clear();
                _lastIndex = -1;
            }

            /// <summary>
            /// Retrieves the raw chat line text at the specified feed index.
            /// Live-verified on the current client.
            /// </summary>
            /// <param name="index">Zero-based chat line index.</param>
            /// <returns>The raw line string, or an empty string if unavailable.</returns>
            public string GetChatLineRaw(int index)
            {
                byte[] array = new byte[2048];
                EliteAPI.GetChatLineRaw(_instance, index, array, 2048);
                return Engine.GameText.Raw.GetString(array).Trim(default(char));
            }

            /// <summary>
            /// Parses the chat line at the specified feed index into a <see cref="ChatEntry"/>.
            /// Live-verified on the current client.
            /// </summary>
            /// <param name="index">Zero-based chat line index.</param>
            /// <returns>The parsed <see cref="ChatEntry"/>, or null if the line is empty.</returns>
            public ChatEntry GetChatLine(int index)
            {
                string text = GetChatLineRaw(index).Trim(default(char));
                if (string.IsNullOrEmpty(text))
                {
                    return null;
                }

                string[] array = text.Split(new char[1] { ',' }, 22, StringSplitOptions.None);
                if (array.Length != 22)
                {
                    return new ChatEntry
                    {
                        RawLine = text,
                        RawText = "ERROR: FantasyFisher failed to parse the chat log properly!",
                        Text = "ERROR: FantasyFisher failed to parse the chat log properly!",
                        ChatColor = Color.Red,
                        ChatType = -1,
                        Index1 = 0,
                        Index2 = 0,
                        Length = 0,
                        Timestamp = DateTime.Now
                    };
                }

                ChatEntry chatEntry = new ChatEntry
                {
                    Timestamp = DateTime.Now,
                    RawLine = text,
                    RawText = array[21],
                    Text = CleanChatLine(array[21])
                };
                try
                {
                    chatEntry.ChatType = short.Parse(array[0], NumberStyles.AllowHexSpecifier);
                }
                catch (Exception)
                {
                    chatEntry.ChatType = -1;
                }

                try
                {
                    int argb = int.Parse(array[3], NumberStyles.AllowHexSpecifier);
                    chatEntry.ChatColor = Color.FromArgb(argb);
                }
                catch
                {
                    chatEntry.ChatColor = Color.Empty;
                }

                try
                {
                    chatEntry.Index1 = int.Parse(array[4], NumberStyles.AllowHexSpecifier);
                    chatEntry.Index2 = int.Parse(array[5], NumberStyles.AllowHexSpecifier);
                }
                catch
                {
                    chatEntry.Index1 = 0;
                    chatEntry.Index2 = 0;
                }

                return chatEntry;
            }

            /// <summary>
            /// Returns the next unread chat line from the internal de-duplicated queue.
            /// Live-verified on the current client.
            /// </summary>
            /// <returns>The next <see cref="ChatEntry"/>, or null if no new lines are available.</returns>
            public ChatEntry GetNextChatLine()
            {
                UpdateInternalLog();
                if (_chatLog.Count == 0)
                {
                    return null;
                }

                return _chatLog.Dequeue();
            }

            private void UpdateInternalLog()
            {
                Stack<ChatEntry> stack = new Stack<ChatEntry>();
                if (_lastIndex < 0)
                {
                    for (int i = 0; i < 50; i++)
                    {
                        ChatEntry chatLine = GetChatLine(i);
                        if (chatLine != null)
                        {
                            if (i == 0)
                            {
                                _lastIndex = chatLine.Index2;
                            }

                            stack.Push(chatLine);
                        }
                    }
                }
                else
                {
                    int num = 0;
                    bool flag = true;
                    for (int j = 0; j < 50; j++)
                    {
                        ChatEntry chatLine2 = GetChatLine(j);
                        if (chatLine2 != null && chatLine2.ChatType != -1)
                        {
                            if (num == 0)
                            {
                                num = chatLine2.Index2;
                            }

                            if (chatLine2.Index2 <= _lastIndex)
                            {
                                flag = false;
                                break;
                            }

                            stack.Push(chatLine2);
                        }
                    }

                    // Nothing readable (e.g. the player name is unavailable while zoning): keep the
                    // position, or every buffered line would be returned again afterwards.
                    if (num == 0)
                    {
                        return;
                    }

                    _lastIndex = num;
                    if (flag)
                    {
                        for (int k = LineCount - 50; k < 0; k++)
                        {
                            ChatEntry chatLine3 = GetChatLine(k);
                            if (chatLine3 != null && chatLine3.ChatType != -1)
                            {
                                if (chatLine3.Index2 <= _lastIndex)
                                {
                                    break;
                                }

                                stack.Push(chatLine3);
                            }
                        }
                    }
                }

                while (0 < stack.Count)
                {
                    _chatLog.Enqueue(stack.Pop());
                }
            }

            /// <summary>
            /// Strips special escape sequences, auto-translation braces, and control characters from a chat line.
            /// </summary>
            /// <param name="line">Raw chat text to clean.</param>
            /// <returns>The cleaned display text.</returns>
            public static string CleanChatLine(string line)
            {
                try
                {
                    List<byte> list = new List<byte>();
                    byte[] bytes = Engine.GameText.Raw.GetBytes(line);
                    int i = 0;
                    while (i < bytes.Length)
                    {
                        byte current = bytes[i];
                        bool hasNext = i + 1 < bytes.Length;
                        byte next = hasNext ? bytes[i + 1] : (byte)0;

                        if (hasNext && IsControlPair(current, next))
                        {
                            if (current == 0xEF && next == 0x27) list.Add((byte)'{');
                            if (current == 0xEF && next == 0x28) list.Add((byte)'}');
                            i += 2;
                        }
                        else if (IsTwoByteCharacter(bytes, i))
                        {
                            // Taken whole, because its second byte can look like a control code.
                            list.Add(current);
                            list.Add(next);
                            i += 2;
                        }
                        else if ((next == 0xFB || next == 0xFC)
                                 && (current < 0x20 || current == 0x7F || !IsTwoByteCharacter(bytes, i + 1)))
                        {
                            // Another control sequence, unless the next byte starts a character of its own.
                            i += 2;
                        }
                        else
                        {
                            if (current == 0x0D || current == 0x0A || current == 0x07) list.Add((byte)' ');
                            else if (current != 0) list.Add(current);
                            i++;
                        }
                    }

                    list.Add(0);
                    string text = Engine.GameText.ShiftJis.GetString(list.ToArray(), 0, list.Count);
                    Match match = Regex.Match(text, "^((?:\\[)?([0-9]+):([0-9]+):([0-9]+)(?:\\])?(\\s[aAmMpP][aAmMpP])?(?:\\])?)");
                    if (match.Success)
                    {
                        text = text.Remove(match.Index, match.Length).Trim();
                    }

                    return text.TrimEnd(default(char));
                }
                catch
                {
                    return line;
                }
            }

            /// <summary>
            /// Whether two bytes are a colour change (0x1E, 0x1F), an auto-translation brace or icon (0xEF), or a prompt
            /// or symbol that is left out of the text.
            /// </summary>
            private static bool IsControlPair(byte first, byte second)
            {
                switch (first)
                {
                    case 0x1E:
                    case 0x1F:
                    case 0xEF:
                        return true;
                    case 0x7F:
                        return second == 0x31;
                    case 0x81:
                        return second == 0xA1 || second == 0x40;
                    case 0x87:
                        return second == 0xB2 || second == 0xB3;
                    default:
                        return false;
                }
            }

            /// <summary>Whether a two-byte Shift-JIS character starts at the index.</summary>
            private static bool IsTwoByteCharacter(byte[] bytes, int index)
            {
                if (index + 1 >= bytes.Length) return false;
                byte first = bytes[index];
                byte second = bytes[index + 1];
                return ((first >= 0x81 && first <= 0x9F) || (first >= 0xE0 && first <= 0xFC))
                       && second >= 0x40 && second != 0x7F && second <= 0xFC;
            }
        }
    }
}
