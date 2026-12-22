using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

public class IniFile
{

    private class Section
    {
        public string Name { get; private set; }
        public Dictionary<string, KeyValuePair<string, string>> Data { get; private set; }

        public Section(string name)
        {
            Name = name;
            Data = new Dictionary<string, KeyValuePair<string, string>>();
        }
    }

    private readonly Stream _stream;
    private readonly Dictionary<string, Section> _data = new Dictionary<string, Section>();
    private readonly System.Text.Encoding _encoding;

    private static System.Text.Encoding GetEncodeing(string path)
    {
        string cs;
        int BUFFER_SIZE = 1024;
        var buffer = new byte[BUFFER_SIZE];
        int size;
        using (var fs = File.OpenRead(path))
        {
            Ude.ICharsetDetector det;
            det = new Ude.CharsetDetector();
            var fi = new FileInfo(path);
            size = Math.Min(BUFFER_SIZE, Convert.ToInt32(fi.Length));
            size = fs.Read(buffer, 0, size);
            det.Feed(buffer, 0, size);
            det.DataEnd();

            cs = det.Charset;
        }

        if (cs is null)
        {
            return System.Text.Encoding.Default;
        }

        if (string.Compare(cs, "ASCII", true) == 0)
        {
            return System.Text.Encoding.Default;
        }

        return System.Text.Encoding.GetEncoding(cs);
    }


    public IniFile(string path)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            throw new ArgumentException("Path must not be null or whitespace.", nameof(path));
        }
        _encoding = GetEncodeing(path);
        _stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
    }

    public IniFile(Stream stream)
    {
        if (stream is null)
        {
            throw new ArgumentNullException(nameof(stream));
        }
        _encoding = System.Text.Encoding.Default;
        _stream = stream;
    }

    protected IEnumerable<string> ReadLines()
    {
        using (var reader = new StreamReader(_stream, _encoding))
        {
            string line = null;
            do
            {
                line = reader.ReadLine();
                if (line is null)
                    break;
                yield return line.Trim();
            }
            while (true);
        }
    }

    public void Load()
    {
        string currentSection = string.Empty;
        foreach (var line in ReadLines())
        {
            if (line.StartsWith("[") && line.EndsWith("]"))
            {
                currentSection = line.Substring(1, line.Length - 2).Trim();
                continue;
            }

            if (line.StartsWith(";") || string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            int equalsIndex = line.IndexOf('=');
            if (equalsIndex > 0)
            {
                string key = line.Substring(0, equalsIndex).Trim();
                string value = line.Substring(equalsIndex + 1).Trim();
                var section = GetSection(currentSection);
                section.Data[key.ToUpper()] = new KeyValuePair<string, string>(key, value);
            }
        }

        _stream.Close();
    }

    private Section GetSection(string section)
    {
        string sectionKey = section.ToUpper();
        Section sectionData = null;
        if (!_data.TryGetValue(sectionKey, out sectionData))
        {
            sectionData = new Section(section);
            _data[sectionKey] = sectionData;
        }
        return sectionData;
    }

    public IEnumerable<string> GetAllSections()
    {
        return _data.Keys;
    }

    public IEnumerable<string> GetAllKeysInSection(string section)
    {
        string sectionKey = section.ToUpper();
        Section sectionData = null;
        if (_data.TryGetValue(sectionKey, out sectionData))
        {
            return sectionData.Data.Values.Select(kv => kv.Key);
        }
        return Array.Empty<string>();
    }

    public string GetValue(string section, string key, string defaultValue = "")
    {
        string sectionKey = section.ToUpper();
        Section sectionData = null;
        KeyValuePair<string, string> value;
        if (_data.TryGetValue(sectionKey, out sectionData) && sectionData.Data.TryGetValue(key.ToUpper(), out value))
        {
            return value.Value;
        }
        return defaultValue;
    }

}