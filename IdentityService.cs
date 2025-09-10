using System;

namespace HW1.Services.Identity
{
    /// Генератор long-ID:
    ///  - берём Unix timestamp (мс),
    ///  - переворачиваем его (строку) справа-налево,
    ///  - добавляем счётчик на случай нескольких вызовов в одну и ту же мс.
    /// Потокобезопасность через lock.
    public class IdentityService : IIdentityService
    {
        private readonly object _lock = new();
        private long _lastMs = -1;
        private int _seq = 0;             // 0..999
        private const int SeqMax = 999;

        public long GenerateId()
        {
            var nowMs = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

            int localSeq;
            lock (_lock)
            {
                if (nowMs == _lastMs)
                {
                    _seq = (_seq + 1) % (SeqMax + 1);
                }
                else
                {
                    _lastMs = nowMs;
                    _seq = 0;
                }
                localSeq = _seq;
            }

            // Перевёрнутый timestamp
            var chars = nowMs.ToString().ToCharArray();
            Array.Reverse(chars);
            var reversedNum = long.Parse(new string(chars));

            // Склеиваем: reversedTimestamp * 1000 + seq
            return reversedNum * 1000 + localSeq;
        }
    }
}
