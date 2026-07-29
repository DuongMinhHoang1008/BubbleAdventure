using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace HBCore
{
    public static class HBLog
    {
        private static readonly Color InfoColor = Color.white;
        private static readonly Color WarningColor = Color.yellow;
        private static readonly Color ErrorColor = new Color(1f, 0.33f, 0.33f); // Light red
        private static readonly Color NoteColor = Color.cyan;

        private enum LogType
        {
            Info = 0,
            Warning = 1,
            Error = 2,
            Note = 3,
        }

        private static readonly Dictionary<LogType, Color> LogColor = new()
        {
            {LogType.Info, InfoColor},
            {LogType.Warning, WarningColor},
            {LogType.Error, ErrorColor},
            {LogType.Note, NoteColor},
        };

        private static void Log(string message, LogType logType)
        {
            // #if DEBUG
            //if (CheatManager.StaticCheatMode != CheatManager.CheatMode.Final) 
                Debug.Log($"<color=#{ColorUtility.ToHtmlStringRGB(LogColor[logType])}>{message}</color>");
            // #endif
        }

        public static void Log(string message)
        {
            //if (CheatManager.StaticCheatMode != CheatManager.CheatMode.Final) 
                Debug.Log(message);
        }

        public static void LogInfo(string message)
        {
            Log(message, LogType.Info);
        }

        public static void LogWarning(string message)
        {
            Log(message, LogType.Warning);
        }

        public static void LogError(string message)
        {
            Log(message, LogType.Error);
        }

        public static void LogNote(string message)
        {
            Log(message, LogType.Note);
        }
    }
}