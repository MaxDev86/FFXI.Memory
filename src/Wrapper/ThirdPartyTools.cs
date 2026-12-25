using System;
using System.Text;

namespace FFXI.Memory
{
    /// <summary>
    /// High-level wrapper for third-party overlay, keyboard, and console integration.
    /// </summary>
    public class ThirdPartyTools
    {
        private readonly IntPtr _instance;

        /// <summary>
        /// Creates a new ThirdPartyTools wrapper for the specified API instance.
        /// </summary>
        /// <param name="apiObject">The opaque API instance handle.</param>
        public ThirdPartyTools(IntPtr apiObject)
        {
            _instance = apiObject;
        }

        /// <summary>
        /// Currently does nothing (text-object overlay not ported; no data source located on the current game client).
        /// </summary>
        /// <param name="name">Text object name.</param>
        public void CreateTextObject(string name)
        {
            EliteAPI.CreateTextObject(_instance, name);
        }

        /// <summary>
        /// Currently does nothing (text-object overlay not ported; no data source located on the current game client).
        /// </summary>
        /// <param name="name">Text object name.</param>
        public void DeleteTextObject(string name)
        {
            EliteAPI.DeleteTextObject(_instance, name);
        }

        /// <summary>
        /// Currently does nothing (text-object overlay not ported; no data source located on the current game client).
        /// </summary>
        /// <param name="name">Text object name.</param>
        /// <param name="text">Text to display.</param>
        public void SetText(string name, string text)
        {
            EliteAPI.SetText(_instance, name, text);
        }

        /// <summary>
        /// Currently does nothing (text-object overlay not ported; no data source located on the current game client).
        /// </summary>
        /// <param name="name">Text object name.</param>
        /// <param name="visible">true to show; false to hide.</param>
        public void SetVisibility(string name, bool visible)
        {
            EliteAPI.SetVisibility(_instance, name, visible);
        }

        /// <summary>
        /// Currently does nothing (text-object overlay not ported; no data source located on the current game client).
        /// </summary>
        /// <param name="name">Text object name.</param>
        /// <param name="font">Font name.</param>
        /// <param name="height">Font height.</param>
        public void SetFont(string name, string font, int height)
        {
            EliteAPI.SetFont(_instance, name, font, height);
        }

        /// <summary>
        /// Currently does nothing (text-object overlay not ported; no data source located on the current game client).
        /// </summary>
        /// <param name="name">Text object name.</param>
        /// <param name="a">Alpha component.</param>
        /// <param name="r">Red component.</param>
        /// <param name="g">Green component.</param>
        /// <param name="b">Blue component.</param>
        public void SetColor(string name, byte a, byte r, byte g, byte b)
        {
            EliteAPI.SetColor(_instance, name, a, r, g, b);
        }

        /// <summary>
        /// Currently does nothing (text-object overlay not ported; no data source located on the current game client).
        /// </summary>
        /// <param name="name">Text object name.</param>
        /// <param name="x">Screen X coordinate.</param>
        /// <param name="y">Screen Y coordinate.</param>
        public void SetLocation(string name, float x, float y)
        {
            EliteAPI.SetLocation(_instance, name, x, y);
        }

        /// <summary>
        /// Currently does nothing (text-object overlay not ported; no data source located on the current game client).
        /// </summary>
        /// <param name="name">Text object name.</param>
        /// <param name="bold">true to enable bold; false to disable.</param>
        public void SetBold(string name, bool bold)
        {
            EliteAPI.SetBold(_instance, name, bold);
        }

        /// <summary>
        /// Currently does nothing (text-object overlay not ported; no data source located on the current game client).
        /// </summary>
        /// <param name="name">Text object name.</param>
        /// <param name="italic">true to enable italic; false to disable.</param>
        public void SetItalic(string name, bool italic)
        {
            EliteAPI.SetItalic(_instance, name, italic);
        }

        /// <summary>
        /// Currently does nothing (text-object overlay not ported; no data source located on the current game client).
        /// </summary>
        /// <param name="name">Text object name.</param>
        /// <param name="a">Alpha component.</param>
        /// <param name="r">Red component.</param>
        /// <param name="g">Green component.</param>
        /// <param name="b">Blue component.</param>
        public void SetBGColor(string name, byte a, byte r, byte g, byte b)
        {
            EliteAPI.SetBGColor(_instance, name, a, r, g, b);
        }

        /// <summary>
        /// Currently does nothing (text-object overlay not ported; no data source located on the current game client).
        /// </summary>
        /// <param name="name">Text object name.</param>
        /// <param name="size">Border size.</param>
        public void SetBGBorderSize(string name, float size)
        {
            EliteAPI.SetBGBorderSize(_instance, name, size);
        }

        /// <summary>
        /// Currently does nothing (text-object overlay not ported; no data source located on the current game client).
        /// </summary>
        /// <param name="name">Text object name.</param>
        /// <param name="visible">true to show the background; false to hide.</param>
        public void SetBGVisibility(string name, bool visible)
        {
            EliteAPI.SetBGVisibility(_instance, name, visible);
        }

        /// <summary>
        /// Currently does nothing (text-object overlay not ported; no data source located on the current game client).
        /// </summary>
        /// <param name="name">Text object name.</param>
        /// <param name="rightjustified">true to right-justify; false to left-justify.</param>
        public void SetRightJustified(string name, bool rightjustified)
        {
            EliteAPI.SetRightJustified(_instance, name, rightjustified);
        }

        /// <summary>
        /// Currently does nothing (no data source located on the current game client).
        /// </summary>
        public void FlushCommands()
        {
            EliteAPI.FlushCommands(_instance);
        }

