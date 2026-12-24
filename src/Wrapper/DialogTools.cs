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
            /// Gets or sets the cleaned option strings of the text, including options the game hides. Do not combine with
            /// <see cref="DialogTools.DialogIndex"/>; use <see cref="DialogTools.GetVisibleOptions"/> for that.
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

                string question;
                List<string> options = Engine.DialogText.Split(rawDialog, out question);
                Question = ChatTools.CleanChatLine(question);
                if (options != null)
                {
                    Options.AddRange(options.Where(o => o.Length > 0).Select(ChatTools.CleanChatLine));
                }
            }
        }

        /// <summary>
        /// Provides access to the event dialog with selectable options.
        /// </summary>
        public class DialogTools
        {
            private readonly IntPtr _instance;

            /// <summary>
            /// Gets a value that is the same whenever the same dialog opens, or 0 while none is open. It is made up of the
            /// text width and question length, not a real id, so two different dialogs can share it.
            /// </summary>
            public int DialogId
            {
                get
                {
                    return GetDialogId(_instance);
                }
            }

            /// <summary>
            /// Gets the 0-based index of the highlighted option among the options on screen, see
            /// <see cref="GetVisibleOptions"/>.
            /// </summary>
            public ushort DialogIndex
            {
                get
                {
                    return GetDialogIndex(_instance);
                }
            }

            /// <summary>
            /// Gets the number of options on screen. The text can contain more: the game hides options that do not apply.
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
            /// Reads the raw text of the open dialog: question, <c>\a\v</c>, then the options separated by <c>\a</c>.
            /// Returns <see cref="string.Empty"/> while no dialog is open.
            /// </summary>
            /// <returns>The raw dialog text.</returns>
            public string GetDialogText()
            {
                byte[] array = new byte[4096];
                if (!GetDialogString(_instance, array, 4096))
                {
                    return string.Empty;
                }

                return Engine.GameText.Raw.GetString(array).Trim(default(char));
            }

            /// <summary>
            /// Returns the current dialog parsed into a <see cref="DialogInfo"/>.
            /// </summary>
            /// <returns>A parsed <see cref="DialogInfo"/>.</returns>
            public DialogInfo GetDialog()
            {
                return new DialogInfo(GetDialogText());
            }

            /// <summary>
            /// Gets the options shown on screen, in order, so that <see cref="DialogIndex"/> is the position of the highlighted
            /// one. Leaves out the options the game hides. Not part of the original EliteMMO API.
            /// </summary>
            /// <returns>The cleaned option texts, or an empty list when no dialog is open or it could not be read.</returns>
            public List<string> GetVisibleOptions()
            {
                var result = new List<string>();
                int[] positions = Engine.Native.GetVisibleDialogOptions(_instance);
                string text = GetDialogText();
                int[] currentPositions = Engine.Native.GetVisibleDialogOptions(_instance);
                if (positions == null || currentPositions == null || !positions.SequenceEqual(currentPositions))
                {
                    return result;
                }

                string question;
                List<string> all = Engine.DialogText.Split(text, out question);
                if (all == null)
                {
                    return result;
                }

                foreach (int position in positions)
                {
                    if (position >= all.Count)
                    {
                        return new List<string>();
                    }

                    result.Add(ChatTools.CleanChatLine(all[position]));
                }

                return result;
            }
        }
    }
}
