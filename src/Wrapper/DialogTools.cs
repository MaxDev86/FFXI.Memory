using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace FFXI.Memory
{
    public partial class EliteAPI
    {
        /// <summary>
        /// Represents a parsed dialog: a question and selectable options extracted from the raw dialog string.
        /// </summary>
        public class DialogInfo
        {
            /// <summary>
            /// Gets or sets the cleaned question text.
            /// </summary>
            public string Question { get; set; }

            /// <summary>
            /// Gets or sets the cleaned selectable option strings.
            /// </summary>
            public List<string> Options { get; set; }

            /// <summary>
            /// Gets or sets the raw dialog text as returned by the client.
            /// </summary>
            public string RawDialog { get; set; }

            /// <summary>
            /// Initializes a new instance of the <see cref="DialogInfo"/> class by parsing the raw dialog text.
            /// </summary>
            /// <param name="rawDialog">Raw dialog text, typically containing <c>\v</c> and <c>\a</c> separators.</param>
            public DialogInfo(string rawDialog)
            {
                RawDialog = rawDialog;
                Options = new List<string>();
                if (string.IsNullOrEmpty(rawDialog))
                {
                    Question = string.Empty;
                    return;
                }

                int num = rawDialog.IndexOf("\v", StringComparison.InvariantCultureIgnoreCase);
                Question = ChatTools.CleanChatLine(rawDialog.Substring(0, num - 1));
                rawDialog.Substring(num + 1).Split(new string[1] { "\a" }, StringSplitOptions.RemoveEmptyEntries).ToList()
                    .ForEach(delegate (string o)
                    {
                        Options.Add(ChatTools.CleanChatLine(o));
                    });
            }
        }

        /// <summary>
        /// Provides access to NPC dialog state. Currently returns safe defaults (no data source located on the current game client).
        /// </summary>
        public class DialogTools
        {
            private readonly IntPtr _instance;

            /// <summary>
            /// Gets the current dialog id. Currently returns 0 (no data source located on the current game client).
            /// </summary>
            public int DialogId
            {
                get
                {
                    return GetDialogId(_instance);
                }
            }

            /// <summary>
            /// Gets the current dialog index. Currently returns 0 (no data source located on the current game client).
            /// </summary>
            public ushort DialogIndex
            {
                get
                {
                    return GetDialogIndex(_instance);
                }
            }

            /// <summary>
            /// Gets the number of selectable dialog options. Currently returns 0 (no data source located on the current game client).
            /// </summary>
            public int DialogOptionCount
            {
                get
                {
                    return GetDialogOptionCount(_instance);
                }
            }

            /// <summary>
            /// Initializes a new instance of the <see cref="DialogTools"/> class.
            /// </summary>
            /// <param name="apiObject">The EliteAPI instance pointer.</param>
            public DialogTools(IntPtr apiObject)
            {
                _instance = apiObject;
            }

            /// <summary>
            /// Reads the raw dialog text. Currently returns <see cref="string.Empty"/> (no data source located on the current game client).
            /// </summary>
            /// <returns>The raw dialog text.</returns>
            public string GetDialogText()
            {
                byte[] array = new byte[4096];
                if (!GetDialogString(_instance, array, 4096))
                {
                    return string.Empty;
                }

                return Encoding.GetEncoding(1252).GetString(array).Trim(default(char));
            }

            /// <summary>
            /// Returns the current dialog parsed into a <see cref="DialogInfo"/>.
            /// </summary>
            /// <returns>A parsed <see cref="DialogInfo"/>.</returns>
            public DialogInfo GetDialog()
            {
                return new DialogInfo(GetDialogText());
            }
        }
    }
}