        /// <summary>
        /// Sends a key up/down event through the Windower shared-memory keyboard section.
        /// The event is dropped without notice when the channel is unavailable or busy; use
        /// <see cref="TrySetKey(byte, bool, out string)"/> to find out.
        /// Live-verified on the current client.
        /// </summary>
        /// <param name="key">Virtual key code.</param>
        /// <param name="down">true for key-down; false for key-up.</param>
        public void SetKey(byte key, bool down)
        {
            EliteAPI.SetKey(_instance, key, down);
        }

        /// <summary>
        /// Attempts to queue a key up/down event in the Windower shared-memory keyboard section.
        /// Unlike <see cref="SetKey"/>, reports when the channel is unavailable or busy, so that a
        /// key-up can be sent again instead of leaving the key held.
        /// </summary>
        /// <param name="key">Virtual key code.</param>
        /// <param name="down">true for key-down; false for key-up.</param>
        /// <param name="error">Reason the event was not queued; null on success.</param>
        /// <returns>True only after the event has been written to the shared-memory channel.</returns>
        public bool TrySetKey(byte key, bool down, out string error)
        {
            return EliteAPI.TrySetKey(_instance, key, down, out error);
        }

        /// <summary>
        /// Attempts to queue a key up/down event in the Windower shared-memory keyboard section.
        /// Unlike <see cref="SetKey"/>, reports when the channel is unavailable or busy, so that a
        /// key-up can be sent again instead of leaving the key held.
        /// </summary>
        /// <param name="key">Key value.</param>
        /// <param name="down">true for key-down; false for key-up.</param>
        /// <param name="error">Reason the event was not queued; null on success.</param>
        /// <returns>True only after the event has been written to the shared-memory channel.</returns>
        public bool TrySetKey(Keys key, bool down, out string error)
        {
            return TrySetKey((byte)key, down, out error);
        }

        /// <summary>
        /// Blocks or unblocks all keyboard and mouse input via user32 BlockInput.
        /// Live-verified on the current client.
        /// </summary>
        /// <param name="block">true to block input; false to unblock.</param>
        public void BlockInput(bool block)
        {
            EliteAPI.BlockInput(_instance, block);
        }

        /// <summary>
        /// Sends a string to the game client through the Windower shared-memory keyboard section.
        /// Live-verified on the current client.
        /// </summary>
        /// <param name="str">String to send.</param>
        public void SendString(string str)
        {
            EliteAPI.SendString(_instance, str);
        }

        /// <summary>
        /// Attempts to queue a string in the Windower shared-memory keyboard section.
        /// Unlike <see cref="SendString"/>, reports when the channel is unavailable or busy.
        /// </summary>
        /// <param name="str">String to send.</param>
        /// <param name="error">Reason the command was not queued; null on success.</param>
        /// <returns>True only after the command has been written to the shared-memory channel.</returns>
        public bool TrySendString(string str, out string error)
        {
            return EliteAPI.TrySendString(_instance, str, out error);
        }

        /// <summary>
        /// Sends a key-down followed immediately by a key-up event.
        /// Live-verified on the current client.
        /// </summary>
        /// <param name="key">Virtual key code.</param>
        public void KeyDown(byte key)
        {
            SetKey(key, true);
        }

        /// <summary>
        /// Sends a key-up event.
        /// Live-verified on the current client.
        /// </summary>
        /// <param name="key">Virtual key code.</param>
        public void KeyUp(byte key)
        {
            SetKey(key, false);
        }

        /// <summary>
        /// Sends a key-down immediately followed by a key-up event.
        /// Live-verified on the current client.
        /// </summary>
        /// <param name="key">Virtual key code.</param>
        public void KeyPress(byte key)
        {
            SetKey(key, true);
            SetKey(key, false);
        }

        /// <summary>
        /// Sends a key-down event for the specified key.
        /// Live-verified on the current client.
        /// </summary>
        /// <param name="key">Key value.</param>
        public void KeyDown(Keys key)
        {
            SetKey((byte)key, true);
        }

        /// <summary>
        /// Sends a key-up event for the specified key.
        /// Live-verified on the current client.
        /// </summary>
        /// <param name="key">Key value.</param>
        public void KeyUp(Keys key)
        {
            SetKey((byte)key, false);
        }

        /// <summary>
        /// Sends a key-down immediately followed by a key-up event for the specified key.
        /// Live-verified on the current client.
        /// </summary>
        /// <param name="key">Key value.</param>
        public void KeyPress(Keys key)
        {
            SetKey((byte)key, true);
            SetKey((byte)key, false);
        }

        /// <summary>
        /// Reads whether a new console command is available from the Windower shared-memory console section.
        /// Live-verified on the current client.
        /// </summary>
        /// <returns>1 if a new command is available; otherwise 0.</returns>
        public int ConsoleIsNewCommand()
        {
            return EliteAPI.ConsoleIsNewCommand(_instance);
        }

        /// <summary>
        /// Reads the number of arguments in the pending console command.
        /// Live-verified on the current client.
        /// </summary>
        /// <returns>The argument count.</returns>
        public int ConsoleGetArgCount()
        {
            return EliteAPI.ConsoleGetArgCount(_instance);
        }

        /// <summary>
        /// Retrieves the specified console command argument as an ASCII string.
        /// Live-verified on the current client.
        /// </summary>
        /// <param name="index">Zero-based argument index.</param>
        /// <returns>The argument string, or <see cref="string.Empty"/> on failure.</returns>
        public string ConsoleGetArg(int index)
        {
            byte[] array = new byte[4096];
            if (EliteAPI.ConsoleGetArg(_instance, index, array, 4096) != 0)
            {
                return Encoding.ASCII.GetString(array).Trim(default(char));
            }

            return string.Empty;
        }
    }
}
