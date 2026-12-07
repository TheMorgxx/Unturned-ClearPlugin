using System;
using System.Timers;

namespace ClearPlugin
{
    // Этот класс зарезервирован для возможного будущего использования
    // (например, отложенное удаление предметов по таймеру).
    // В текущей реализации не задействован.
    public class ItemTimerData
    {
        public uint InstanceID { get; set; }
        public ushort ItemID { get; set; }
        public DateTime SpawnTime { get; set; }
        public bool IsDeathDrop { get; set; }
        public Timer TimerRef { get; set; }

        public void CancelTimer()
        {
            Timer t = TimerRef;
            if (t == null) return;

            TimerRef = null;
            try
            {
                t.Stop();
                t.Dispose();
            }
            catch (ObjectDisposedException) { }
            catch (Exception ex)
            {
                Rocket.Core.Logging.Logger.LogError($"[ClearPlugin] CancelTimer Error: {ex.Message}");
            }
        }
    }
}