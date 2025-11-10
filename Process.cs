using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using DemonKingSwarn.utils.fzf.Options;

namespace DemonKingSwarn.utils.fzf.process
{
    public class Fzf : IDisposable
    {
        private Process process;
        private StreamWriter stdin;
        private StreamReader stdout;

        public static Func<List<string>> FetchOptions = () => FzfOptions.GetOpts();

        public bool IsAlive => !process.HasExited;

        public Fzf(
            string executable = "fzf",
            IEnumerable<string> opts = null,
            bool disableEnv = false,
            string encoding = "utf-8"
        )
        {
            if (string.IsNullOrEmpty(FindExecutable(executable)))
                throw new InvalidOperationException("fzf was not found in PATH.");

            var startInfo = new ProcessStartInfo
            {
                FileName = executable,
                RedirectStandardInput = true,
                RedirectStandardOutput = true,
                RedirectStandardError = false,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            if (opts != null)
                foreach (var opt in opts)
                    startInfo.ArgumentList.Add(opt);

            if (disableEnv)
                startInfo.Environment.Clear();

            process = new Process { StartInfo = startInfo };
            process.Start();

            stdin = process.StandardInput;
            stdout = process.StandardOutput;
        }

        public static Fzf LoadWithOptions(
            string executable = "fzf",
            string encoding = "utf-8",
            Dictionary<string, object> opts = null
        )
        {
            var optionList = FzfOptions.GetOpts(); // could be expanded if opts are passed
            return new Fzf(executable, optionList);
        }

        public void AddLines(IEnumerable<string> lines, bool flushLast = true)
        {
            foreach (var line in lines)
            {
                if (!ToStdin(line + "\n", flush: !flushLast))
                    return;
            }

            if (flushLast)
                ToStdin(flush: true);
        }

        public bool ToStdin(string data = null, bool flush = true)
        {
            try
            {
                if (data != null)
                    stdin.Write(data);
                if (flush)
                    stdin.Flush();
                return true;
            }
            catch (IOException)
            {
                return false;
            }
        }

        public void PipeFromStream(StreamReader stream, bool flushLast = true)
        {
            while (!stream.EndOfStream)
            {
                string line = stream.ReadLine();
                if (!ToStdin(line, flush: !flushLast))
                    return;
            }

            if (flushLast)
                ToStdin(flush: true);
        }

        public string GetOutput()
        {
            process.WaitForExit();
            var output = stdout.ReadToEnd();

            if (string.IsNullOrEmpty(output))
                return null;

            if (process.StartInfo.ArgumentList.Contains("-m") ||
                process.StartInfo.ArgumentList.Contains("--multi"))
            {
                return string.Join("\n", output.TrimEnd().Split('\n'));
            }

            return output.TrimEnd();
        }

        public void Close()
        {
            try { stdin?.Close(); } catch { }
        }

        private static string FindExecutable(string name)
        {
            var pathEnv = Environment.GetEnvironmentVariable("PATH");
            if (pathEnv == null) return null;
            foreach (var dir in pathEnv.Split(Path.PathSeparator))
            {
                var fullPath = Path.Combine(dir, name);
                if (File.Exists(fullPath)) return fullPath;
            }
            return null;
        }

        public void Dispose()
        {
            Close();
            process?.Dispose();
        }
    }
}

