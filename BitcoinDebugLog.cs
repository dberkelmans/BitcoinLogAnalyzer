using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BitcoinLogAnalyzer
{
  public class BitcoinDebugLog
  {
    public string[] Lines { get; set; } = [];

    public string[] GetInitialization()
    {
      if (Lines == null || Lines.Length == 0)
        return [];
      var initLines = new List<string>();
      bool inInitSection = false;
      foreach (var line in Lines)
      {
        if (line.Contains("Bitcoin Core version"))
        {
          inInitSection = true;
        }
        if (inInitSection)
        {
          initLines.Add(line);
          if (line.Contains("Done loading"))
          {
            break;
          }
        }
      }
      return initLines.ToArray();
    }

    public string[] GetSyncTimes()
    {
      if (Lines == null || Lines.Length == 0)
        return [];
      DateTime startTime = DateTime.MinValue;
      TimeSpan elapsed = TimeSpan.Zero;
      int heightIndex = -1;
      var syncLines = new List<string>();
      foreach (var line in Lines)
      {
        string[] parts = line.Split(' ', 2);
        if ((parts.Length == 2) && (parts[1].StartsWith("UpdateTip")))
        {
          if (startTime == DateTime.MinValue && parts.Length == 2)
          {
            startTime = DateTime.Parse(parts[0]);
            heightIndex = parts[1].IndexOf("height=") + "height=".Length;
          }
          int end = parts[1].IndexOf(' ', heightIndex);
          string heightStr = parts[1].Substring(heightIndex, end - heightIndex);
          if (int.TryParse(heightStr, out int height))
          {
            if (height % 1000 != 0)
              continue;
            elapsed = DateTime.Parse(parts[0]).Subtract(startTime);
            syncLines.Add($"{Math.Round(elapsed.TotalMinutes, 0)};{height}");
          }
        }
      }
      return syncLines.ToArray();
    }
  }
}
