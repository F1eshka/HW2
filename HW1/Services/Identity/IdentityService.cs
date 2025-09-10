using System;

namespace HW1.Services.Identity
{

    public class IdentityService : IIdentityService
    {
        private readonly object _lock = new();
        private long _lastMs = -1;
        private int _seq = 0;             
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

            var chars = nowMs.ToString().ToCharArray();
            Array.Reverse(chars);
            var reversedNum = long.Parse(new string(chars));

            return reversedNum * 1000 + localSeq;
        }
    }
}
