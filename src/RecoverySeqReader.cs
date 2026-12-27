using System;

namespace UnhideTool
{
    /// <summary>Buffered sequential reader over a random-access readAt delegate.</summary>
    internal sealed class SeqReader
    {
        public delegate byte[] ReadAtFunc(long offset, int count);

        private readonly ReadAtFunc _readAt;
        private readonly long _start;
        private readonly long _limit;
        private readonly int _chunk;
        private long _pos;
        private byte[] _buf = new byte[0];
        private long _off;

        public SeqReader(ReadAtFunc readAt, long start, long limit, int chunk = 1024 * 1024)
        {
            _readAt = readAt;
            _start = start;
            _limit = Math.Max(start, limit);
            _chunk = Math.Max(4096, chunk);
        }

        public long Start { get { return _start; } }
        public long Limit { get { return _limit; } }
        public long Remaining { get { return (_limit - _start) - _pos; } }
        public long Tell() { return _pos; }

        private bool Fill(int n)
        {
            if (_pos < 0 || _pos + n > _limit - _start) return false;
            if (_off <= _pos && _pos + n <= _off + _buf.Length) return true;
            long avail = (_limit - _start) - _pos;
            int want = (int)Math.Min(Math.Max((long)_chunk, (long)n), avail);
            if (want <= 0) return false;
            _buf = _readAt(_start + _pos, want) ?? new byte[0];
            _off = _pos;
            return _buf.Length >= n;
        }

        public byte[] Read(int n)
        {
            if (n <= 0) return new byte[0];
            if (!Fill(n)) return null;
            int rel = (int)(_pos - _off);
            if (rel + n > _buf.Length) return null;
            byte[] outb = new byte[n];
            Buffer.BlockCopy(_buf, rel, outb, 0, n);
            _pos += n;
            return outb;
        }

        public int ReadU8()
        {
            if (!Fill(1)) return -1;
            int rel = (int)(_pos - _off);
            _pos++;
            return _buf[rel];
        }

        public bool Skip(long n)
        {
            if (n < 0) return false;
            if (_pos + n > _limit - _start) return false;
            _pos += n;
            return true;
        }

        public bool Seek(long pos)
        {
            if (pos < 0 || pos > _limit - _start) return false;
            _pos = pos;
            return true;
        }
    }
}
