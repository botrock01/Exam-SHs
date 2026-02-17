using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Exam_ШС.Core
{
    public static class DriveManager
    {
        public static List<DriveInfo> GetReadyDrives()
        {
            return DriveInfo
                .GetDrives()
                .Where(d => d.IsReady)
                .ToList();
        }
    }
}