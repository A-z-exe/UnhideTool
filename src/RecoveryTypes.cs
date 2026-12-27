using System;
using System.Collections.Generic;

namespace UnhideTool
{
    /// <summary>User-selectable switches for a recovery run.</summary>
    public sealed class RecoveryOptions
    {
        public bool IncludeImages = true;
        public bool IncludeVideos = true;
        public bool OrganizeByDate = true;
        public bool SkipDuplicates = true;
        public int ChunkSize = 32 * 1024 * 1024;
        public int Workers = Math.Max(1, Math.Min(8, Environment.ProcessorCount));
    }

    /// <summary>One carved file (or one skipped candidate) for logs and reports.</summary>
    public sealed class RecoveredItem
    {
        public long Offset;
        public long Length;
        public string Ext = "";
        public bool IsImage;
        public DateTime? Date;
        public int Width;
        public int Height;
        public string Status = "recovered"; // recovered | duplicate | failed | nested
        public string RelativePath = "";
        public string Reason = "";
        public string Sha256 = "";

        public string SizeText
        {
            get
            {
                if (Length >= 1073741824L) return (Length / 1073741824.0).ToString("0.##") + " GB";
                if (Length >= 1048576L) return (Length / 1048576.0).ToString("0.##") + " MB";
                if (Length >= 1024L) return (Length / 1024.0).ToString("0.#") + " KB";
                return Length + " B";
            }
        }
    }

    public sealed class RecoveryProgress
    {
        public string Stage = "scanning"; // scanning | recovering | finishing
        public long BytesDone;
        public long BytesTotal;
        public int FilesFound;
        public int FilesDone;
        public int FilesTotal;
        public long BytesRecovered;
        public string Current = "";
        public string Message = "";
    }

    public sealed class RecoveryResult
    {
        public List<RecoveredItem> Recovered = new List<RecoveredItem>();
        public List<RecoveredItem> Duplicates = new List<RecoveredItem>();
        public List<RecoveredItem> Failed = new List<RecoveredItem>();
        public List<RecoveredItem> Nested = new List<RecoveredItem>();
        public List<string> Errors = new List<string>();
        public long BytesScanned;
        public long BytesRecovered;
        public int CandidatesFound;
        public int CandidatesRejected;
        public string OutputDirectory = "";
        public string ReportPath = "";
        public string SummaryPath = "";
        public TimeSpan Elapsed;
        public bool Cancelled;
    }

    /// <summary>Raised when the chosen output would write onto the source being recovered.</summary>
    public sealed class RecoveryOutputConflictException : Exception
    {
        public RecoveryOutputConflictException(string message) : base(message) { }
    }

    /// <summary>Raised when a raw source cannot be opened and the UI should show the admin hint.</summary>
    public sealed class RecoveryAccessException : Exception
    {
        public RecoveryAccessException(string message, Exception inner) : base(message, inner) { }
    }
}
